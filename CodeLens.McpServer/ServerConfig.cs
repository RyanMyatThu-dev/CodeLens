using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace CodeLens.McpServer
{
    public class ServerConfig
    {
        /// <summary>
        /// The list of safe directory paths that the server is allowed to read files from.
        /// </summary>
        public List<string> AllowedPaths { get; set; } = new();

        /// <summary>
        /// Adds a workspace directory to the allowed safe paths.
        /// </summary>
        public void AddAllowedPath(string path)
        {
            if (string.IsNullOrWhiteSpace(path)) return;
            try
            {
                var fullPath = Path.GetFullPath(path);
                if (!AllowedPaths.Contains(fullPath))
                {
                    AllowedPaths.Add(fullPath);
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"[Config] Failed to resolve and add allowed path '{path}': {ex.Message}");
            }
        }

        /// <summary>
        /// Validates that a file path is safe and does not escape any allowed paths.
        /// </summary>
        public bool IsPathSafe(string filePath, out string resolvedFullPath)
        {
            resolvedFullPath = string.Empty;
            if (string.IsNullOrWhiteSpace(filePath))
            {
                return false;
            }

            try
            {
                // Resolve path relative to current directory if not fully rooted, and canonicalize it
                resolvedFullPath = Path.GetFullPath(filePath);

                // Ensure it resides under at least one of the allowed directories
                foreach (var allowedPath in AllowedPaths)
                {
                    var canonicalAllowed = Path.GetFullPath(allowedPath);

                    // Simple path boundary checks
                    if (resolvedFullPath.StartsWith(canonicalAllowed, StringComparison.OrdinalIgnoreCase))
                    {
                        // Match directory boundaries exactly (e.g., /app/src matches /app/src/Program.cs but not /app/src_other/Program.cs)
                        if (resolvedFullPath.Length == canonicalAllowed.Length ||
                            resolvedFullPath[canonicalAllowed.Length] == Path.DirectorySeparatorChar ||
                            resolvedFullPath[canonicalAllowed.Length] == Path.AltDirectorySeparatorChar ||
                            canonicalAllowed.EndsWith(Path.DirectorySeparatorChar.ToString()) ||
                            canonicalAllowed.EndsWith(Path.AltDirectorySeparatorChar.ToString()))
                        {
                            return true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"[Config] Path safety validation threw exception for '{filePath}': {ex.Message}");
            }

            return false;
        }
    }
}
