# Product Requirements Document (PRD) - CodeLens

*Part of the [[Project_Context]] Map of Content.*

## Vision
CodeLens is an AI-powered code analyzer that works similarly to SonarQube. It analyzes codebases for maintainability, reliability, and code quality, using an LLM to generate deep, contextual insights, detect code smells, and suggest improvements based on C#/.NET best practices.

## Scope & MVP Definition

### 1. AI Analysis Focus (The "Analyzer")
- **Primary Focus**: Code quality and maintainability (code smells, complexity, naming conventions, adherence to SOLID/Clean Code).
- **Engine**: An MCP Client (`CodeLens.Analyzer` / `CodeLens.McpClient`) that orchestrates LLM calls and utilizes tools provided by the MCP Server.

### 2. MCP Server Capabilities (The "Tool Provider")
The `CodeLens.McpServer` will expose the following tools to the LLM:
- **File System Navigation**: `list_dir`, `read_file`, `search_code`.
- **Semantic C# Analysis (Roslyn)**: `get_class_structure`, `find_references`.
- **Git Integration**: `get_commit_history`, `get_diff` (to analyze recent changes).

### 3. User Interface & Trigger Mechanism
- **Trigger**: On-demand via the Web UI. A user enters a local path (or Git repo URL) and clicks "Analyze".
- **Presentation**: A SonarQube-style dashboard built with Blazor WASM. It will feature:
  - High-level grades (A, B, C, etc.) for Maintainability and Quality.
  - A detailed list of specific AI-generated "Issues".
  - Code snippets linked to the issues with AI explanations and remediation suggestions.

### 4. Technical Architecture
- **Frontend**: Blazor WebAssembly. (Fluent UI + Tailwind CSS V4)
- **Backend API**: ASP.NET Core Web API.
- **Database**: PostgreSQL (to store analysis history, project metadata, and issues).
- **AI Integration**: Microsoft Semantic Kernel to run the analysis loops using the MCP tools.
