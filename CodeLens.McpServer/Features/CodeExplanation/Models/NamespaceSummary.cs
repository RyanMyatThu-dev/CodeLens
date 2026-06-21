using System.Collections.Generic;

namespace CodeLens.McpServer.Features.CodeExplanation.Models
{
    public class NamespaceSummary
    {
        public string Name { get; set; } = string.Empty;
        public List<string> DeclaredTypes { get; set; } = new();
    }
}
