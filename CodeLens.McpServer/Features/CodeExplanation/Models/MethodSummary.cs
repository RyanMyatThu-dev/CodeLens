using System.Collections.Generic;

namespace CodeLens.McpServer.Features.CodeExplanation.Models
{
    public class MethodSummary
    {
        public string Name { get; set; } = string.Empty;
        public string ReturnType { get; set; } = "void";
        public string AccessModifier { get; set; } = "private";
        public string Signature { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public List<ParameterSummary> Parameters { get; set; } = new();
        public List<string> ExceptionsThrown { get; set; } = new();
        public bool IsStatic { get; set; }
        public bool IsVirtual { get; set; }
        public bool IsOverride { get; set; }
        public bool IsAbstract { get; set; }
        public int CyclomaticComplexity { get; set; }
    }
}
