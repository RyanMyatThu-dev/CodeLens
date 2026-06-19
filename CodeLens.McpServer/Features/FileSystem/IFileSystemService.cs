using System.Collections.Generic;
using System.Threading.Tasks;
using CodeLens.McpServer.Features.FileSystem.Dtos;

namespace CodeLens.McpServer.Features.FileSystem
{
    public interface IFileSystemService
    {
        Task<IEnumerable<FileSystemNodeDto>> ListDirectoryAsync(string path);
        Task<string> ReadFileAsync(string path);
        Task<IEnumerable<CodeSearchMatchDto>> SearchCodeAsync(string directory, string searchTerm);
    }
}
