namespace CodeLens.McpServer.Features.CodeExplanation.Models
{
    public class CodeMetricsSummary
    {
        public int TotalLines { get; set; }
        public int CodeLines { get; set; }
        public int CommentLines { get; set; }
        public double CommentRatio { get; set; }
    }
}
