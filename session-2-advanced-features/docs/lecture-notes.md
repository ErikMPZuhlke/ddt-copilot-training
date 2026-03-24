# Session 2 — Copilot Internals & Advanced Features

## Theme: How Copilot works under the hood + advanced capabilities developers often miss

**Duration:** 1–1.5 hours

---

## Agenda

| # | Topic | Duration |
|---|-------|----------|
| 2.1 | How GitHub Copilot Actually Works | 15 min |
| 2.2 | Deep Dive Into Chat Instructions | 15 min |
| 2.3 | Prompt Files (`.prompt.md`) | 20 min |
| 2.4 | Custom Agents / Custom Copilot Extensions | 15–20 min |
| 2.5 | Hands-On Exercise *(optional)* | 15–20 min |

---

<!-- ============================================================ -->
<!-- SECTION 2.1 — HOW GITHUB COPILOT ACTUALLY WORKS (15 min)     -->
<!-- ============================================================ -->

# 2.1 — How GitHub Copilot Actually Works

*15 minutes*

---

## Model Architecture (High-Level)

- GitHub Copilot is powered by **Large Language Models (LLMs)** hosted by GitHub
- You can choose from multiple models (GPT-4o, Claude Sonnet, Gemini, etc.) through the **model picker** in VS Code
- Models are **nondeterministic** — the same prompt can produce different results each time
- Models don't execute code or access files directly; they generate text that VS Code interprets as actions

