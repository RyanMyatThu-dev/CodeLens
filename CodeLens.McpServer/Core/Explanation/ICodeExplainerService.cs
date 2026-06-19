using System.Threading.Tasks;
using CodeLens.McpServer.Core.Shared;

namespace CodeLens.McpServer.Core.Explanation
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
        Task<ExplanationResult> ExplainFileAsync(string filePath, Security.IPathValidationService pathValidationService, string detailLevel = "detailed");
    }
}
