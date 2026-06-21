using Microsoft.CodeAnalysis;
using System.Collections.Generic;
using CodeLens.McpServer.Features.CodeAnalysis.Models;

namespace CodeLens.McpServer.Features.CodeAnalysis
{
    public interface IAnalyzerRule
    {
        string RuleId { get; }
        RuleCategory Category { get; }
        IEnumerable<Finding> Analyze(SyntaxTree tree);
    }
}
