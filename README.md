# TaskManager API

A simple RESTful API for managing tasks, built with ASP.NET Core 8.

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

## Running the project

```bash
# Clone the repository
git clone https://github.com/alexandreyamassaki/TaskManager.git
cd TaskManager

# Restore dependencies and run
dotnet run --project TaskManager.API
```

The API will be available at:
- HTTP: `http://localhost:5046`
- HTTPS: `https://localhost:7226`

## Viewing the API (Swagger UI)

Open your browser and go to:

```
http://localhost:5046/swagger
```

You will see the interactive Swagger UI where you can explore and test all endpoints.

## Endpoints

| Method | Route | Description |
|--------|-------|-------------|
| `POST` | `/api/task` | Create a new task |
| `GET` | `/api/task` | List all tasks |
| `GET` | `/api/task/{id}` | Get a task by ID |
| `PUT` | `/api/task/{id}` | Update a task |
| `DELETE` | `/api/task/{id}` | Delete a task |

## Example request

```json
POST /api/task
{
  "name": "My first task",
  "priority": 0,
  "status": 0
}
```

**Priority values:** `0` = High, `1` = Medium, `2` = Low

**Status values:** `0` = Pending, `1` = InProgress, `2` = Completed

## Architecture

```
TaskManager.API         — ASP.NET Core Web API
  Controllers/          — HTTP layer (TaskController)
  Managers/             — Business logic (TaskService)
  ExceptionHandlers/    — Global error handling

TaskManager.Communication — Shared DTO library
  Requests/             — Inbound payloads
  Responses/            — Outbound payloads
  Enums/                — PriorityType, TaskStatuses
```

> **Note:** Data is stored in memory. All tasks are lost when the application restarts.

## Building for production

```bash
dotnet publish -c Release
```
