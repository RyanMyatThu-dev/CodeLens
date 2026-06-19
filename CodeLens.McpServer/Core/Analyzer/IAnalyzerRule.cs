using Microsoft.CodeAnalysis;
using System.Collections.Generic;

namespace CodeLens.McpServer.Core.Analyzer
{
    public interface IAnalyzerRule
    {
        string RuleId { get; }
        RuleCategory Category { get; }
        IEnumerable<Finding> Analyze(SyntaxTree tree);
    }
}
