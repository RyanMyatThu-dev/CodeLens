using CodeLens.McpServer.Core.Shared;
using ModelContextProtocol.Server;
using System;
using System.ComponentModel;
using System.Threading.Tasks;

namespace CodeLens.McpServer.Core.Explanation
{
    [McpServerToolType]
    public class CodeAnalysisTools
    {
        private readonly ICodeExplainerService _explainerService;
        private readonly Security.IPathValidationService _pathValidationService;

        public CodeAnalysisTools(ICodeExplainerService explainerService, Security.IPathValidationService pathValidationService)
        {
            _explainerService = explainerService ?? throw new ArgumentNullException(nameof(explainerService));
            _pathValidationService = pathValidationService ?? throw new ArgumentNullException(nameof(pathValidationService));
        }

        [McpServerTool]
        [Description("Analyzes and explains a C# code snippet or C# source file. It returns a detailed, structured JSON output containing namespaces, imports, class signatures, fields, properties, method signatures, parameters, doc comments, basic metrics (lines of code/comments), estimated cyclomatic complexity, and compiler/syntax diagnostic warnings.")]
        public async Task<ExplanationResult> ExplainCode(
            [Description("The raw C# source code string to analyze and explain. Optional if filePath is specified.")] string? code = null,
            [Description("The local file path of the C# source file to analyze and explain. File path must reside within the permitted workspace directory. Optional if code is specified.")] string? filePath = null,
            [Description("The depth of structural breakdown. Options: 'summary' (basic structure), 'detailed' (default; includes signatures and parameters), or 'deep' (adds fields and full details).")] string detailLevel = "detailed")
        {
            if (string.IsNullOrWhiteSpace(code) && string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("You must provide either the 'code' string or the 'filePath' to explain.");
            }

            try
            {
                if (!string.IsNullOrWhiteSpace(filePath))
                {
                    // Explains from safe file path
                    return await _explainerService.ExplainFileAsync(filePath, _pathValidationService, detailLevel);
                }

                // Explains raw code string
                return _explainerService.Explain(code!, detailLevel);
            }
            catch (UnauthorizedAccessException uex)
            {
                Console.Error.WriteLine($"[Security Error] ExplainCode failed: {uex.Message}");
                throw;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"[Error] ExplainCode failed: {ex.Message}");
                throw;
            }
        }
    }
}
