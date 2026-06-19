using System.Collections.Generic;
using System.ComponentModel;
using System.Threading.Tasks;
using Microsoft.SemanticKernel;
using ModelContextProtocol.Client;
using System.Linq;

namespace CodeLens.McpClientConsole
{
    public class McpPlugin
    {
        private readonly McpClient _mcpClient;

        public McpPlugin(McpClient mcpClient)
        {
            _mcpClient = mcpClient;
        }

        [KernelFunction("ExplainCode")]
        [Description("Analyzes and explains a C# source file. It returns a detailed JSON output containing metrics, doc comments, variables, cyclomatic complexity, and syntax diagnostics.")]
        public async Task<string> ExplainCodeAsync(
            [Description("The exact local file path of the C# source file to analyze. You must ask the user for a valid path if you do not have one.")] string filePath,
            [Description("The depth of structural breakdown. Valid options: 'summary', 'detailed', or 'deep'")] string detailLevel = "detailed")
        {
            var parameters = new Dictionary<string, object?>
            {
                { "filePath", filePath },
                { "detailLevel", detailLevel }
            };

            var result = await _mcpClient.CallToolAsync("explain_code", parameters);
            var contentBlock = result.Content.FirstOrDefault();
            return contentBlock?.ToString() ?? "No result from MCP server.";
        }
    }
}
