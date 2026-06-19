namespace CodeLens.McpServer.Shared.Security
{
    public interface IPathValidationService
    {
        /// <summary>
        /// Validates that a file path is safe and does not escape any allowed paths.
        /// </summary>
        /// <param name="filePath">The incoming file path to validate.</param>
        /// <param name="resolvedFullPath">The resolved, canonical full path if safe; otherwise empty.</param>
        /// <returns>True if the path is allowed, false otherwise.</returns>
        bool IsPathSafe(string filePath, out string resolvedFullPath);
    }
}
