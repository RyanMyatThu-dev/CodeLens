using Microsoft.CodeAnalysis;

namespace CodeLens.McpServer.Features.CodeAnalysis.Models
{
    public class Finding
    {
        public string RuleId { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public FindingSeverity Severity { get; set; }
        public RuleCategory Category { get; set; }
        public FileLinePositionSpan Location { get; set; }
    }
}
