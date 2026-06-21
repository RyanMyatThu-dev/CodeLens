using System.Collections.Generic;

namespace CodeLens.McpServer.Features.CodeExplanation.Models
{
    public class InterfaceSummary
    {
        public string Name { get; set; } = string.Empty;
        public string AccessModifier { get; set; } = "private";
        public List<string> BaseInterfaces { get; set; } = new();
        public string Description { get; set; } = string.Empty;
        public List<PropertySummary> Properties { get; set; } = new();
        public List<MethodSummary> Methods { get; set; } = new();
    }
}
