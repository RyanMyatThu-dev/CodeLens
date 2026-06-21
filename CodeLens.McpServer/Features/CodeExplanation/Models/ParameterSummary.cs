namespace CodeLens.McpServer.Features.CodeExplanation.Models
{
    public class ParameterSummary
    {
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string? DefaultValue { get; set; }
        public string Modifiers { get; set; } = string.Empty;
    }
}