> *"A language model processes text input (a 'prompt') and generates text output."*
> — [VS Code Docs: Language Models](https://code.visualstudio.com/docs/copilot/concepts/language-models)

---

## Context Window — What the Model Can See

The **context window** is the total amount of information a model can process in a single request.

![Context assembly diagram](https://code.visualstudio.com/assets/docs/copilot/concepts/context-assembly.png)

It includes **everything** sent in one request:

| Layer | Description |
|-------|-------------|
| **System instructions** | Built-in guidelines that define the agent's behavior |
| **Customizations** | Custom agents, skills, and custom instructions you've configured |
| **User message** | The current message you're sending |
| **Conversation history** | Messages exchanged so far in the current session |
| **Implicit context** | Active file, current selection, visible errors, git state |
| **Explicit references** | Files, symbols, web content referenced with `#`-mentions |
| **Tool outputs** | Results from file reads, terminal commands, codebase search |

---

## Context Window — Key Takeaways

- Different models have **different context window sizes**
- When the window fills up, VS Code **automatically summarizes** older conversation parts
- Use `/compact` in chat to manually trigger compaction
- **Important:** The model has *no memory* of previous sessions and *no access* to files it hasn't been given

> Everything the model knows about your task comes from the context assembled for the current request.

---

## Tokenization & Why Prompt Clarity Matters

### What is Tokenization?

- LLMs don't read characters — they process **tokens** (roughly ~4 characters or ¾ of a word)
- Every piece of context consumes tokens from your context window budget
- Vague prompts waste tokens on irrelevant context; clear prompts maximize signal

### Why Prompt Clarity Matters

| Vague Prompt ❌ | Clear Prompt ✅ |
|-----------------|-----------------|
| `How does authentication work?` | `How does authentication work for this project? #file:auth.ts` |
| Generic answer about auth patterns | Reads your actual auth files and explains your implementation |

> **Rule of thumb:** Be specific, reference files, and provide focused context.

---

## IDE Completions vs. Chat — Two Different Systems

| Feature | Inline Suggestions (Completions) | Chat / Agent |
|---------|----------------------------------|--------------|
| **Trigger** | Typing in the editor | Opening chat panel or inline chat |
| **Output** | Ghost text / Next Edit Suggestions (NES) | Full conversations, code edits, terminal commands |
| **Context** | Current file + open tabs (lightweight) | Full context window (files, tools, instructions, history) |
| **Interaction** | Accept with `Tab`, partial accept with `Ctrl+→` | Multi-turn conversations with follow-ups |
| **Tools** | None — text generation only | Can read files, run commands, search codebase, call APIs |
| **Custom instructions** | ❌ Not used for inline suggestions | ✅ Custom instructions are applied to every request |
| **Use case** | Line-by-line code completion | Complex tasks, refactoring, debugging, multi-file edits |

![Inline ghost text suggestion](https://code.visualstudio.com/assets/docs/copilot/inline-suggestions/js-suggest.png)

---

## The Agent Loop — How Chat Actually Works

When you give an agent a task, it follows an **agentic loop**:

![Agent loop diagram](https://code.visualstudio.com/assets/docs/copilot/concepts/agent-loop.png)

### Three stages:

1. **Understand** — Reads files, searches codebase, looks up documentation
2. **Act** — Modifies code, runs terminal commands, installs dependencies, calls external services via tools
3. **Validate** — Runs tests, checks for compiler errors, reviews its own changes; if something is wrong, it iterates

> The agent chains actions together until the task is complete. You stay in control — send a new message to redirect, add context, or suggest a different approach.

---

<!-- ============================================================ -->
<!-- SECTION 2.2 — DEEP DIVE INTO CHAT INSTRUCTIONS (15 min)      -->
<!-- ============================================================ -->

# 2.2 — Deep Dive Into Chat Instructions

*15 minutes*

---

## What Are Custom Instructions?

Custom instructions are **Markdown files** that define coding standards and project context.

- The AI includes them **automatically** in chat requests
- You don't need to repeat rules in every prompt
- Think of it as onboarding a skilled new team member who doesn't know your conventions

> *"AI models have broad general knowledge but don't know your codebase or team practices."*
> — [VS Code Docs: Customization](https://code.visualstudio.com/docs/copilot/concepts/customization)

---

## Two Types of Instructions

### 1. Always-On Instructions (project-wide)

| File | Scope | Description |
|------|-------|-------------|
| `.github/copilot-instructions.md` | All chat requests | Project-wide coding standards |
| `AGENTS.md` | All chat requests | Multi-agent compatible instructions |
| Organization-level instructions | All repos in org | Shared across GitHub organization |
| `CLAUDE.md` | All chat requests | Compatibility with Claude Code |

### 2. File-Based Instructions (conditional)

| File | Scope | Description |
|------|-------|-------------|
| `*.instructions.md` | Matching files only | Applied when files match `applyTo` glob pattern |

**Location:** `.github/instructions/` folder (searched recursively)

---

## File-Based Instructions — Format

Instructions files use **YAML frontmatter** + Markdown body:

```markdown
---
name: 'C# API Standards'
description: 'Coding conventions for C# API files'
applyTo: '**/*.cs'
---
# C# API coding standards

- Use async/await for all I/O operations.
- Return IActionResult from all controller methods.
- Use PascalCase for public members.
- Include XML documentation on public APIs.
- Use dependency injection; never instantiate services directly.
```

### Key `applyTo` examples:

| Pattern | Matches |
|---------|---------|
| `**/*.cs` | All C# files |
| `src/frontend/**/*.tsx` | React components |
| `tests/**` | All test files |
| `**` | All files (always-on) |

---

## Organizing Instructions by Team/Domain

```
.github/instructions/
  frontend/
    react.instructions.md
    accessibility.instructions.md
  backend/
    api-design.instructions.md
    csharp-conventions.instructions.md
  testing/
    unit-tests.instructions.md
```

Each file can have different `applyTo` patterns, so the right rules activate automatically.

---

## Team-Level vs. Individual Instructions

| Scope | Where | Shared? |
|-------|-------|---------|
| **Organization** | GitHub organization settings | ✅ All repos in org |
| **Workspace** | `.github/copilot-instructions.md` or `.github/instructions/` | ✅ Committed to repo |
| **User** | `~/.copilot/instructions/` or VS Code profile | ❌ Personal only |

### Priority order (highest → lowest):

1. **Personal instructions** (user-level) — highest priority
2. **Repository instructions** (`.github/copilot-instructions.md` or `AGENTS.md`)
3. **Organization instructions** — lowest priority

> **Tip:** Store project-specific instructions in your workspace and commit them for team sharing.

---

## Example: Team-Wide Architecture Style Guide

**File:** `.github/copilot-instructions.md`

```markdown
# Architecture Guidelines — TaskFlow API

## General Principles
- Follow Clean Architecture: Controllers → Services → Repositories
- Use Minimal APIs with endpoint classes (not controllers)
- All business logic belongs in the Services layer
- Use Entity Framework Core with the Repository pattern

## Naming Conventions
- Use PascalCase for public members, camelCase for private
- Suffix interfaces with nothing (e.g., ITaskService), implementations match (TaskService)
- DTOs end with Request/Response (e.g., CreateTaskRequest)

## Error Handling
- Use Result<T> pattern instead of throwing exceptions for business logic
- Return ProblemDetails for API errors (RFC 9457)
- Log all unhandled exceptions with structured logging (Serilog)

## Testing
- Write unit tests with xUnit and NSubstitute
- Follow Arrange-Act-Assert pattern
- Name tests: MethodName_Scenario_ExpectedResult
```

---

## Tips for Writing Effective Instructions

- ✅ Keep instructions **short and self-contained**
- ✅ Include the **reasoning** behind rules (helps AI make better edge-case decisions)
- ✅ Show **code examples** of preferred and avoided patterns
- ✅ Focus on **non-obvious rules** (skip what linters already enforce)
- ✅ Use `/init` in chat to auto-generate instructions from your project
- ❌ Don't add everything — only conventions the team follows

---

<!-- ============================================================ -->
<!-- SECTION 2.3 — PROMPT FILES (20 min)                          -->
<!-- ============================================================ -->

# 2.3 — Prompt Files (`.prompt.md`)

*20 minutes*

---

## What Are Prompt Files?

Prompt files are **reusable Markdown files** that encode a specific task and appear as **slash commands** in chat.

| Instructions | Prompt Files |
|-------------|-------------|
| Applied **automatically** | Invoked **manually** with `/command` |
| Define *how* the AI should behave | Define *what* task to perform |
| Always-on or pattern-matched | On-demand |

> *"When you find yourself typing the same kind of prompt repeatedly, a prompt file turns it into a one-step command."*

![Prompt file recommendation](https://code.visualstudio.com/assets/docs/copilot/customization/prompt-file-recommendations.png)

---

## Prompt File Format

**Extension:** `.prompt.md`  
**Location:** `.github/prompts/` folder

```markdown
---
description: 'Scaffold a new API endpoint with service layer'
agent: agent
tools:
  - codebase
  - file
  - terminal
---
# Create a New API Endpoint

Create a new Minimal API endpoint for the entity described below.

## Requirements
- Create a new endpoint class in `src/TaskFlow.Api/Endpoints/`
- Create corresponding DTOs in `src/TaskFlow.Api/DTOs/`
- Add service interface method to the appropriate `IService`
- Add implementation in the corresponding `Service` class
- Register the endpoint in `Program.cs`
- Follow existing patterns in the codebase

## Entity
${input:entityName:Enter the entity name (e.g., Category)}
```

---

## YAML Frontmatter Options

| Field | Required | Description |
|-------|----------|-------------|
| `description` | No | Short description of the prompt |
| `name` | No | Name shown after `/` in chat (defaults to filename) |
| `agent` | No | Which agent to use: `ask`, `agent`, `plan`, or a custom agent |
| `model` | No | Language model to use (defaults to current selection) |
| `tools` | No | List of available tools for this prompt |
| `argument-hint` | No | Hint text shown in chat input |

### Referencing tools in the body:

Use `#tool:<tool-name>` syntax, e.g.:
- `#tool:web/fetch` — fetch a URL
- `#tool:codebase` — search the codebase
- `#tool:terminal` — run terminal commands

---

## Standard Patterns for Prompt Files

### 1. Test Strategy

```markdown
---
description: 'Generate unit tests for a service class'
agent: agent
tools: ['codebase', 'file', 'terminal']
---
# Generate Unit Tests

Analyze the service class and generate comprehensive unit tests:

1. Use #tool:codebase to find the service class and its interface
2. Read the existing test patterns in `tests/`
3. Generate tests using xUnit + NSubstitute
4. Follow Arrange-Act-Assert pattern
5. Name tests: MethodName_Scenario_ExpectedResult
6. Run tests with `dotnet test` to verify they compile

Target: ${input:serviceClass:Enter the service class name}
```

---

### 2. Commit Message Rules

```markdown
---
description: 'Generate a conventional commit message for staged changes'
agent: ask
tools: ['changes']
---
# Generate Commit Message

Review the current staged changes and generate a commit message following
Conventional Commits format:

- type(scope): description
- Types: feat, fix, docs, style, refactor, test, chore
- Scope: the module or area affected
- Description: imperative mood, lowercase, no period
- Add body if the change needs explanation
- Add BREAKING CHANGE footer if applicable
```

---

### 3. API Pattern Generator

```markdown
---
description: 'Create a CRUD API following project patterns'
agent: agent
tools: ['codebase', 'file', 'terminal']
---
# Create CRUD API

Generate a complete CRUD API for the specified entity, matching
the existing project patterns.

## Steps
1. Analyze existing endpoints in `src/TaskFlow.Api/Endpoints/`
2. Create Model in `Models/`
3. Create DTOs in `DTOs/` (CreateRequest, UpdateRequest, Response)
4. Add DbSet to `AppDbContext`
5. Create service interface and implementation
6. Create endpoint class with GET (list), GET (by id), POST, PUT, DELETE
7. Register endpoint in `Program.cs`
8. Generate EF migration

Entity name: ${input:entity:Entity name (e.g., Project)}
```

---

## Prompt Files as "Living Documentation"

| Benefit | Description |
|---------|-------------|
| **Version-controlled** | Stored in `.github/prompts/`, committed alongside code |
| **Self-documenting** | Each prompt describes the standard workflow |
| **Executable** | Not just docs — they actually perform the task |
| **Evolving** | Update the prompt when patterns change |
| **Shareable** | Team members get the same `/commands` |

```
.github/prompts/
  create-endpoint.prompt.md      # Scaffold new API endpoints
  generate-tests.prompt.md       # Generate unit tests
  create-migration.prompt.md     # EF Core migrations
  review-security.prompt.md      # Security review checklist
  commit-message.prompt.md       # Conventional commit messages
```

> **Key insight:** Prompt files bridge the gap between documentation and automation. They encode *how your team does things* in a way the AI can actually execute.

---

## How to Use Prompt Files in Chat

Three ways to invoke:

1. **Slash command:** Type `/` followed by the prompt name in chat
   - e.g., `/create-endpoint formName=Category`
2. **Command Palette:** Run `Chat: Run Prompt` → select from list
3. **Editor play button:** Open the `.prompt.md` file → press ▶ in the title bar

### Generate with AI:

- Type `/create-prompt` and describe the task
- Or after a multi-turn chat: *"turn this into a reusable prompt"*

---

## Demo: Create a Prompt File for a Code Generator

### Live walkthrough:

1. Create `.github/prompts/create-service.prompt.md`
2. Define frontmatter with `agent: agent` and relevant tools
3. Write instructions referencing project patterns
4. Use `${input:serviceName}` for dynamic input
5. Test it in chat with `/create-service`
6. Iterate on the prompt based on results

---

<!-- ============================================================ -->
<!-- SECTION 2.4 — CUSTOM AGENTS (15–20 min)                      -->
<!-- ============================================================ -->

# 2.4 — Custom Agents / Custom Copilot Extensions

*15–20 minutes*

---

## What Are Custom Agents?

Custom agents give the AI a **specific persona** and **constrained set of tools** for a particular role.

VS Code provides three **built-in agents**:

| Agent | Purpose |
|-------|---------|
| **Agent** | Autonomously plans and implements changes, runs commands, invokes tools |
| **Plan** | Creates structured implementation plans before writing code |
| **Ask** | Answers questions without making file changes |

**Custom agents** let you create your own specialized roles on top of these.

![Agent types diagram](https://code.visualstudio.com/assets/docs/copilot/agents-overview/agent-types-diagram-v3.png)

---

## Why Use Custom Agents?

> *"Different tasks require different capabilities."*

| Scenario | Problem without agents | Solution with agents |
|----------|----------------------|---------------------|
| Security review | Agent has full edit access, might change code | Create read-only security reviewer agent |
| DB migrations | Agent doesn't know your schema conventions | DB admin agent with MCP database connection |
| Planning | Agent jumps to implementation too quickly | Planning agent with read-only tools |
| Code review | No consistent review criteria | Review agent with team guidelines |

---

## Custom Agent File Structure

**Extension:** `.agent.md`  
**Location:** `.github/agents/` folder

```markdown
---
description: 'Security reviewer — analyzes code for vulnerabilities'
tools:
  - codebase
  - file
  - web/fetch
agents:
  - []
---
# Security Reviewer Agent

You are a security-focused code reviewer. Your job is to analyze code
for potential security vulnerabilities.

## Rules
- NEVER modify any files — you are read-only
- Check for OWASP Top 10 vulnerabilities
- Review dependency manifests (*.csproj) for known vulnerable packages
- Check for SQL injection, XSS, CSRF, insecure deserialization
- Flag hardcoded secrets, API keys, or connection strings
- Verify authentication and authorization patterns
- Report findings as a prioritized list (Critical / High / Medium / Low)

## Output Format
For each finding:
1. **Severity**: Critical / High / Medium / Low
2. **Location**: File and line number
3. **Issue**: What the vulnerability is
4. **Recommendation**: How to fix it
```

---

## YAML Frontmatter Options for Agents

| Field | Description |
|-------|-------------|
| `description` | Brief description, shown as placeholder text in chat |
| `name` | Display name (defaults to filename) |
| `tools` | List of available tools (restrict to minimum needed) |
| `agents` | Which subagents can be delegated to (`*` = all, `[]` = none) |
| `model` | AI model to use (single string or prioritized array) |
| `handoffs` | Suggested transitions to other agents |
| `user-invocable` | Whether it appears in the agents dropdown (default: `true`) |
| `disable-model-invocation` | Prevent other agents from calling this as a subagent |

---

## Types of Custom Agents

### 🔍 1. Security Agent — Reading Dependency Manifests

```markdown
---
description: 'Audit dependencies for known vulnerabilities'
tools: ['codebase', 'file', 'web/fetch']
---
# Dependency Security Auditor

Scan all dependency manifests in this project:
- *.csproj files for NuGet packages
- package.json for npm packages
- requirements.txt / pyproject.toml for Python

For each dependency:
1. Check the version against known CVEs using #tool:web/fetch
2. Flag outdated packages (> 2 major versions behind)
3. Identify packages with no recent maintenance (> 1 year)
4. Produce a risk report sorted by severity
```

---

### 🧪 2. Test Agent — Generating Test Suites

```markdown
---
description: 'Generate comprehensive test suites for services'
tools: ['codebase', 'file', 'terminal']
---
# Test Suite Generator

You generate comprehensive unit test suites. For each service:

1. Read the service interface and implementation
2. Identify all public methods and their edge cases
3. Generate tests using xUnit + NSubstitute
4. Follow the Arrange-Act-Assert pattern
5. Include: happy path, error cases, boundary conditions, null checks
6. Run `dotnet test` to verify tests compile and pass
7. Aim for > 80% code coverage of the target service

Test naming: MethodName_Scenario_ExpectedResult
```

---

### 📝 3. Documentation Agent — Release Notes

```markdown
---
description: 'Generate release notes from recent commits'
tools: ['terminal', 'web/fetch']
agents: []
---
# Release Notes Generator

Generate release notes by analyzing recent git history:

1. Run `git log --oneline` for the recent commits
2. Group changes by type (Features, Bug Fixes, Improvements, Breaking Changes)
3. Write user-facing descriptions (not developer jargon)
4. Include PR/issue references where available
5. Format as Markdown with proper headings

## Output Format
# Release Notes — v${input:version:Version number (e.g., 1.2.0)}

## ✨ New Features
## 🐛 Bug Fixes
## 🔧 Improvements
## ⚠️ Breaking Changes
```

---

## Handoffs — Chaining Agents Together

Handoffs create **guided sequential workflows** between agents:

```markdown
---
description: 'Generate an implementation plan'
tools: ['codebase', 'file']
handoffs:
  - label: Start Implementation
    agent: implementation
    prompt: Now implement the plan outlined above.
    send: false
---
# Planning Agent

Research the task and create a detailed implementation plan...
```

### Example workflow:

```
Planning Agent  →  Implementation Agent  →  Review Agent
     ↓                    ↓                      ↓
  Research &         Write code &          Check quality &
  create plan        run tests             security review
```

> Each handoff button appears after the agent completes its response.

---

## Agent File Locations

| Scope | Location |
|-------|----------|
| **Workspace** | `.github/agents/` folder |
| **User profile** | `~/.copilot/agents/` |
| **Claude format** | `.claude/agents/` folder |
| **Organization** | GitHub organization settings |

### Quick commands:

- Type `/agents` in chat to open the Configure Custom Agents menu
- Type `/create-agent` and describe the role to auto-generate one
- Use `Chat: New Custom Agent` from the Command Palette

---

## Demo: Creating a Basic Custom Agent

### Live walkthrough:

1. Create `.github/agents/code-reviewer.agent.md`
2. Set `tools` to read-only: `[codebase, file]`
3. Provide review guidelines in the body
4. Select the agent from the agents dropdown in Chat
5. Ask it to review a file
6. Show how it follows the constrained tools and instructions

---

## The Complete Customization Landscape

| Customization | When to Use | File |
|---------------|-------------|------|
| **Custom Instructions** | Coding standards that apply everywhere | `.github/copilot-instructions.md` |
| **File-Based Instructions** | Rules for specific file types | `.github/instructions/*.instructions.md` |
| **Prompt Files** | Repeatable tasks as slash commands | `.github/prompts/*.prompt.md` |
| **Custom Agents** | Specialized personas with tool restrictions | `.github/agents/*.agent.md` |
| **Agent Skills** | Multi-step capabilities with scripts | Skill folders with instructions + resources |
| **MCP Servers** | Connect to external APIs / databases | `settings.json` or `.vscode/mcp.json` |
| **Hooks** | Run commands at agent lifecycle points | Hook configuration files |

---

<!-- ============================================================ -->
<!-- SECTION 2.5 — HANDS-ON EXERCISE (15–20 min)                  -->
<!-- ============================================================ -->

# 2.5 — Hands-On Exercise *(optional)*

*15–20 minutes*

---

## Exercise Overview

Complete one or more of these tasks using the TaskFlow API project:

| # | Task | Difficulty |
|---|------|-----------|
| A | Create or modify a chat instruction | ⭐ Beginner |
| B | Add a prompt file to the repo | ⭐⭐ Intermediate |
| C | Build a simple custom agent | ⭐⭐⭐ Advanced |

---

## Exercise A — Create a Chat Instruction

**Goal:** Add project-wide coding standards for the TaskFlow API.

### Steps:

1. Create the file `.github/copilot-instructions.md`
2. Add guidelines covering:
   - Use Minimal APIs (not controllers)
   - Follow the existing service pattern (`ITaskService` → `TaskService`)
   - Use DTOs for all request/response objects
   - Entity Framework Core with SQLite
   - xUnit for testing
3. Test it: Open chat and ask *"Add a new Priority field to TaskItem"*
4. Verify: The AI follows your guidelines

**Bonus:** Create a file-based instruction for test files:
```
.github/instructions/testing.instructions.md
---
applyTo: '**/*Tests*.cs'
---
# Testing conventions
- Use xUnit with NSubstitute
- Follow Arrange-Act-Assert
- Name: MethodName_Scenario_ExpectedResult
```

---

## Exercise B — Add a Prompt File

**Goal:** Create a reusable prompt for generating CRUD endpoints.

### Steps:

1. Create `.github/prompts/create-crud.prompt.md`
2. Include YAML frontmatter:
   ```yaml
   ---
   description: 'Generate CRUD endpoints following TaskFlow patterns'
   agent: agent
   tools: ['codebase', 'file', 'terminal']
   ---
   ```
3. Write instructions that reference existing code patterns
4. Use `${input:entityName}` for the entity name
5. Test: Type `/create-crud` in chat and enter `Project` as the entity

**Bonus:** Create a `/generate-tests` prompt that generates unit tests for a given service.

---

## Exercise C — Build a Custom Agent

**Goal:** Create a code review agent with read-only access.

### Steps:

1. Create `.github/agents/reviewer.agent.md`
2. Set YAML frontmatter:
   ```yaml
   ---
   description: 'Reviews code for quality, patterns, and potential issues'
   tools:
     - codebase
     - file
   ---
   ```
3. Add review criteria in the body:
   - Check for consistent patterns with existing code
   - Verify error handling
   - Flag potential performance issues
   - Ensure DTOs are used (no direct entity exposure)
4. Select "reviewer" from the agents dropdown
5. Ask: *"Review the TaskEndpoints.cs file"*

**Bonus:** Add a handoff to an "implementation" agent that fixes the issues found.

---

## Quick Reference — File Locations

```
your-project/
├── .github/
│   ├── copilot-instructions.md          # Always-on instructions
│   ├── instructions/
│   │   ├── csharp.instructions.md       # C#-specific rules
│   │   └── testing.instructions.md      # Test conventions
│   ├── prompts/
│   │   ├── create-crud.prompt.md        # CRUD generator
│   │   └── generate-tests.prompt.md     # Test generator
│   └── agents/
│       ├── reviewer.agent.md            # Code review agent
│       └── security.agent.md            # Security audit agent
```

---

## Key Takeaways

1. **Context is everything** — Copilot only knows what you give it. Be specific with references and let the context window work for you.

2. **Instructions = onboarding your AI** — Use `.github/copilot-instructions.md` for team standards; use `.instructions.md` files for file-specific rules.

3. **Prompt files = executable documentation** — Encode repeatable tasks as `/commands` that your whole team can use.

4. **Custom agents = specialized roles** — Restrict tools and provide focused instructions for security review, planning, testing, or any domain.

5. **Everything is version-controlled** — Instructions, prompts, and agents live in your repo. They evolve with your code.

---

## Resources

| Resource | URL |
|----------|-----|
| Context Concepts | https://code.visualstudio.com/docs/copilot/concepts/context |
| Language Models | https://code.visualstudio.com/docs/copilot/concepts/language-models |
| Customization Overview | https://code.visualstudio.com/docs/copilot/concepts/customization |
| Custom Instructions | https://code.visualstudio.com/docs/copilot/customization/custom-instructions |
| Prompt Files | https://code.visualstudio.com/docs/copilot/customization/prompt-files |
| Custom Agents | https://code.visualstudio.com/docs/copilot/customization/custom-agents |
| Tools & MCP | https://code.visualstudio.com/docs/copilot/concepts/tools |
| Agents Concepts | https://code.visualstudio.com/docs/copilot/concepts/agents |
| Chat Overview | https://code.visualstudio.com/docs/copilot/chat/copilot-chat |
| Model Context Protocol | https://www.anthropic.com/news/model-context-protocol |
| Community Examples | https://github.com/github/awesome-copilot |
