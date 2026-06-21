namespace CodeLens.McpServer.Features.FileSystem.Models
{
    public class CodeSearchMatch
    {
        public string RelativePath { get; set; } = string.Empty;
        public int LineNumber { get; set; }
        public string Content { get; set; } = string.Empty;
    }
}
