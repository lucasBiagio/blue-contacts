# Architecture

## Simplified Clean Architecture

- **Domain** contains business concepts and must not depend on other solution projects.
- **Application** contains use-case contracts and depends on Domain.
- **Infrastructure** owns EF Core, Npgsql, ASP.NET Core Identity, JWT token generation, migrations and external implementations; it may depend on Application and Domain.
- **API** is the composition root and depends on Application and Infrastructure.

The API exposes liveness/readiness, development OpenAPI, `POST /api/auth/register`, `POST /api/auth/login`, `GET /api/auth/me`, and JWT-protected `/api/contacts` CRUD. Contact queries and mutations are owner-scoped in database queries; cross-owner access is deliberately indistinguishable from a missing contact.

## Simplified CQRS

The application uses a simplified CQRS approach without MediatR. Commands represent state-changing intent (`RegisterCommand`, `LoginCommand`, `CreateContactCommand`, `UpdateContactCommand`, `SetFavoriteContactCommand`, and `DeleteContactCommand`); queries represent read intent (`ContactQuery` and authenticated-user lookup). Controllers validate and route each contract to the shared application service, which owns the use-case rules and delegates persistence to narrow repository interfaces. This preserves separate request models and read/write semantics without adding an in-process mediator or duplicating service logic.

## Implemented decisions

- Commands and queries are separate application contracts; domain-specific repository interfaces avoid a generic repository layer.
- `Contact` normalizes e-mail and Brazilian telephone input in the domain. PostgreSQL enforces uniqueness for `(OwnerId, NormalizedEmail)`.
- Identity uses `Guid` keys. JWTs use a configured issuer, audience and HMAC signing key; invalid credentials return the same generic 401 response.
- EF migrations are generated through the local `dotnet-ef` tool manifest. Do not use `EnsureCreated`.

## Container evaluation architecture

The CP05 evaluation environment is a dedicated Docker Compose project (`blue-contacts-cp05`) and does not alter the pre-existing development PostgreSQL project. It consists of:

- **frontend**: an Nginx runtime image containing only the Vue production build. It publishes `127.0.0.1:8080`, provides SPA history fallback, and proxies `/api/`, `/health`, and `/swagger/` to the API on the internal Docker network.
- **api**: a non-root ASP.NET Core .NET 10 runtime image listening internally on port `8080`. It receives PostgreSQL and JWT configuration through Compose environment variables and exposes the existing liveness/readiness endpoints.
- **migrations**: a one-shot command using the EF Core migration bundle built alongside the API. It waits for PostgreSQL health, applies the existing migrations idempotently, and must complete successfully before the API is started. This avoids host `dotnet ef`, `EnsureCreated`, and concurrent migrators.
- **postgres**: PostgreSQL 17.6 Alpine with a dedicated named volume and health check. It is not published to the host.

The Compose network is internal to the project. API and authenticated responses are not cached by Nginx; static hashed assets may be cached while `index.html` remains uncached. Swagger remains available only through the same localhost-published Nginx endpoint in the explicit `Development` evaluation environment.

## Test strategy

Unit tests cover domain and validation/application behavior. Integration tests run WebApplicationFactory against a disposable PostgreSQL Testcontainers database, apply migrations, and exercise authentication, authorization, contact CRUD, uniqueness, search/favorite query handling and owner isolation.
