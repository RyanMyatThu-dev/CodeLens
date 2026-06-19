using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ModelContextProtocol;
using ModelContextProtocol.Server;
using System.ComponentModel;

namespace CodeLens.McpServer.Features.FileSystem
{
    [McpServerToolType]
    public class FileSystemTools
    {
        private readonly IFileSystemService _fileSystemService;
        private readonly ILogger<FileSystemTools> _logger;

        public FileSystemTools(IFileSystemService fileSystemService, ILogger<FileSystemTools> logger)
        {
            _fileSystemService = fileSystemService ?? throw new ArgumentNullException(nameof(fileSystemService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        [McpServerTool]
        [Description("Lists the contents of a directory.")]
        public async Task<string> ListDirectory([Description("The directory path to list.")] string path)
        {
            try
            {
                var nodes = await _fileSystemService.ListDirectoryAsync(path);
                
                var sb = new StringBuilder();
                sb.AppendLine($"Contents of {path}:");
                foreach (var node in nodes)
                {
                    sb.AppendLine($"[{(node.IsDirectory ? "DIR" : "FILE")}] {node.Name}");
                }
                return sb.ToString();
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to list directory: {Path}", path);
                return $"Error listing directory: {ex.Message}";
            }
        }

        [McpServerTool]
        [Description("Reads the contents of a text file.")]
        public async Task<string> ReadFileAsync([Description("The file path to read.")] string path)
        {
            try
            {
                return await _fileSystemService.ReadFileAsync(path);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to read file: {Path}", path);
                return $"Error reading file: {ex.Message}";
            }
        }

        [McpServerTool]
        [Description("Searches for a specific term inside files within a directory recursively.")]
        public async Task<string> SearchCode([Description("The directory path to search in.")] string directory, [Description("The string term to search for.")] string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return "Error: Search term cannot be empty.";
            }

            try
            {
                var matches = await _fileSystemService.SearchCodeAsync(directory, searchTerm);
                var matchList = matches.ToList();

                if (!matchList.Any())
                {
                    return $"No matches found for '{searchTerm}' in '{directory}'.";
                }

                var sb = new StringBuilder();
                sb.AppendLine($"Search results for '{searchTerm}' in '{directory}':");
                foreach (var match in matchList)
                {
                    sb.AppendLine($"{match.RelativePath}:{match.LineNumber} > {match.Content}");
                }

                return sb.ToString();
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to search code: {Directory}", directory);
                return $"Error searching code: {ex.Message}";
            }
        }
    }
}
