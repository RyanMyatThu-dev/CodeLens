using System.Collections.Generic;

namespace CodeLens.McpServer.Shared.Configuration
{
    public class McpServerOptions
    {
        public const string SectionName = "McpServer";

        /// <summary>
        /// The list of safe directory paths that the server is allowed to read files from.
        /// </summary>
        public List<string> AllowedPaths { get; set; } = new();
    }
}
