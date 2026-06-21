using System.Collections.Generic;
using System.Threading.Tasks;
using CodeLens.McpServer.Features.FileSystem.Models;

namespace CodeLens.McpServer.Features.FileSystem
{
    public interface IFileSystemService
    {
        Task<IEnumerable<FileSystemNode>> ListDirectoryAsync(string path);
        Task<string> ReadFileAsync(string path);
        Task<IEnumerable<CodeSearchMatch>> SearchCodeAsync(string directory, string searchTerm);
    }
}
