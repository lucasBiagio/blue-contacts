# Blue Contacts

Technical challenge implementation for a contacts application. The delivered application provides Identity-backed registration and JWT authentication, plus owner-isolated contact management through a Vue 3 and PrimeVue frontend. Users can register and sign in, search and paginate contacts, create, edit, delete, and mark contacts as favorites.

## Stack

- .NET 10 / ASP.NET Core Web API
- EF Core with Npgsql/PostgreSQL
- Serilog, Swagger/OpenAPI, FluentValidation
- Vue 3, TypeScript, Vite, Vue Router, Pinia, PrimeVue and PrimeIcons
- PostgreSQL 17.6 Alpine via Docker Compose
- xUnit, Vitest, ESLint and Prettier

## Prerequisites

- Docker Engine with Docker Compose for the Docker Quick Start.
- .NET SDK 10.0.401 (pinned by `backend/global.json`) and Node.js/npm only for manual development and local quality gates.

## Docker Quick Start (isolated CP05 evaluation environment)

The CP05 stack is intentionally isolated from the development PostgreSQL Compose project: it uses the dedicated Compose project name `blue-contacts-cp05`, the named volume `blue-contacts-cp05-postgres-data`, an internal network, and only publishes the frontend on `127.0.0.1:8080`.

1. Create a private environment file from the safe template. Do not reuse development or production credentials, and do not commit the resulting `.env.cp05` file.

   PowerShell:

   ```powershell
   Copy-Item docker-compose.cp05.env.example .env.cp05
   $rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
   $passwordBytes = New-Object byte[] 24
   $jwtBytes = New-Object byte[] 48
   $rng.GetBytes($passwordBytes)
   $rng.GetBytes($jwtBytes)
   $password = ($passwordBytes | ForEach-Object { $_.ToString('x2') }) -join ''
   $jwtKey = [Convert]::ToBase64String($jwtBytes)
   $rng.Dispose()
   # Put $password in CP05_POSTGRES_PASSWORD and ConnectionStrings__Postgres.
   # Put $jwtKey in CP05_JWT_SIGNING_KEY. Keep every value private.
   ```

   The PowerShell commands use `RandomNumberGenerator`, work in Windows PowerShell 5.1 and modern PowerShell, and keep the generated values assigned locally instead of printing them. The 24-byte hexadecimal PostgreSQL password avoids connection-string delimiter characters; the JWT key is 48 random bytes encoded as Base64.

   POSIX shell:

   ```bash
   cp docker-compose.cp05.env.example .env.cp05
   # Generate values locally, then place them only in .env.cp05:
   openssl rand -hex 24
   openssl rand -base64 48
   ```

   Fill all three blank credential values in `.env.cp05`: `CP05_POSTGRES_PASSWORD`, `ConnectionStrings__Postgres`, and `CP05_JWT_SIGNING_KEY`. Set `ConnectionStrings__Postgres` to the same database, user, and password specified by the `CP05_POSTGRES_*` variables. For example:

   ```dotenv
   ConnectionStrings__Postgres=Host=postgres;Port=5432;Database=blue_contacts_cp05;Username=blue_contacts_cp05_app;Password=REPLACE_WITH_GENERATED_PASSWORD
   ```

   This connection string is illustrative only: `REPLACE_WITH_GENERATED_PASSWORD` is not a valid credential and must be replaced with the cryptographically generated `CP05_POSTGRES_PASSWORD` value. The tracked example deliberately leaves all credentials empty; `${VAR:?message}` then makes `docker compose ... config --quiet` fail until each required value is non-empty.

2. Validate, build, and start the isolated stack:

   ```bash
   docker compose --env-file .env.cp05 -f docker-compose.cp05.yml config --quiet
   docker compose --env-file .env.cp05 -f docker-compose.cp05.yml up --build -d
   docker compose --env-file .env.cp05 -f docker-compose.cp05.yml ps
   ```

   The one-shot `migrations` service applies the existing EF Core migrations before the API can start. It is idempotent and does not use `EnsureCreated`; a migration failure prevents the API and frontend from becoming healthy.

3. Open the local evaluation endpoints:

   | Service | URL |
   | --- | --- |
   | Frontend | `http://127.0.0.1:8080` |
   | Swagger UI | `http://127.0.0.1:8080/swagger/` |
   | API liveness | `http://127.0.0.1:8080/health` |
   | API readiness | `http://127.0.0.1:8080/health/ready` |

   Nginx serves the compiled SPA, provides history fallback for browser reloads, and reverse-proxies `/api/`, `/health`, and `/swagger/` to the internal API. The production frontend build uses the relative API base URL `/`; no browser call uses a container-local `localhost` address. If the API service is recreated by itself and receives a different internal IP address, the running Nginx process can retain stale DNS resolution for `api`; restart or recreate the `frontend` service to refresh it. This is an operational recovery note, not a proxy refactor.

   Create the first account from the frontend registration screen, then sign in. For protected endpoints in Swagger, use `POST /api/auth/login` to obtain a JWT, select **Authorize**, and enter the returned token in the Bearer JWT authorization field. The API's Swagger security scheme is configured for the `Authorization` header and Bearer JWTs.

