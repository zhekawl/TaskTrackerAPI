# Task Tracker API

A task management microservice built with ASP.NET Core (.NET 10).

## Stack

- ASP.NET Core Web API
- C# 12 (records, init-only properties, primary constructors)
- In-memory storage
- Docker + docker-compose

## Project Structure

```
TaskTrackerAPI/
├── Controllers/TasksController.cs
├── Models/
│   ├── BaseTask.cs
│   ├── BugReportTask.cs
│   └── FeatureRequestTask.cs
├── Services/
│   ├── ITaskRepository.cs
│   ├── InMemoryTaskRepository.cs
│   └── TaskFilterService.cs
├── Program.cs
├── Dockerfile
└── Notes.txt
docker-compose.yml
```

## Run locally

```bash
cd TaskTrackerAPI
dotnet run
```

API will be available at `http://localhost:5000`

## Run with Docker

```bash
docker-compose up --build
```

## Endpoints

| Method | URL | Description |
|--------|-----|-------------|
| GET | `/api/tasks` | Get all tasks |
| POST | `/api/tasks/bug` | Create a bug report |
| POST | `/api/tasks/feature` | Create a feature request |
| PUT | `/api/tasks/{id}/complete` | Complete a task |

## Examples

**Create a bug:**
```bash
curl -X POST http://localhost:5000/api/tasks/bug \
  -H "Content-Type: application/json" \
  -d '{"title": "Login crash", "severityLevel": 2}'
```

SeverityLevel: `0=Low, 1=Medium, 2=High, 3=Critical`

**Create a feature:**
```bash
curl -X POST http://localhost:5000/api/tasks/feature \
  -H "Content-Type: application/json" \
  -d '{"title": "Dark mode", "estimatedHours": 8}'
```

**Complete a task:**
```bash
curl -X PUT http://localhost:5000/api/tasks/{id}/complete
```
