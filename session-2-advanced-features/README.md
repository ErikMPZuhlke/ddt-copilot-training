# Session 2 — Copilot Internals & Advanced Features

## Project: **TaskFlow API** (Complete Edition)

This is the **cleaned-up version** of the TaskFlow API from Session 1. It incorporates modern C# patterns: primary constructors, records, `TimeProvider`, server-side filtering, and a `Tag` entity with many-to-many support.

In this session you'll focus on **customizing GitHub Copilot** for your team and project through chat instructions, prompt files, and custom agents.

---

## Prerequisites

| Tool | Version |
|------|---------|
| [.NET SDK](https://dotnet.microsoft.com/download) | 9.0+ |
| [VS Code](https://code.visualstudio.com/) | Latest |
| [GitHub Copilot extension](https://marketplace.visualstudio.com/items?itemName=GitHub.copilot) | Latest |
| [GitHub Copilot Chat extension](https://marketplace.visualstudio.com/items?itemName=GitHub.copilot-chat) | Latest |

## Getting Started

```bash
# 1. Restore & build
dotnet build

# 2. Run tests
dotnet test

# 3. Run the API
dotnet run --project src/TaskFlow.Api
```

---

## Project Structure

```
session-2-advanced-features/
├── TaskFlow.sln
├── .github/
│   ├── copilot-instructions.md          # Exercise 2.2 — Chat instructions (template)
│   ├── prompts/
│   │   ├── generate-tests.prompt.md     # Exercise 2.3 — Reusable prompt file
│   │   ├── new-endpoint.prompt.md       # Exercise 2.3 — Reusable prompt file
│   │   └── generate-api-docs.prompt.md  # Exercise 2.3 — Reusable prompt file
│   └── agents/
│       ├── security-reviewer.agent.md   # Exercise 2.4 — Custom agent
│       └── test-generator.agent.md      # Exercise 2.4 — Custom agent
├── src/TaskFlow.Api/
│   ├── Program.cs                       # Bootstrap with TimeProvider
│   ├── Models/
│   │   ├── TaskItem.cs                  # Entity with IsOverdue(TimeProvider) method
│   │   ├── TaskItemStatus.cs
│   │   ├── Category.cs
│   │   └── Tag.cs                       # Many-to-many with TaskItem
│   ├── DTOs/
│   │   └── TaskDtos.cs                  # Records: CreateTaskRequest, UpdateTaskRequest, TaskResponse
│   ├── Data/
│   │   └── AppDbContext.cs              # Primary constructor, seed data
│   ├── Services/
│   │   ├── ITaskService.cs              # Returns TaskResponse DTOs
│   │   └── TaskService.cs              # Clean: primary constructor, server-side filtering
│   └── Endpoints/
│       ├── TaskEndpoints.cs
│       ├── CategoryEndpoints.cs
│       └── TagEndpoints.cs
└── tests/TaskFlow.Api.Tests/
    └── UnitTest1.cs                     # Sample tests
```

---

## Key Differences from Session 1

| Aspect | Session 1 (Messy) | Session 2 (Clean) |
|--------|-------------------|-------------------|
| Constructors | Old-style `ctor` | Primary constructors |
| DTOs | Mutable classes | Immutable records |
| Time | `DateTime.Now` | `TimeProvider` (injected) |
| Filtering | In-memory (loads all rows) | Server-side `IQueryable` |
| Status parsing | String if/else chains | Enum binding |
| Overdue check | Duplicated in 2 methods | `IsOverdue(TimeProvider)` on entity |
| Tags | Missing | Full many-to-many support |

---

## Background: How Copilot Works

Before the exercises, here's a mental model of what happens when you interact with Copilot:

1. **Context gathering** — Copilot collects: the current file, open tabs, workspace structure, chat instructions, referenced files, and any MCP tool outputs
2. **Tokenization** — Everything is converted to tokens (subword pieces). A 200-char variable name costs more tokens than `id`
3. **Context window** — There's a finite budget (~128K–200K tokens). Copilot prioritizes: your current prompt → instructions → nearby code → workspace files
4. **Generation** — The model produces a completion or chat response
5. **IDE completions vs Chat** — Completions use a smaller, faster model focused on the current cursor position. Chat uses a larger model with broader context

**Implication:** Keeping your instructions concise, your prompts clear, and your file structure logical directly improves Copilot's output quality.

---

## Exercises

### Exercise 2.2 — Create Chat Instructions

**Goal:** Fill in the `.github/copilot-instructions.md` file so Copilot automatically follows your team's coding standards.

**Open `.github/copilot-instructions.md`** — it has a template with commented-out suggestions.

**Steps:**
1. Uncomment and customize each section based on the patterns you see in this project
2. Be concise — every line costs context tokens
3. Test it by opening Copilot Chat and asking: *"Add a new Priority enum to replace the int-based priority"*
4. Observe whether Copilot follows your instructions (file-scoped namespaces, records, etc.)

**Example finished instructions:**

```markdown
## Code Style
- Use file-scoped namespaces
- Use primary constructors for dependency injection
- Prefer records for DTOs and value objects
- Use `DateTimeOffset` — never `DateTime`
- Inject `TimeProvider` instead of calling `DateTime.Now` / `DateTime.UtcNow`
- Use collection expressions `[]` instead of `new List<T>()`

## Architecture
- Minimal API with endpoint classes in `Endpoints/` folder
- Services behind interfaces, registered as Scoped in DI
- EF Core with In-Memory provider for development
- All endpoints return DTO records, never EF entities directly

## Build and Test
- Build: `dotnet build`
- Test: `dotnet test`
- Run: `dotnet run --project src/TaskFlow.Api`

## Conventions
- Async methods must end with `Async` suffix (except endpoint lambdas)
- Use switch expressions instead of if/else chains
- Each endpoint group lives in its own static class
```

**What to observe:**
- Open a new chat after saving the file — instructions load on each new session
- Ask Copilot to generate code and see if it follows your rules
- Try being too verbose vs. too concise, and observe the impact

---

### Exercise 2.3 — Work with Prompt Files

**Goal:** Understand and use the reusable prompt files in `.github/prompts/`.

Three prompt files are provided as starting points:

| File | Purpose |
|------|---------|
| `generate-tests.prompt.md` | Generate xUnit tests for a service |
| `new-endpoint.prompt.md` | Scaffold a new endpoint group |
| `generate-api-docs.prompt.md` | Generate API documentation |

**Steps:**

1. **Use an existing prompt:**
   - In Copilot Chat, type `/` to see available prompts
   - Select `generate-tests` and point it at `TaskService.cs`
   - Observe how the prompt's instructions shape the output

2. **Create your own prompt file:**
   Create a new file `.github/prompts/refactor-to-modern-csharp.prompt.md`:

   ```markdown
   ---
   description: "Refactor a C# file to use modern language features"
   agent: "agent"
   ---
   Refactor the provided code to use modern C# features:

   - Replace class-based DTOs with records
   - Use primary constructors for DI
   - Replace if/else chains with switch expressions
   - Use collection expressions where applicable
   - Use pattern matching (`is not null`, `is { }`)
   - Use file-scoped namespaces if not already present

   Keep the public API surface identical. Only change implementation details.
   ```

3. **Test your prompt:**
   - Type `/` in chat, select your new prompt
   - Apply it to one of the Session 1 files to see it in action

**What to observe:**
- Prompt files are **reusable** — anyone on the team can use them
- The `description` field helps Copilot (and developers) find the right prompt
- They serve as **living documentation** of your team's engineering standards
- The `agent` field in frontmatter controls which mode runs the prompt

---

### Exercise 2.4 — Custom Agents

**Goal:** Understand custom agents and try the pre-built ones.

Two agents are provided in `.github/agents/`:

| Agent | Purpose | Tools |
|-------|---------|-------|
| `security-reviewer` | Scans code for security issues | `read`, `search` (read-only) |
| `test-generator` | Generates test suites | `read`, `search`, `edit` |

**Steps:**

1. **Use the Security Reviewer agent:**
   - In Copilot Chat, open the agent/mode selector (the dropdown at the top left)
   - Select **security-reviewer**
   - Ask: *"Review the entire src/TaskFlow.Api project for security issues"*
   - Observe: it reads files, searches for patterns, and reports findings — but **never modifies code**

2. **Use the Test Generator agent:**
   - Switch to **test-generator**
   - Ask: *"Generate tests for the TaskService"*
   - Observe: it reads the service, then creates/edits test files

3. **Create your own agent:**
   Create `.github/agents/docs-writer.agent.md`:

   ```markdown
   ---
   description: "Use when generating or updating project documentation. Creates README files, API docs, and changelog entries."
   tools: [read, search, edit]
   ---
   You are a **Documentation Writer** for .NET projects.

   ## Approach
   1. Read the source files to understand the codebase
   2. Generate clear, well-structured Markdown documentation
   3. Include code examples extracted from the actual codebase
   4. Follow the project's existing documentation style

   ## Constraints
   - DO NOT modify source code files
   - ONLY create or edit Markdown files
   - Use real examples from the codebase, not fabricated ones

   ## Output Format
   - Use proper Markdown with headers, tables, and code blocks
   - Include a table of contents for documents longer than 3 sections
   ```

4. **Test your agent:**
   - Select **docs-writer** from the agent picker
   - Ask: *"Create a CONTRIBUTING.md file for this project"*

**What to observe:**
- The `tools` field restricts what the agent can do (security reviewer can't edit!)
- The `description` field is crucial — it's how other agents find subagents
- Agents provide **role isolation**: a security agent shouldn't fix code, just report
- `user-invocable: false` would hide an agent from the picker (useful for subagent-only roles)

---

### Exercise 2.5 — Combine Everything

**Goal:** See how instructions, prompts, and agents work together.

**Scenario:** Add a `Priority` enum to replace the integer-based priority field.

1. Make sure your **chat instructions** define the coding style
2. Use the **`new-endpoint` prompt** as a reference for the pattern
3. Ask Copilot (or the **test-generator agent**) to update the tests
4. Use the **security-reviewer agent** to verify no issues were introduced

This mirrors a real workflow where team-level instructions set the baseline, prompts standardize recurring tasks, and agents specialize in domains.

---

## Tips for Effective Customization

| Principle | Details |
|-----------|---------|
| **Keep instructions minimal** | Every token in `copilot-instructions.md` is loaded for *every* chat. Less is more. |
| **One prompt = one task** | Don't combine "generate and test and deploy" in a single prompt file. |
| **Restrict agent tools** | Give agents only the tools they need. Read-only agents shouldn't have `edit`. |
| **Use `description` well** | It's the discovery surface — include trigger phrases and keywords. |
| **Version control everything** | All `.github/` customizations go in the repo — team-shared by default. |
| **Test iteratively** | Create → Test → Refine. Prompts and agents improve with iteration. |

---

## Quick Reference: Customization File Locations

```
.github/
├── copilot-instructions.md           # Always-on workspace instructions
├── prompts/
│   └── *.prompt.md                   # On-demand reusable prompts (type / in chat)
├── agents/
│   └── *.agent.md                    # Custom agent personas (agent selector)
└── instructions/
    └── *.instructions.md             # File-pattern-scoped instructions (applyTo)
```

User-level customizations (not shared with team):
```
%APPDATA%\Code\User\prompts\          # Personal prompts, instructions, agents
```
