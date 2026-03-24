---
description: "Generate API documentation in Markdown for the TaskFlow API endpoints"
agent: "agent"
---
Produce a Markdown documentation file for the TaskFlow REST API.

## Include
- Title and overview paragraph
- Base URL assumption (`http://localhost:{port}/api`)
- For each endpoint group (Tasks, Categories, Tags):
  - HTTP method + route
  - Request body (if any) with JSON example
  - Response body with JSON example
  - Status codes and their meaning
- A "Getting Started" section with `dotnet run` instructions
