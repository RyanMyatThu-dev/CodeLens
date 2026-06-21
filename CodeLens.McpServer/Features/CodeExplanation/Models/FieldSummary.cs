namespace CodeLens.McpServer.Features.CodeExplanation.Models
{
    public class FieldSummary
    {
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string AccessModifier { get; set; } = "private";
        public bool IsReadOnly { get; set; }
        public bool IsStatic { get; set; }
    }
}
