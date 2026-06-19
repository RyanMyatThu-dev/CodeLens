using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Connectors.OpenAI;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace CodeLens.McpClientConsole
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("================================================================================");
            Console.WriteLine("                      CodeLens MCP Server Integration Client                    ");
            Console.WriteLine("================================================================================");
            Console.ResetColor();

            // 1. Load configuration and secrets
            var configuration = new ConfigurationBuilder()
                .AddUserSecrets<Program>()
                .Build();

            var config = LoadOrCreateConfig();
            config.CohereApiKey = configuration["CohereApiKey"] ?? string.Empty;

            if (string.IsNullOrWhiteSpace(config.CohereApiKey))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n[Setup] CohereApiKey is missing!");
                Console.WriteLine("Please run: dotnet user-secrets set \"CohereApiKey\" \"YOUR_API_KEY\" in the terminal.");
                Console.ResetColor();
                return;
            }

            string workspaceRoot = config.WorkspaceRoot;
            string serverDllPath = config.ServerDllPath;

            if (!File.Exists(serverDllPath))
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"[Client] Warning: Server DLL not found at: {serverDllPath}");
                Console.WriteLine("[Client] Attempting to rebuild the server first...");
                Console.ResetColor();
                // We'll let the user know we expect the DLL to exist from the build step
            }

            Console.WriteLine($"[Client] Connecting to MCP Server at: {serverDllPath}");

            // 2. Configure the StdioClientTransport
            var transportOptions = new StdioClientTransportOptions
            {
                Command = "dotnet",
                Arguments = new List<string> { serverDllPath },
                Name = "CodeLens.McpServer"
            };

            var transport = new StdioClientTransport(transportOptions);

            try
            {
                // 3. Initialize the MCP Client
                Console.WriteLine("[Client] Initializing client session and launching subprocess...");
                await using var client = await McpClient.CreateAsync(transport);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("[Client] Success! Connected to CodeLens MCP Server.");
                Console.ResetColor();

                // 4. Initialize Semantic Kernel
                Console.WriteLine("\n[Client] Initializing Semantic Kernel with Cohere Command-A...");
                var builder = Kernel.CreateBuilder();
                var httpClient = new HttpClient(new LoggingHandler(new HttpClientHandler()));
                httpClient.BaseAddress = new Uri("https://api.cohere.ai/compatibility/v1");
                builder.AddOpenAIChatCompletion(
                    modelId: "command-a-03-2025",
                    apiKey: config.CohereApiKey,
                    httpClient : httpClient 
                );

                var kernel = builder.Build();

                // 5. Wrap our MCP Client into an SK Plugin
                kernel.Plugins.AddFromObject(new McpPlugin(client), pluginName: "CodeLensServer");

                // Enable Auto-Invoke so the LLM can call the plugin by itself
                var executionSettings = new PromptExecutionSettings 
                {
                    FunctionChoiceBehavior = FunctionChoiceBehavior.Auto()
                };

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("\n================================================================================");
                Console.WriteLine("                        CodeLens AI Chat Started                                ");
                Console.WriteLine("================================================================================");
                Console.ResetColor();

                var chatCompletion = kernel.GetRequiredService<IChatCompletionService>();
                var history = new ChatHistory("You are CodeLens, an expert AI code analyzer. You have access to the CodeLensServer plugin. You can analyze C# files by path. Be concise but insightful.");

                while (true)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.Write("\nYou: ");
                    Console.ResetColor();
                    string? input = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(input)) continue;
                    if (input.ToLower() == "exit") break;

                    history.AddUserMessage(input);

                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.WriteLine("Thinking... (The AI might invoke MCP tools here)");
                    Console.ResetColor();

                    var response = await chatCompletion.GetChatMessageContentAsync(
                        history,
                        executionSettings: executionSettings,
                        kernel: kernel
                    );

                    history.AddMessage(response.Role, response.Content ?? "");

                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.WriteLine($"\nCodeLens:\n{response.Content}");
                    Console.ResetColor();
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"[Client] Error: {ex.Message}");
                if (ex.InnerException != null)
                {
                    Console.WriteLine($"Inner Exception: {ex.InnerException.Message}");
                }
                Console.ResetColor();
            }

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("================================================================================");
            Console.WriteLine("                            Integration Testing Completed                      ");
            Console.WriteLine("================================================================================");
            Console.ResetColor();
        }

        static AppConfig LoadOrCreateConfig()
        {
            string binConfigPath = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
            AppConfig? config = null;

            if (File.Exists(binConfigPath))
            {
                try
                {
                    string json = File.ReadAllText(binConfigPath);
                    config = JsonSerializer.Deserialize<AppConfig>(json);
                }
                catch
                {
                    // Ignore and recreate
                }
            }

            if (config == null)
            {
                config = new AppConfig();
            }

            // Verify if the paths are valid; if not, dynamically discover them.
            bool pathsUpdated = false;

            if (string.IsNullOrEmpty(config.WorkspaceRoot) || !Directory.Exists(config.WorkspaceRoot))
            {
                // Dynamic discovery of workspace root
                string? currentDir = AppContext.BaseDirectory;
                string? discoveredRoot = null;
                while (!string.IsNullOrEmpty(currentDir))
                {
                    if (Directory.Exists(Path.Combine(currentDir, "CodeLens.McpClient")) &&
                        Directory.Exists(Path.Combine(currentDir, "CodeLens.McpServer")))
                    {
                        discoveredRoot = Path.GetFullPath(currentDir);
                        break;
                    }
                    currentDir = Path.GetDirectoryName(currentDir);
                }

                if (discoveredRoot != null)
                {
                    config.WorkspaceRoot = discoveredRoot;
                    pathsUpdated = true;
                }
                else
                {
                    // Default fallback
                    config.WorkspaceRoot = @"c:\Users\ryanm\Documents\GitHub\CodeLens";
                    pathsUpdated = true;
                }
            }

            if (string.IsNullOrEmpty(config.ServerDllPath) || !File.Exists(config.ServerDllPath))
            {
                string calculatedDllPath = Path.Combine(config.WorkspaceRoot, "CodeLens.McpServer", "bin", "Debug", "net8.0", "CodeLens.McpServer.dll");
                config.ServerDllPath = calculatedDllPath;
                pathsUpdated = true;
            }

            // Save back if they were updated or if the config file didn't exist
            if (pathsUpdated || !File.Exists(binConfigPath))
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                string jsonString = JsonSerializer.Serialize(config, options);

                try
                {
                    // Write to execution directory config
                    File.WriteAllText(binConfigPath, jsonString);

                    // Also attempt to write to the project directory config if possible
                    string projectConfigPath = Path.Combine(config.WorkspaceRoot, "CodeLens.McpClient", "appsettings.json");
                    if (Directory.Exists(Path.Combine(config.WorkspaceRoot, "CodeLens.McpClient")))
                    {
                        File.WriteAllText(projectConfigPath, jsonString);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[Client] Warning: Could not write to appsettings.json config files: {ex.Message}");
                }
            }

            return config;
        }
    }

    public class AppConfig
    {
        public string WorkspaceRoot { get; set; } = string.Empty;
        public string ServerDllPath { get; set; } = string.Empty;
        public string CohereApiKey { get; set; } = string.Empty;
    }

    public class LoggingHandler : DelegatingHandler
    {
        public LoggingHandler(HttpMessageHandler innerHandler) : base(innerHandler) { }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var response = await base.SendAsync(request, cancellationToken);
            if(!response.IsSuccessStatusCode)
            {
                var body = await response.Content.ReadAsStringAsync();
                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.WriteLine($"\n[HTTP Interceptor] Failed Request to {request.RequestUri}");
                Console.WriteLine($"[HTTP Interceptor] Response Body: {body}\n");
                Console.ResetColor();
            }
            return response;
            
        }
    }
}

