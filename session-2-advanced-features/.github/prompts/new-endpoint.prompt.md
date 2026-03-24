---
description: "Generate a new minimal API endpoint group for a given entity"
agent: "agent"
---
Create a new static endpoint class following the existing pattern in this project.

## Pattern
- Create a static class named `{Entity}Endpoints`
- Add an extension method `Map{Entity}Endpoints(this IEndpointRouteBuilder routes)`
- Use `MapGroup("/api/{entity}")` with `.WithTags("{Entity}")`
- Include: GET all, GET by id, POST create, PUT update, DELETE
- Return appropriate status codes (200, 201, 204, 404)
- Accept and return DTOs — never expose EF entities directly

## Reference files
- [TaskEndpoints.cs](../../src/TaskFlow.Api/Endpoints/TaskEndpoints.cs)
- [TaskDtos.cs](../../src/TaskFlow.Api/DTOs/TaskDtos.cs)
