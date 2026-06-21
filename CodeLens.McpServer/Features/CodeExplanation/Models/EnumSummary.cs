using System.Collections.Generic;

namespace CodeLens.McpServer.Features.CodeExplanation.Models
{
    public class EnumSummary
    {
        public string Name { get; set; } = string.Empty;
        public string AccessModifier { get; set; } = "private";
        public string Description { get; set; } = string.Empty;
        public List<string> Members { get; set; } = new();
    }
}
