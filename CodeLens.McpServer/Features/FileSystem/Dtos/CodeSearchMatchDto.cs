namespace CodeLens.McpServer.Features.FileSystem.Dtos
{
    public class CodeSearchMatchDto
    {
        public string RelativePath { get; set; } = string.Empty;
        public int LineNumber { get; set; }
        public string Content { get; set; } = string.Empty;
    }
}
