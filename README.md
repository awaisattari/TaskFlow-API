# TaskFlow API

A production-grade task management REST API built with **.NET 9**, demonstrating Clean Architecture, CQRS, JWT authentication, EF Core, and modern ASP.NET Core practices. Built as a portfolio piece to showcase backend engineering competencies.

## Highlights

- **.NET 9** with C# 13 (primary constructors, file-scoped namespaces, required members, records)
- **Clean Architecture** — strict layer separation: Domain ⇐ Application ⇐ Infrastructure ⇐ API
- **CQRS** with **MediatR** — every use case is a `Command` or `Query` with its own handler
- **FluentValidation** wired into a MediatR pipeline behavior — validation runs before handlers execute
- **ASP.NET Core Identity** + **JWT Bearer** auth with hardened password policy
- **EF Core 9** with SQLite (zero-config), repository-free design via `IApplicationDbContext`
- **Minimal API endpoints** organized by feature with route groups
- **Global exception handler** mapping domain exceptions to RFC 7807 ProblemDetails
- **Serilog** structured logging with request logging
- **Swagger / OpenAPI** with Bearer auth wired in
- **xUnit + FluentAssertions** unit tests using EF Core InMemory provider
- **Docker** + **docker-compose** for one-command deployment

## Architecture

```
┌─────────────────────────────────────────────────────────────┐
│  TaskFlow.Api (Minimal API endpoints, middleware, DI host)  │
├─────────────────────────────────────────────────────────────┤
│  TaskFlow.Infrastructure (EF Core, Identity, JWT, SQLite)   │
├─────────────────────────────────────────────────────────────┤
│  TaskFlow.Application (CQRS handlers, validators, DTOs)     │
├─────────────────────────────────────────────────────────────┤
│  TaskFlow.Domain (entities, enums, domain exceptions)       │
└─────────────────────────────────────────────────────────────┘
```

The Domain layer has zero dependencies. The Application layer depends only on Domain and defines abstractions (`IApplicationDbContext`, `ICurrentUser`, `IIdentityService`) that Infrastructure implements — the dependency inversion principle in action.

## Features

| Resource | Endpoints |
| --- | --- |
| Auth | `POST /api/auth/register`, `POST /api/auth/login` |
| Tasks | `GET /api/tasks` (search, filter, sort, paginate), `GET /api/tasks/{id}`, `GET /api/tasks/stats`, `POST /api/tasks`, `PUT /api/tasks/{id}`, `DELETE /api/tasks/{id}` |
| Categories | `GET /api/categories`, `POST /api/categories`, `DELETE /api/categories/{id}` |
| Health | `GET /health` |

Tasks support: status workflow (Todo → InProgress → InReview → Done → Archived), priority (Low/Medium/High/Critical), due dates, category assignment, and full text search across title and description. Aggregate stats endpoint surfaces overdue and due-today counts for dashboard widgets.

Authorization is per-user — all queries filter by `OwnerId` from the JWT subject claim, so a user can never read or mutate another user's data.

## Quick start

### Prerequisites
- .NET 9 SDK

### Run locally

```bash
dotnet restore
dotnet run --project src/TaskFlow.Api
```

The API starts on `http://localhost:5217`. Swagger UI is at the root: `http://localhost:5217/`.

The SQLite database (`taskflow.db`) is created automatically on first run.

### Run with Docker

```bash
docker compose up --build
```

API at `http://localhost:8080`.

### Run tests

```bash
dotnet test
```

## Sample request flow

```bash
# 1. Register
curl -X POST http://localhost:5217/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{"email":"demo@taskflow.dev","password":"Demo123!Pass","displayName":"Demo"}'

# 2. Use the returned token
TOKEN="eyJhbGciOi..."

# 3. Create a task
curl -X POST http://localhost:5217/api/tasks \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" \
  -d '{"title":"Ship portfolio","priority":2,"dueDate":"2026-05-15T17:00:00Z"}'

# 4. List tasks
curl "http://localhost:5217/api/tasks?status=0&sortBy=priority&sortDescending=true" \
  -H "Authorization: Bearer $TOKEN"
```

A full set of sample requests lives in [`src/TaskFlow.Api/TaskFlow.Api.http`](src/TaskFlow.Api/TaskFlow.Api.http) — open it in VS, VS Code (REST Client), or Rider to fire requests interactively.

## Configuration

`appsettings.json` (override via environment variables in production):

| Key | Description |
| --- | --- |
| `ConnectionStrings:Default` | SQLite connection string |
| `Jwt:Issuer` / `Jwt:Audience` | JWT validation parameters |
| `Jwt:Secret` | **Replace with a 32+ char random secret in production** |
| `Jwt:ExpiryMinutes` | Token lifetime |

In Docker the secret is supplied via the `Jwt__Secret` environment variable in `docker-compose.yml`.

## Project layout

```
src/
├── TaskFlow.Domain/          # Entities, enums, domain exceptions
├── TaskFlow.Application/     # CQRS, validators, DTOs, abstractions
│   ├── Common/               #   Behaviors, interfaces, models
│   └── Features/             #   Vertical slices: Auth, Tasks, Categories
├── TaskFlow.Infrastructure/  # EF Core, Identity, JWT
│   ├── Identity/
│   └── Persistence/
└── TaskFlow.Api/             # Minimal API endpoints, middleware, DI

tests/
└── TaskFlow.Application.Tests/
```

## What this project demonstrates

- Designing for testability — the Application layer is pure, has no I/O, and is fully unit-testable against EF Core InMemory
- Separating use cases (CQRS commands/queries) instead of bloating service classes
- Pipeline behaviors for cross-cutting concerns (validation, logging, transactions)
- Mapping domain exceptions to standard HTTP problem details
- Hardened JWT/Identity setup with strong password policy
- Per-user authorization enforced at the query level (no `[Authorize(Roles=...)]` hand-waving)
- Indexed queries on `(OwnerId, Status)` and `DueDate` for realistic performance

## License

MIT
