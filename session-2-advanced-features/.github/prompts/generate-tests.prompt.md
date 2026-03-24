---
description: "Generate unit tests for a given service class using xUnit and EF Core InMemory"
agent: "agent"
---
Generate comprehensive unit tests for the provided service class.

## Requirements
- Use **xUnit** with `[Fact]` and `[Theory]` attributes
- Create an **EF Core InMemory** database for each test (use `Guid.NewGuid()` as DB name)
- Inject `TimeProvider` via a mock or `TimeProvider.System`
- Follow the **Arrange / Act / Assert** pattern
- Include tests for:
  - Happy path
  - Not-found scenarios (return null / false)
  - Edge cases (empty strings, boundary values)
  - Validation errors (expect exceptions)
- Use descriptive test method names: `MethodName_Scenario_ExpectedResult`
