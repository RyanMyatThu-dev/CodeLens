# FileSystem Vertical Slice

This document describes the design, execution flow, and structural components of the FileSystem slice inside `CodeLens.McpServer`. 

The FileSystem slice provides Model Context Protocol (MCP) tools for directory listing, file reading, and recursive codebase text search.

---

## 🏗️ Architectural Patterns

The FileSystem feature slice is built upon three core design patterns:

### 1. Vertical Slice Architecture
Instead of grouping code by technical concerns (e.g., `Controllers/`, `Services/`, `Models/`), the code is grouped by the business feature or use case:
- Folder: [Features/FileSystem](file:///C:/Users/ryanm/Documents/GitHub/CodeLens/CodeLens.McpServer/Features/FileSystem)
- Everything relevant to this slice resides in this folder, ensuring high cohesion. When we need to modify file-system capabilities, we only touch files inside this slice.

### 2. Thin Tool Handlers
To decouple protocol translation from domain logic:
- The MCP tools in [FileSystemTools.cs](file:///C:/Users/ryanm/Documents/GitHub/CodeLens/CodeLens.McpServer/Features/FileSystem/FileSystemTools.cs) act strictly as controllers.
- They accept string parameters from the LLM, call the domain service, catch and log exceptions, and format the output DTOs into user/LLM-friendly text.
- They contain **no I/O operations**, **no security boundaries**, and **no business rules**.

### 3. Separation of Concerns & Sandboxed Security
All file system accesses undergo sandboxing validation before execution:
- Path validation logic is encapsulated in a dedicated service: [PathValidationService.cs](file:///C:/Users/ryanm/Documents/GitHub/CodeLens/CodeLens.McpServer/Shared/Security/PathValidationService.cs).
- Validates directories against a whitelist of safe directories loaded via the `.NET Options Pattern` ([McpServerOptions.cs](file:///C:/Users/ryanm/Documents/GitHub/CodeLens/CodeLens.McpServer/Shared/Configuration/McpServerOptions.cs)).

---

## 🧩 Key Components

| Component | Responsibility | Path |
| :--- | :--- | :--- |
| **Tool Handler** | Entry point of MCP requests. Handles JSON-RPC parameter mapping and response formatting. | [FileSystemTools.cs](file:///C:/Users/ryanm/Documents/GitHub/CodeLens/CodeLens.McpServer/Features/FileSystem/FileSystemTools.cs) |
| **Domain Interface** | Contract for FileSystem domain operations. | [IFileSystemService.cs](file:///C:/Users/ryanm/Documents/GitHub/CodeLens/CodeLens.McpServer/Features/FileSystem/IFileSystemService.cs) |
| **Domain Service** | Implements the actual reading, searching, and entry retrieving. Enforces directory existence and delegates path validation. | [FileSystemService.cs](file:///C:/Users/ryanm/Documents/GitHub/CodeLens/CodeLens.McpServer/Features/FileSystem/FileSystemService.cs) |
| **Path Validator** | Ensures no directory traversal (`..`) can escape the allowed workspace folder boundaries. | [PathValidationService.cs](file:///C:/Users/ryanm/Documents/GitHub/CodeLens/CodeLens.McpServer/Shared/Security/PathValidationService.cs) |
| **Configuration** | Holds a list of allowed directories configured at startup. | [McpServerOptions.cs](file:///C:/Users/ryanm/Documents/GitHub/CodeLens/CodeLens.McpServer/Shared/Configuration/McpServerOptions.cs) |
| **DTOs** | Decouples internal data structures from external representations. | [FileSystemNodeDto.cs](file:///C:/Users/ryanm/Documents/GitHub/CodeLens/CodeLens.McpServer/Features/FileSystem/Dtos/FileSystemNodeDto.cs) and [CodeSearchMatchDto.cs](file:///C:/Users/ryanm/Documents/GitHub/CodeLens/CodeLens.McpServer/Features/FileSystem/Dtos/CodeSearchMatchDto.cs) |

---

## 🔄 Step-by-Step Request Lifecycle

Below is the execution flow when an LLM requests to read a file (`ReadFileAsync`) or list a directory (`ListDirectory`):

```mermaid
sequenceDiagram
    autonumber
    participant LLM as Client / LLM
    participant Tools as FileSystemTools
    participant Service as FileSystemService
    participant Security as PathValidationService
    participant OS as OS File System

    LLM->>Tools: Call tool (e.g., ReadFileAsync(path))
    Note over Tools: Handles protocol layer
    Tools->>Service: ReadFileAsync(path)
    
    Note over Service: Domain / Business logic
    Service->>Security: IsPathSafe(path, out resolvedPath)
    
    Note over Security: Verifies if path is subpath<br/>of allowed directories
    Security-->>Service: return true / false (resolvedFullPath)
    
    alt Path is unsafe
        Service-->>Tools: Throw UnauthorizedAccessException
        Tools-->>LLM: Return error message string
    else Path is safe
        Service->>OS: ReadAllTextAsync(resolvedFullPath)
        OS-->>Service: file content string
        Service-->>Tools: return file content string
        Tools-->>LLM: Return file content string
    end
```

### Detailed Flow Walkthrough

1. **Routing and Dispatching:**
   The MCP Server runtime receives a JSON-RPC request to execute a tool (e.g., `ListDirectory`). Because [FileSystemTools](file:///C:/Users/ryanm/Documents/GitHub/CodeLens/CodeLens.McpServer/Features/FileSystem/FileSystemTools.cs) is decorated with `[McpServerToolType]`, and its method `ListDirectory` is decorated with `[McpServerTool]`, the MCP server maps parameters and invokes it.
2. **Dependency Injection:**
   The server constructs `FileSystemTools` by passing in `IFileSystemService` (registered as a Singleton in [Program.cs](file:///C:/Users/ryanm/Documents/GitHub/CodeLens/CodeLens.McpServer/Program.cs#L43)).
3. **Delegation to Service:**
   `FileSystemTools.ListDirectory` calls `_fileSystemService.ListDirectoryAsync(path)`.
4. **Sandboxing and Path Canonicalization:**
   `FileSystemService` calls `_pathValidationService.IsPathSafe(path, out var fullPath)`.
   - `PathValidationService` resolves the canonical full path of the request using `Path.GetFullPath(filePath)`. This resolves relative markers like `..` and ensures clean evaluation.
   - It iterates through the configured `AllowedPaths` from `IOptions<McpServerOptions>`.
   - It verifies that `resolvedFullPath` begins with a canonical directory prefix of an allowed path and is terminated correctly (to prevent partial match tricks like `/allowedDir` vs `/allowedDirProject`).
5. **Physical System Access:**
   If validated, the service checks directory existence (`Directory.Exists(fullPath)`) and gets directory entries using `Directory.GetFileSystemEntries(fullPath)`.
6. **Data Mapping:**
   The raw files/directories are mapped into the feature-specific DTO: [FileSystemNodeDto](file:///C:/Users/ryanm/Documents/GitHub/CodeLens/CodeLens.McpServer/Features/FileSystem/Dtos/FileSystemNodeDto.cs), which prevents leaking system-specific properties (like file size, dates, attributes) that aren't requested by the client.
7. **Presentation & Formatting:**
   `FileSystemTools` maps the list of DTOs into a clean Markdown list or custom-formatted string, wrapping everything in a `try/catch` block to handle domain exceptions gracefully (logging them and returning safe error strings instead of crashing the server).
