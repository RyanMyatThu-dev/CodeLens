using System;
using System.IO;
using Microsoft.Extensions.Options;
using CodeLens.McpServer.Shared.Configuration;

namespace CodeLens.McpServer.Shared.Security
{
    public class PathValidationService : IPathValidationService
    {
        private readonly McpServerOptions _options;

        // Dependency Injection automatically provides the options
        public PathValidationService(IOptions<McpServerOptions> options)
        {
            _options = options?.Value ?? throw new ArgumentNullException(nameof(options));
        }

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
                foreach (var allowedPath in _options.AllowedPaths)
                {
                    var canonicalAllowed = Path.GetFullPath(allowedPath);

                    // Simple path boundary checks
                    if (resolvedFullPath.StartsWith(canonicalAllowed, StringComparison.OrdinalIgnoreCase))
                    {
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
                Console.Error.WriteLine($"[Security] Path validation threw exception for '{filePath}': {ex.Message}");
            }

            return false;
        }
    }
}
