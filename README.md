# Pulse8 — Event Management API

REST backend for organizations that produce events. It centralizes planning,
people, schedules, suppliers, marketing, and financial results. The Next.js
frontend is maintained in a separate repository; see the
[integration guide](INTEGRATION_GUIDE.md).

## Scope

The API provides JWT login, password recovery, Google/Instagram OAuth,
organization and user management, events, guests and invitations, people,
suppliers, schedules, budgets, expenses, revenue, marketing, audit data, health
checks, structured logs, and OpenAPI/Swagger documentation.

## Stack

- .NET 8, C#, ASP.NET Core Web API
- Clean Architecture, CQRS, MediatR, FluentValidation, and AutoMapper
- Entity Framework Core 8, Npgsql, and PostgreSQL 15+
- JWT Bearer authentication, SendGrid or SMTP via MailKit, and Serilog
- Docker multi-stage builds, PostgreSQL 15 Alpine, and pgAdmin

## Architecture

```text
src/
├── Pulse8.API/             # ASP.NET Core host, controllers, Swagger, CORS
├── Pulse8.Application/     # CQRS use cases, DTOs, validators
├── Pulse8.Domain/          # entities, enums, domain rules
├── Pulse8.Infrastructure/  # EF Core, integrations, repositories
├── init-scripts/           # local PostgreSQL initialization
└── Scripts/                # operational SQL scripts
```

The API layer depends on Application and Infrastructure; Application and
Infrastructure keep business rules in Domain. HTTP/JSON and JWT connect the
external frontend to the API.

## Quick start

Requirements: .NET SDK 8, PostgreSQL 15+ or Docker/Compose, and a PostgreSQL
connection string.

```bash
# Optional local database
docker compose -f docker-compose-alternative.yml up -d

# Configure non-versioned development values
export ConnectionStrings__DefaultConnection='Host=localhost;Port=5432;Database=Pulse8Db;Username=postgres;Password=postgres'
export Jwt__Key='generate-a-random-key-with-at-least-32-characters'
export Jwt__Issuer='Pulse8'
export Jwt__Audience='Pulse8Users'
export ALLOWED_ORIGINS='http://localhost:3000'

dotnet restore Pulse8.sln
dotnet build Pulse8.sln
dotnet run --project src/Pulse8.API
```

Development endpoints:

| Resource | URL |
| --- | --- |
| Swagger UI | `https://localhost:5001/swagger` |
| OpenAPI JSON | `https://localhost:5001/swagger/v1/swagger.json` |
| Health check | `https://localhost:5001/health` |

`DATABASE_URL` is accepted when `ConnectionStrings__DefaultConnection` is not
set. Email configuration supports `Email__Provider` (`SMTP` or SendGrid) and
its associated credentials. Do not commit production secrets.

## API

All endpoints are under `/api`. Swagger is the source of truth for full request
and response contracts.

| Area | Prefix |
| --- | --- |
| Authentication | `/api/auth` |
| Events and invitations | `/api/events`, `/api/events/{eventId}/invites` |
| Finance and budgeting | `/api/finance`, `/api/budget` |
| Marketing | `/api/marketing` |
| Operations | `/api/people`, `/api/guests`, `/api/promoters`, `/api/schedule`, `/api/suppliers` |
| Administration | `/api/organizations`, `/api/users`, `/api/user-organizations` |

Protected endpoints require `Authorization: Bearer <token>`.

## Containers

`src/Pulse8.API/Dockerfile` builds a multi-stage image that exposes port 8080.
Use `docker-compose-alternative.yml` for PostgreSQL plus pgAdmin, or
`docker-compose-offline.yml` for PostgreSQL only. The root `docker-compose.yml`
is currently empty.

## Production readiness

This repository demonstrates backend design but is not production-ready without
further work: rotate any previously exposed credentials and clean Git history;
enforce authorization and organization isolation consistently; replace
`EnsureCreatedAsync()` with controlled migrations; add unit, integration, and
contract tests; implement CI, dependency/secret scanning, rate limiting, error
handling, metrics, tracing, and backup/restore procedures. The integration guide
mentions refresh tokens, but no corresponding endpoint is currently exposed.

## AI-assisted development

AI tools were used as productivity support for research, documentation drafts,
and code review. Architecture decisions, functional validation, security review,
and accountability remain human responsibilities.

## Additional documentation

- [Frontend ↔ API integration](INTEGRATION_GUIDE.md)
- [Docker setup](DOCKER_SETUP.md)
- [Docker troubleshooting](TROUBLESHOOTING_DOCKER.md)
- [Expense category scripts](src/Scripts/README_ExpenseCategories.md)

## License

No license file is currently included. Add an explicit license before
redistributing or reusing the code.
