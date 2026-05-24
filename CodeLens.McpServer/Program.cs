using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ModelContextProtocol.Server;
using CodeLens.McpServer;
using CodeLens.McpServer.Core.Interfaces;
using CodeLens.McpServer.Core.Services;
using System;
using System.IO;

// Use Host.CreateEmptyApplicationBuilder to ensure no background noise is printed to stdout
var builder = Host.CreateEmptyApplicationBuilder(null);

// 1. Configure allowed paths for safety
var serverConfig = new ServerConfig();
serverConfig.AddAllowedPath(AppContext.BaseDirectory);
serverConfig.AddAllowedPath(Directory.GetCurrentDirectory());
serverConfig.AddAllowedPath(@"c:\Users\ryanm\Desktop\CodeLens");

// Parse any custom allowed directories passed as command line arguments
if (args != null && args.Length > 0)
{
    foreach (var arg in args)
    {
        if (!string.IsNullOrWhiteSpace(arg) && (Directory.Exists(arg) || File.Exists(arg)))
        {
            serverConfig.AddAllowedPath(arg);
            Console.Error.WriteLine($"[Config] Dynamically allowed path from argument: {arg}");
        }
    }
}

builder.Services.AddSingleton(serverConfig);

// 2. Register Services for dependency injection
builder.Services.AddSingleton<IRoslynAnalyzerService, RoslynAnalyzerService>();
builder.Services.AddSingleton<ICodeExplainerService, CodeExplainerService>();

// 3. Clear standard logging to stdout and force Console Logger to direct all output to stderr
builder.Logging.ClearProviders();
builder.Logging.AddConsole(options =>
{
    // Force redirecting everything (Trace level and above) to Standard Error (stderr)
    // so stdout is 100% reserved for MCP standard JSON-RPC frames.
    options.LogToStandardErrorThreshold = LogLevel.Trace;
});
builder.Logging.SetMinimumLevel(LogLevel.Information);

// 4. Configure MCP Server and register Stdio transport and tools in assembly
builder.Services.AddMcpServer()
    .WithStdioServerTransport()
    .WithToolsFromAssembly();

var host = builder.Build();

Console.Error.WriteLine("[CodeLens.McpServer] Server starting up on Stdio transport...");
Console.Error.WriteLine("[CodeLens.McpServer] Permitted safe paths:");
foreach (var path in serverConfig.AllowedPaths)
{
    Console.Error.WriteLine($"  - {path}");
}

await host.RunAsync();
