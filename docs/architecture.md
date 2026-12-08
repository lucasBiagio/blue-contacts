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

## Test strategy

Unit tests cover domain and validation/application behavior. Integration tests run WebApplicationFactory against a disposable PostgreSQL Testcontainers database, apply migrations, and exercise authentication, authorization, contact CRUD, uniqueness, search/favorite query handling and owner isolation.
