using Microsoft.CodeAnalysis;
using System.Collections.Generic;

namespace CodeLens.McpServer.Features.CodeAnalysis
{
    public interface IAnalyzerRule
    {
        string RuleId { get; }
        RuleCategory Category { get; }
        IEnumerable<Finding> Analyze(SyntaxTree tree);
    }
}
