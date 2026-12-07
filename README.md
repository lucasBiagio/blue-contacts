# Blue Contacts

Technical challenge implementation for a contacts application. The API provides Identity-backed registration, JWT authentication, and owner-isolated contact management; frontend functionality remains unchanged.

## Stack

- .NET 10 / ASP.NET Core Web API
- EF Core with Npgsql/PostgreSQL
- Serilog, Swagger/OpenAPI, FluentValidation
- Vue 3, TypeScript, Vite, Vue Router, Pinia, PrimeVue and PrimeIcons
- PostgreSQL 17.6 Alpine via Docker Compose
- xUnit, Vitest, ESLint and Prettier

## Prerequisites

- .NET SDK 10.0.401 (pinned by `backend/global.json`)
- Node.js and npm
- Docker Engine with Docker Compose

## Local environment

Create the local Compose environment file from the tracked template:

```bash
cp .env.example .env
# Set POSTGRES_PASSWORD in the ignored .env file before starting Compose.
```

`.env` is ignored by Git. Use development-only database credentials and keep the Compose variables aligned with the API connection string.

Start and inspect PostgreSQL:

```bash
docker compose config --quiet
docker compose up -d postgres
docker compose ps
```

The service is published only to `127.0.0.1:5432` and persists data in the `blue_contacts_postgres_data` Docker volume.

## Backend

From `backend/`:

```bash
dotnet restore BlueContacts.slnx
dotnet build BlueContacts.slnx --no-restore
dotnet test BlueContacts.slnx --no-build
```

Set the API connection string in the process environment before EF Core design-time commands, migrations, or starting the API. It is intentionally not committed:

```bash
export ConnectionStrings__Postgres='Host=127.0.0.1;Port=5432;Database=<database>;Username=<user>;Password=<password>'
export Jwt__Issuer='blue-contacts'
export Jwt__Audience='blue-contacts-client'
export Jwt__SigningKey='<at-least-32-random-bytes>'
export ASPNETCORE_ENVIRONMENT=Development
dotnet tool restore
dotnet tool run dotnet-ef database update --project src/BlueContacts.Infrastructure --startup-project src/BlueContacts.Api
dotnet run --project src/BlueContacts.Api --urls http://localhost:5000
```

## Frontend

From `frontend/`:

```bash
npm ci
npm run dev
```

The development server binds to `http://127.0.0.1:5173`.

## Tests and checks

Backend:

```bash
cd backend
dotnet test BlueContacts.slnx --no-build
dotnet list BlueContacts.slnx package --vulnerable --include-transitive
```

Frontend:

```bash
cd frontend
npm run type-check
npm run lint
npm run test:unit
npm run format:check
npm run build
npm audit --omit=dev --json
```

## Local URLs

| Service | URL |
| --- | --- |
| API liveness | `http://localhost:5000/health` |
| API liveness alias | `http://localhost:5000/health/live` |
| API readiness | `http://localhost:5000/health/ready` |
| Swagger UI (Development) | `http://localhost:5000/swagger` |
| OpenAPI JSON (Development) | `http://localhost:5000/swagger/v1/swagger.json` |
| Frontend | `http://127.0.0.1:5173` |

## Structure

```text
backend/
  src/BlueContacts.Domain/          Domain boundary
  src/BlueContacts.Application/     Application contracts and DI
  src/BlueContacts.Infrastructure/  EF Core, Npgsql and health checks
  src/BlueContacts.Api/             HTTP composition root
  tests/                            Unit and integration tests
frontend/                           Vue/TypeScript application shell
docs/                               Requirements and architecture notes
docker-compose.yml                  Local PostgreSQL service
```

See `docs/requirements.md` for the challenge scope and `docs/architecture.md` for dependency direction and implemented foundation boundaries.