4. Inspect or control only this CP05 stack:

   ```bash
   docker compose --env-file .env.cp05 -f docker-compose.cp05.yml logs -f
   docker compose --env-file .env.cp05 -f docker-compose.cp05.yml restart
   docker compose --env-file .env.cp05 -f docker-compose.cp05.yml down
   ```

   `down` preserves the CP05 volume and its data. To remove **only** the disposable CP05 database after confirming the project file and Compose project name, run:

   ```bash
   docker compose --env-file .env.cp05 -f docker-compose.cp05.yml down -v
   ```

   If port `8080` is occupied, stop the conflicting process or change the published host port deliberately in `docker-compose.cp05.yml`; do not change the internal service ports or point containers at host `localhost`.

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
export VITE_API_BASE_URL='http://localhost:5000'
npm run dev
```

`VITE_API_BASE_URL` is the only frontend API configuration. It must contain no secret: Vite exposes `VITE_*` values to the browser. The client stores the JWT only in `sessionStorage` for the MVP, clears it on logout and authenticated HTTP 401 responses, and restores a session only after verifying `GET /api/auth/me`. This carries the residual XSS risk inherent to JavaScript-readable token storage; production hardening should use a reviewed session strategy and XSS defenses.

The frontend provides registration/login, protected routes, server-side contact searching/paging/sorting, contact creation/editing/deletion, favorites, and owner-isolated API consumption. The API remains authoritative for ownership; the browser never sends an `OwnerId`.

The UI stack is pinned to the MIT-licensed PrimeVue 4.5.5, PrimeIcons 7.0.0, and `@primeuix/themes` 2.0.3 releases. Review PrimeVue and PrimeUI licensing before adopting any future major version.

## Delivery limitations

- The migration bundle is built for `linux-x64`; the validated architecture is Linux x86-64, including a compatible Docker Desktop environment. Native ARM64 support is not claimed by this delivery.
- The frontend stores the MVP JWT in `sessionStorage`, with the residual XSS risk described above.
- RabbitMQ is a requested differentiator and is not implemented in this version. It is not a mandatory requirement or delivery blocker.

## Delivery quality evidence

The delivery baseline reconciles 67 automated tests: 22 backend unit tests, 14 PostgreSQL/Testcontainers integration tests, and 31 frontend tests. Backend product-code coverage was previously measured at **85.44%**; this is a product-code measurement, not an aggregate coverage claim that includes EF migrations or generated artifacts.

GitHub Actions runs three independent jobs: backend, frontend, and Docker smoke. The production-only `npm audit --omit=dev` check is a CI gate; the full audit remains available for review and may report accepted findings in development dependencies. This is not an assertion of absolute vulnerability absence.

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

## Continuous Integration

[![CI](https://github.com/lucasBiagio/blue-contacts/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/lucasBiagio/blue-contacts/actions/workflows/ci.yml)

The GitHub Actions workflow in `.github/workflows/ci.yml` runs on pushes to `main` and `feature/cp06-ci`, pull requests targeting `main`, and manual dispatches. It uses read-only repository permissions, cancels obsolete runs for the same workflow/ref pair, and has separate backend, frontend, and Docker smoke jobs.

- **Backend:** installs the SDK pinned in `backend/global.json`, restores and builds in Release, then runs the unit and PostgreSQL Testcontainers integration suites separately. Each suite emits a distinct TRX result and Coverlet `XPlat Code Coverage` output. The workflow uploads these outputs even when a test gate fails. The CP06-A publication baseline reconciled 22 unit tests and 14 integration tests; future changes are required to pass every discovered test rather than preserve those historical counts.
- **Frontend:** uses Node.js 22 and `npm ci`, then runs formatting, lint, type-check, the Vitest suite, and the production build. The CP06-A publication baseline reconciled 31 tests in 9 files; future changes are required to pass every discovered test rather than preserve that historical count. It records full and production-only `npm audit` JSON outputs separately; the production-only audit is a gate, while the full report exposes development-dependency findings without converting accepted development-only findings into an artificial release failure.
- **Docker smoke:** generates a private, per-run Compose environment file in the GitHub runner temporary directory. It validates the approved CP05 Compose file, builds the backend and frontend images, starts the isolated disposable runner stack, waits for PostgreSQL/migrations/API/frontend readiness, and smoke-tests the SPA, health endpoints, authorization boundary, OpenAPI document, and Swagger UI assets through Nginx. The teardown runs only on the disposable GitHub runner and removes its ephemeral volume.

The workflow never requires personal secrets, connects to an external database, deploys, or publishes container images. Its local validation does not prove a remote GitHub Actions run; a real workflow execution remains required after the workflow is published.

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
docker-compose.yml                  Existing local PostgreSQL service
docker-compose.cp05.yml             Isolated full Docker evaluation stack
docker-compose.cp05.env.example     Safe template for CP05 local-only secrets
```

See `docs/requirements.md` for the challenge scope and `docs/architecture.md` for dependency direction and implemented foundation boundaries.
