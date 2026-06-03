# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Commands

```bash
# Build
dotnet build

# Run (HTTP on port 5046, Swagger UI at http://localhost:5046/swagger)
dotnet run --project TaskManager.API

# Publish
dotnet publish -c Release
```

There is no test project yet. The `.http` files in `TaskManager.API/` can be used for manual endpoint testing via VS Code REST Client or Visual Studio HTTP client.

## Architecture

Two-project solution:

**TaskManager.API** — ASP.NET Core Web API (port 5046 HTTP / 7226 HTTPS)
- `Controllers/` — HTTP layer; `TaskController` handles `POST/GET/PUT /api/task`
- `Managers/TaskService.cs` — business logic; currently holds state in a static `List<TaskResponse>`

**TaskManager.Communication** — shared DTO library (no external dependencies)
- `Requests/` — inbound payloads (`TaskRequest`)
- `Responses/` — outbound payloads (`TaskResponse`, `TasksResponseList`)
- `Enums/` — `PriorityType` (High/Medium/Low), `TaskStatuses` (Pending/InProgress/Completed)

Data flow: `Request → Controller → TaskService → Response`

## Key constraints

- **In-memory storage only** — `TaskService` holds a static list; data is lost on restart. Any persistence work requires adding a database and replacing this.
- **No DI in controllers** — `TaskController` instantiates `TaskService` directly. Switching to constructor injection requires registering `TaskService` in `Program.cs`.
- **No auth implemented** — authorization middleware is wired (`app.UseAuthorization()`) but no scheme is configured.
- Routes are forced lowercase (`options.LowercaseUrls = true` in `Program.cs`).
