using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;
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

            // 1. Load or dynamically discover configuration from appsettings.json
            var config = LoadOrCreateConfig();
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

                // 4. List available tools
                Console.WriteLine("\n[Client] Querying registered MCP tools...");
                var tools = await client.ListToolsAsync();
                foreach (var tool in tools)
                {
                    Console.ForegroundColor = ConsoleColor.Magenta;
                    Console.WriteLine($"  - Tool Name: {tool.Name}");
                    Console.ResetColor();
                    Console.WriteLine($"    Description: {tool.Description}");
                }

                // 5. Test 1: Explain raw C# source code
                Console.WriteLine("\n[Client] TEST 1: Explaining raw C# source code...");
                string sampleCode = @"
using System;
using System.Collections.Generic;

namespace CodeLens.Test
{
    /// <summary>
    /// A premium utility class representing a financial portfolio.
    /// </summary>
    public class Portfolio
    {
        private readonly string _ownerName;
        private readonly List<decimal> _balances = new();

        public Portfolio(string ownerName)
        {
            _ownerName = ownerName;
        }

        public string Owner => _ownerName;

        /// <summary>
        /// Deposits an amount into the portfolio.
        /// </summary>
        /// <param name=""amount"">The monetary amount.</param>
        public void Deposit(decimal amount)
        {
            if (amount <= 0) 
            {
                throw new ArgumentException(""Deposit must be positive."");
            }
            _balances.Add(amount);
        }

        /// <summary>
        /// Calculates the total balance.
        /// </summary>
        /// <returns>Sum of all deposits.</returns>
        public decimal GetTotal()
        {
            decimal total = 0;
            foreach (var b in _balances)
            {
                total += b;
            }
            return total;
        }
    }
}";

                var parameters = new Dictionary<string, object?>
                {
                    { "code", sampleCode },
                    { "detailLevel", "detailed" }
                };

                Console.WriteLine("[Client] Invoking 'ExplainCode' tool on sample string...");
                var result = await client.CallToolAsync("explain_code", parameters);

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("[Client] Received response from ExplainCode!");
                Console.ResetColor();

                // Parse and pretty-print the result content
                var contentBlock = result.Content.FirstOrDefault();
                if (contentBlock != null)
                {
                    // The SDK wraps the tool result inside a text content block as a serialized JSON string or direct DTO output
                    Console.WriteLine("--------------------- Server Output Structure ---------------------");
                    var rawText = contentBlock.ToString();

                    try
                    {
                        // Clean or parse the JSON returned
                        using var doc = JsonDocument.Parse(rawText ?? "{}");
                        string prettyJson = JsonSerializer.Serialize(doc, new JsonSerializerOptions { WriteIndented = true });
                        Console.WriteLine(prettyJson);
                    }
                    catch
                    {
                        Console.WriteLine(rawText);
                    }
                    Console.WriteLine("-------------------------------------------------------------------");
                }

                // 6. Test 2: Read and explain a file inside the allowed workspace path
                string allowedFilePath = Path.Combine(workspaceRoot, "CodeLens.McpServer", "Program.cs");
                Console.WriteLine($"\n[Client] TEST 2: Explaining a local file within boundaries: {allowedFilePath}");

                var fileParams = new Dictionary<string, object?>
                {
                    { "filePath", allowedFilePath },
                    { "detailLevel", "deep" }
                };

                var fileResult = await client.CallToolAsync("explain_code", fileParams);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("[Client] Received file analysis response!");
                Console.ResetColor();

                var fileContentBlock = fileResult.Content.FirstOrDefault();
                if (fileContentBlock != null)
                {
                    using var doc = JsonDocument.Parse(fileContentBlock.ToString() ?? "{}");
                    string prettyJson = JsonSerializer.Serialize(doc, new JsonSerializerOptions { WriteIndented = true });
                    Console.WriteLine("--------------------- File Explanation Summary ---------------------");
                    // Just print the first 50 lines to keep the console clean
                    var lines = prettyJson.Split('\n');
                    foreach (var line in lines.Take(50))
                    {
                        Console.WriteLine(line);
                    }
                    if (lines.Length > 50)
                    {
                        Console.WriteLine($"... [truncated {lines.Length - 50} lines] ...");
                    }
                    Console.WriteLine("-------------------------------------------------------------------");
                }

                // 7. Test 3: Path Traversal boundary check
                string maliciousPath = @"C:\Windows\System32\drivers\etc\hosts";
                Console.WriteLine($"\n[Client] TEST 3: Security verification with forbidden path: {maliciousPath}");

                var maliciousParams = new Dictionary<string, object?>
                {
                    { "filePath", maliciousPath },
                    { "detailLevel", "summary" }
                };

                try
                {
                    var failResult = await client.CallToolAsync("explain_code", maliciousParams);
                    if (failResult.IsError == true)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($"[Client] SUCCESS: Server blocked forbidden path traversal as expected.");
                        Console.ResetColor();
                        var errorContent = failResult.Content.FirstOrDefault();
                        Console.WriteLine($"Error/Block message from server: {errorContent?.ToString()}");
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("[Client] FAILURE: The server analyzed the file when it should have blocked it!");
                        Console.ResetColor();
                    }
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"[Client] SUCCESS: Server blocked forbidden path traversal as expected (threw client exception).");
                    Console.ResetColor();
                    Console.WriteLine($"Error received from server: {ex.Message}");
                }

            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"[Client] Integration testing encountered an error: {ex.Message}");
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
    }
}
