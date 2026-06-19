using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using CodeLens.McpServer.Shared.Security;
using CodeLens.McpServer.Features.FileSystem.Dtos;

namespace CodeLens.McpServer.Features.FileSystem
{
    public class FileSystemService : IFileSystemService
    {
        private readonly IPathValidationService _pathValidationService;

        public FileSystemService(IPathValidationService pathValidationService)
        {
            _pathValidationService = pathValidationService ?? throw new ArgumentNullException(nameof(pathValidationService));
        }

        public Task<IEnumerable<FileSystemNodeDto>> ListDirectoryAsync(string path)
        {
            if (!_pathValidationService.IsPathSafe(path, out var fullPath))
            {
                throw new UnauthorizedAccessException($"Access to the path '{path}' is denied or outside allowed workspace bounds.");
            }

            if (!Directory.Exists(fullPath))
            {
                throw new DirectoryNotFoundException($"Directory '{path}' does not exist.");
            }

            var entries = Directory.GetFileSystemEntries(fullPath);
            var results = entries.Select(entry => new FileSystemNodeDto
            {
                Name = Path.GetFileName(entry),
                IsDirectory = Directory.Exists(entry)
            });

            return Task.FromResult(results);
        }

        public async Task<string> ReadFileAsync(string path)
        {
            if (!_pathValidationService.IsPathSafe(path, out var fullPath))
            {
                throw new UnauthorizedAccessException($"Access to the path '{path}' is denied or outside allowed workspace bounds.");
            }

            if (!File.Exists(fullPath))
            {
                throw new FileNotFoundException($"File '{path}' does not exist.");
            }

            return await File.ReadAllTextAsync(fullPath);
        }

        public Task<IEnumerable<CodeSearchMatchDto>> SearchCodeAsync(string directory, string searchTerm)
        {
            if (!_pathValidationService.IsPathSafe(directory, out var fullPath))
            {
                throw new UnauthorizedAccessException($"Access to the directory '{directory}' is denied or outside allowed workspace bounds.");
            }

            if (!Directory.Exists(fullPath))
            {
                throw new DirectoryNotFoundException($"Directory '{directory}' does not exist.");
            }

            var results = new List<CodeSearchMatchDto>();
            var files = Directory.GetFiles(fullPath, "*.*", SearchOption.AllDirectories);

            foreach (var file in files)
            {
                if (file.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}") || 
                    file.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}") ||
                    file.Contains($"{Path.DirectorySeparatorChar}.git{Path.DirectorySeparatorChar}"))
                {
                    continue;
                }

                try
                {
                    var lines = File.ReadLines(file);
                    int lineNumber = 1;
                    foreach (var line in lines)
                    {
                        if (line.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
                        {
                            results.Add(new CodeSearchMatchDto
                            {
                                RelativePath = Path.GetRelativePath(fullPath, file),
                                LineNumber = lineNumber,
                                Content = line.Trim()
                            });
                        }
                        lineNumber++;
                    }
                }
                catch
                {
                    // Ignore files that cannot be read as text
                }
            }

            return Task.FromResult<IEnumerable<CodeSearchMatchDto>>(results);
        }
    }
}
