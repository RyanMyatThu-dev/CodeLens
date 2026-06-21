using System.Collections.Generic;

namespace CodeLens.McpServer.Features.CodeExplanation.Models
{
    public class ExplanationResult
    {
        public string Summary { get; set; } = string.Empty;
        public string Language { get; set; } = "C#";
        public List<NamespaceSummary> Namespaces { get; set; } = new();
        public List<UsingDirectiveSummary> Usings { get; set; } = new();
        public List<ClassSummary> Classes { get; set; } = new();
        public List<InterfaceSummary> Interfaces { get; set; } = new();
        public List<EnumSummary> Enums { get; set; } = new();
        public CodeMetricsSummary Metrics { get; set; } = new();
        public List<string> SyntaxDiagnostics { get; set; } = new();
    }
}
