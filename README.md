# GitHub Copilot Workshop — Hands-On Exercises

This repository contains two self-contained C# projects for a hands-on GitHub Copilot workshop.

## Sessions

| Folder | Topic | Duration |
|--------|-------|----------|
| [`session-1-prompt-engineering/`](session-1-prompt-engineering/) | Prompt Engineering for Developers | 1–1.5 hours |
| [`session-2-advanced-features/`](session-2-advanced-features/) | Copilot Internals & Advanced Features | 1–1.5 hours |

Both sessions use the **TaskFlow API** — a Task Management REST API built with .NET 9, Minimal APIs, and EF Core.

- **Session 1** starts with an intentionally messy codebase. Participants practice prompt engineering to generate, refactor, test, and document code.
- **Session 2** starts with the cleaned-up codebase. Participants learn to customize Copilot through chat instructions, prompt files, and custom agents.

## Prerequisites

- [.NET SDK 9.0+](https://dotnet.microsoft.com/download)
- [VS Code](https://code.visualstudio.com/) with the [GitHub Copilot](https://marketplace.visualstudio.com/items?itemName=GitHub.copilot) and [Copilot Chat](https://marketplace.visualstudio.com/items?itemName=GitHub.copilot-chat) extensions
- A valid GitHub Copilot license

## Quick Start

```bash
# Session 1
cd session-1-prompt-engineering
dotnet build
dotnet run --project src/TaskFlow.Api

# Session 2
cd session-2-advanced-features
dotnet build
dotnet test
dotnet run --project src/TaskFlow.Api
```

See each session's README for detailed exercise instructions.
