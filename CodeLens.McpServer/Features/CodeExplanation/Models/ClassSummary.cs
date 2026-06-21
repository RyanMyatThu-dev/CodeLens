using System.Collections.Generic;

namespace CodeLens.McpServer.Features.CodeExplanation.Models
{
    public class ClassSummary
    {
        public string Name { get; set; } = string.Empty;
        public string AccessModifier { get; set; } = "private";
        public string? BaseClass { get; set; }
        public List<string> ImplementedInterfaces { get; set; } = new();
        public string Description { get; set; } = string.Empty;
        public List<FieldSummary> Fields { get; set; } = new();
        public List<PropertySummary> Properties { get; set; } = new();
        public List<MethodSummary> Methods { get; set; } = new();
        public bool IsStatic { get; set; }
        public bool IsAbstract { get; set; }
        public bool IsSealed { get; set; }
        public int LineCount { get; set; }
    }
}
