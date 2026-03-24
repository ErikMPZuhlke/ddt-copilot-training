# Session 1 — Prompt Engineering for Developers

## Project: **TaskFlow API**

A Task Management REST API built with **.NET 9**, **Minimal APIs**, and **EF Core (In-Memory)**. The project is intentionally written with several code-quality issues so you can practice using GitHub Copilot to generate, refactor, test, and document code through effective prompting.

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

# 2. Run the API
dotnet run --project src/TaskFlow.Api

# 3. Test an endpoint (in another terminal)
curl http://localhost:5199/api/tasks
```

The API starts with **seed data** (4 tasks, 3 categories) so you can immediately query it.

---

## Project Structure

```
session-1-prompt-engineering/
├── TaskFlow.sln
├── src/TaskFlow.Api/
│   ├── Program.cs                  # App bootstrap
│   ├── Models/
│   │   ├── TaskItem.cs             # Task entity
│   │   ├── TaskItemStatus.cs       # Status enum
│   │   └── Category.cs             # Category entity
│   ├── DTOs/
│   │   ├── CreateTaskRequest.cs    # Create DTO (mutable class — smell!)
│   │   └── UpdateTaskRequest.cs    # Update DTO (string-based status — smell!)
│   ├── Data/
│   │   └── AppDbContext.cs         # EF Core context + seed data
│   ├── Services/
│   │   ├── ITaskService.cs         # Service interface
│   │   └── TaskService.cs          # ⚠️ Intentionally messy — your refactoring target
│   └── Endpoints/
│       ├── TaskEndpoints.cs        # Task CRUD endpoints
│       └── CategoryEndpoints.cs    # Category endpoints
└── tests/TaskFlow.Api.Tests/
    └── UnitTest1.cs                # Empty — your testing target
```

---

## Exercises

### Exercise 1 — Generate Code from a Structured Prompt (Context First)

**Goal:** Use a well-structured prompt to generate a new `Tag` entity and API endpoints.

**What to do:** Open Copilot Chat and use a structured prompt to generate a `Tag` feature. The idea is to practice the **Context → Instruction → Input → Output → Constraints** pattern.

**Example prompt to try:**

```
Context: I'm working on a .NET 9 Minimal API project using EF Core with an
In-Memory database. The project uses file-scoped namespaces and follows
the patterns in TaskEndpoints.cs and TaskItem.cs.

Task: Create a Tag feature with the following:
1. A Tag model (Id, Name) in Models/Tag.cs
2. A many-to-many relationship between TaskItem and Tag
3. CRUD endpoints in Endpoints/TagEndpoints.cs following the pattern in TaskEndpoints.cs
4. Register the new endpoints in Program.cs

Constraints:
- Use the same coding style as the existing code
- Keep the Tag model simple — just Id and Name
- The TagEndpoints class should be a static class with a MapTagEndpoints extension method
```

**What to observe:**
- How providing file context (`TaskEndpoints.cs`, `TaskItem.cs`) improves output quality
- How constraints narrow the output to exactly what you need
- Try with and without the context/constraints to see the difference

---

### Exercise 2 — Refactor Existing Code Using Context

**Goal:** Use Copilot to refactor the intentionally messy `TaskService.cs`.

**Open `src/TaskFlow.Api/Services/TaskService.cs`** — it has these deliberate issues:

| # | Code Smell | What's Wrong |
|---|-----------|--------------|
| 1 | `DateTime.Now` | Not testable; use `TimeProvider` instead |
| 2 | In-memory filtering | Loads all rows then filters in C# instead of using LINQ-to-SQL |
| 3 | Duplicated overdue logic | Same check copy-pasted in `GetAllTasksAsync` and `GetTaskByIdAsync` |
| 4 | String-based filtering | `if/else` chains comparing strings like `"pending"` instead of using the enum |
| 5 | Mixed validation | Validation rules embedded in the service instead of separated |
| 6 | Old-style constructor | Could use a C# 12 primary constructor |
| 7 | Mutable DTO classes | `CreateTaskRequest` / `UpdateTaskRequest` should be records |

**Suggested prompts to try (progressive refinement):**

```
# Step 1 — Ask for an analysis first
Look at TaskService.cs and identify all code smells, anti-patterns,
and opportunities to use modern C# features. List them.

# Step 2 — Refactor one thing at a time
Refactor TaskService to use TimeProvider instead of DateTime.Now.
Inject it via a primary constructor.

