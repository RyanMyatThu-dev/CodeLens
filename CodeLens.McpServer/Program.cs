using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ModelContextProtocol;
using CodeLens.McpServer.Core.Configuration;
using CodeLens.McpServer.Core.Security;
using CodeLens.McpServer.Core.Shared;
using CodeLens.McpServer.Core.Explanation;
using System;
using System.IO;

var builder = WebApplication.CreateBuilder(args);

// Clear console logging to prevent polluting the JSON-RPC Stdio stream
builder.Logging.ClearProviders();

// 1. Configure Options Pattern for Allowed Paths
builder.Services.Configure<McpServerOptions>(options =>
{
    options.AllowedPaths.Add(AppContext.BaseDirectory);
    options.AllowedPaths.Add(Directory.GetCurrentDirectory());
    options.AllowedPaths.Add(@"c:\Users\ryanm\Desktop\CodeLens");

    if (args != null && args.Length > 0)
    {
        foreach (var arg in args)
        {
            if (!string.IsNullOrWhiteSpace(arg) && (Directory.Exists(arg) || File.Exists(arg)))
            {
                options.AllowedPaths.Add(arg);
            }
        }
    }
});

// 2. Register Services for dependency injection
builder.Services.AddSingleton<IPathValidationService, PathValidationService>();
builder.Services.AddSingleton<IRoslynAnalyzerService, RoslynAnalyzerService>();
builder.Services.AddSingleton<ICodeExplainerService, CodeExplainerService>();

// 3. Configure MCP Server and register tools in assembly
builder.Services.AddMcpServer()
    .WithStdioServerTransport()
    .WithToolsFromAssembly();
    
var app = builder.Build();

if(app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

await app.RunAsync();
