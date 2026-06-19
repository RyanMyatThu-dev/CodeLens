# Progress Tracker

## Phase 1: Foundation & MCP Integration (Current)
- [x] Initialize `CodeLens.McpServer` project. (See [[0001-mcp-server-architecture]])
- [x] Implement File System Navigation tools (`list_dir`, `read_file`, `search_code`).
- [ ] Implement Git Integration tools (`get_commit_history`, `get_diff`).
- [ ] Implement Semantic C# Analysis tools using Roslyn (`get_class_structure`, `find_references`).
- [ ] Initialize `CodeLens.McpClient` (Analyzer backend). (See [[0004-mcp-client-llm-orchestration]])
- [ ] Connect Client to Server and test basic LLM tool orchestration.

## Phase 2: Web API & Database
- [ ] Setup ASP.NET Core Web API.
- [ ] Setup PostgreSQL database with Entity Framework Core.
- [ ] Design domain models (Project, AnalysisRun, Issue).
- [ ] Create API endpoints to trigger analysis and retrieve results.

## Phase 3: Web UI (Blazor WASM)
- [ ] Initialize Blazor WASM project.
- [ ] Build the "Project Analysis" trigger page.
- [ ] Build the SonarQube-style Dashboard (Grades, Metrics).
- [ ] Build the Issues List component with code snippets.
