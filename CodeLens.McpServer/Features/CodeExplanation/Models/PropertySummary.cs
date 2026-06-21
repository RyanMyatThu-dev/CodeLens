namespace CodeLens.McpServer.Features.CodeExplanation.Models
{
    public class PropertySummary
    {
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string AccessModifier { get; set; } = "public";
        public bool HasGetter { get; set; }
        public bool HasSetter { get; set; }
        public bool IsStatic { get; set; }
    }
}
