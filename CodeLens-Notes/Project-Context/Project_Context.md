# Project Context: CodeLens

## Purpose & Goal
CodeLens aims to be a powerful code analyzer that works similarly to SonarQube, but augmented with AI features. The ultimate goal is to foster an environment of intentional, step-by-step paired programming. The approach strictly avoids "vibe coding," ensuring every architectural decision and line of code is deliberate and understood.

## Core Subjects & Technologies
1. **C# and .NET Core Architecture & Patterns**: Leveraging best practices like Dependency Injection, Options Pattern, and strictly adhering to **Vertical Slice Architecture** (grouping code by feature, not technical concern).
2. **Model Context Protocol (MCP)**: Integrating both an MCP Server (tool provider) and an MCP Client (analyzer).
3. **Deep AI-driven Static Code Analysis**: Performing rigorous, contextual analysis on codebases.
4. **Full Stack App Architecture**: Encompassing Blazor WASM, ASP.NET Core Web API, and PostgreSQL.

## Current State
- **Phase 1**: Establishing the `CodeLens.McpServer` and `CodeLens.McpClient` (Analyzer).
- **Learning Philosophy**: Focuses on deep learning, requiring detailed explanations of C# patterns and best practices before and during implementation.

## Documentation Structure & Map of Content (MOC)
This Obsidian vault serves as the single source of truth. Navigate the vault through these core pillars:

### 🎯 Core Project Context
- [[PRD]] - The Product Requirements Document and MVP scope.
- [[Progress_Tracker]] - Our step-by-step roadmap and current status.
- Foundational goals & rules: [[MISSION]], [[NOTES]], [[RESOURCES]]
- Vertical Feature Slices: [[FileSystem_Slice]]

### 🧠 Knowledge Base
- **Learning Records**: Notes from implemented features and patterns (e.g., [[0001-options-pattern]], [[0002-llm-orchestration]], [[0003-swallowing-exceptions]], [[0004-http-interceptors-and-quotas]], [[0005-openai-compatibility]], [[0006-model-separation-in-vertical-slices]]).
- **Documents to Read**: Reading resources for each lesson (e.g., [[0001-mcp-server-architecture]], [[0002-options-pattern]], [[0003-wiring-di]], [[0004-mcp-client-llm-orchestration]], [[0005-semantic-kernel-basics]], [[0006-user-secrets]], [[0007-exception-details]], [[0008-api-rate-limits]], [[0009-http-interceptors]], [[0010-openai-compatible-endpoints]]).
