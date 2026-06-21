using System.Threading.Tasks;
using CodeLens.McpServer.Shared.Security;
using CodeLens.McpServer.Features.CodeExplanation.Models;

namespace CodeLens.McpServer.Features.CodeExplanation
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
        Task<ExplanationResult> ExplainFileAsync(string filePath, IPathValidationService pathValidationService, string detailLevel = "detailed");
    }
}