# Step 3 — Tackle the big one
Refactor GetAllTasksAsync to:
- Build the filter and sort as IQueryable (executed in the database)
- Use the TaskItemStatus enum directly instead of string comparison
- Extract the overdue-check into a reusable method on TaskItem
```

**What to observe:**
- Progressive prompting: start broad, then narrow
- Before/after comparison of the refactored code
- How having the file open gives Copilot full context

---

### Exercise 3 — Write Unit Tests with an Improved Prompt

**Goal:** Use Copilot to generate meaningful unit tests for `TaskService`.

**Open `tests/TaskFlow.Api.Tests/UnitTest1.cs`** — it's empty and waiting for your tests.

**Suggested prompt:**

```
Act as a senior .NET engineer. Generate unit tests for TaskService using:
- xUnit with [Fact] and [Theory]
- EF Core InMemory provider (create a fresh DB per test using Guid.NewGuid())
- Arrange / Act / Assert pattern
- Descriptive names: MethodName_Scenario_ExpectedResult

Cover these scenarios for GetAllTasksAsync:
1. Returns all seeded tasks when no filter is provided
2. Filters by status correctly
3. Sorts by priority descending
4. Marks overdue tasks correctly

And for CreateTaskAsync:
1. Creates a task with valid input
2. Throws when title is empty
3. Throws when priority is out of range (< 1 or > 5)
4. Throws when category does not exist
```

**Run the tests:**

```bash
dotnet test
```

**What to observe:**
- How the persona guidance ("senior .NET engineer") affects code quality
- How explicit scenario lists prevent Copilot from generating superficial tests
- Try adding `[Theory]` with `[InlineData]` for parameterized edge cases

---

### Exercise 4 — Generate Documentation from the Codebase

**Goal:** Use Copilot to create API documentation.

**Suggested prompt:**

```
Generate a Markdown API documentation file for the TaskFlow API.
Inspect the endpoint files in the Endpoints/ folder and the DTOs/ folder.

Include:
- Overview of the API
- For each endpoint: HTTP method, route, request/response body examples, status codes
- A "Getting Started" section

Format it as a professional README suitable for a public repository.
```

**What to observe:**
- Copilot reads the workspace to gather context
- The quality improves when you point it at specific folders/files
- Try asking it to also generate a Postman collection or `.http` file

---

### Exercise 5 — MCP (Model Context Protocol) Integration

**Goal:** Experience how MCP extends Copilot with external tool access.

> **Note:** This exercise requires an MCP server to be configured. Ask your workshop facilitator for the MCP server URL, or use the built-in `fetch` MCP server if available.

**What MCP enables:**
- Copilot can call external APIs, databases, or custom tools during a chat session
- Think of it as giving Copilot "hands" to interact with the outside world

**Example scenario with a `fetch` MCP server:**

```
Use the fetch tool to get the JSON from https://jsonplaceholder.typicode.com/todos?_limit=5
and create a seed data method that imports those todos as TaskItems in our AppDbContext.
```

**Example scenario with a `GitHub` MCP server:**

```
Use the GitHub tool to list the open issues in this repository and
create a TaskItem for each one with appropriate priority and category.
```

**What to observe:**
- MCP tools appear as additional capabilities in Copilot Chat
- Copilot decides *when* to call a tool based on the conversation
- The results are fed back into the context for further reasoning

---

## Tips & Best Practices Cheat Sheet

| Principle | Example |
|-----------|---------|
| **Context first** | "I'm using .NET 9 Minimal APIs with EF Core…" |
| **Be specific** | "Create a `Tag` model with `Id` (int) and `Name` (string)" |
| **Use constraints** | "Do not use controllers. Use Minimal API route groups." |
| **Persona guidance** | "Act as a senior C# engineer focused on testability" |
| **Progressive refinement** | Ask → Review → Refine → Ask again |
| **Reference files** | "Follow the pattern in `TaskEndpoints.cs`" |
| **Show examples** | Include before/after snippets for refactoring requests |

---

## What's Next?

In **Session 2**, you'll take this project further by:
- Creating **chat instructions** (`.github/copilot-instructions.md`) to encode team standards
- Building **reusable prompt files** (`.github/prompts/`) for common patterns
- Designing **custom agents** (`.github/agents/`) for specialized workflows like security review and test generation
