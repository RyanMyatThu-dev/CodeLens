using CodeLens.McpServer.Core.Models;
using System.Threading.Tasks;

namespace CodeLens.McpServer.Core.Interfaces
{
    public interface ICodeExplainerService
    {
        /// <summary>
        /// Analyzes the provided C# code string and produces a structured explanation result.
        /// </summary>
        ExplanationResult Explain(string code, string detailLevel = "detailed");

        /// <summary>
        /// Safely reads a file from disk (subject to boundary checks) and analyzes it.
        /// </summary>
        Task<ExplanationResult> ExplainFileAsync(string filePath, ServerConfig config, string detailLevel = "detailed");
    }
}
