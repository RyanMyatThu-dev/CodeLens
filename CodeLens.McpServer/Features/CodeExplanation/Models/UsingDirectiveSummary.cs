namespace CodeLens.McpServer.Features.CodeExplanation.Models
{
    public class UsingDirectiveSummary
    {
        public string Name { get; set; } = string.Empty;
        public bool IsStatic { get; set; }
        public string? Alias { get; set; }
    }
}
