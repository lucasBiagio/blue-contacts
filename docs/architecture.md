# Architecture

## Simplified Clean Architecture

- **Domain** contains business concepts and must not depend on other solution projects.
- **Application** contains use-case contracts and depends on Domain.
- **Infrastructure** owns EF Core, Npgsql, and external implementations; it may depend on Application and Domain.
- **API** is the composition root and depends on Application and Infrastructure.

The API currently exposes foundation endpoints only: liveness, PostgreSQL readiness, and development OpenAPI. Contacts, DTO mappings, repositories, CQRS handlers, and user isolation are planned decisions, not implemented behavior.

## Planned direction

- CQRS may be implemented without requiring MediatR.
- Contact repositories will remain domain-specific.
- Entity-to-DTO mapping will be explicit.
- ASP.NET Core Identity with JWT will secure a future iteration and isolate contacts per user.
- RabbitMQ is conditional on a stable core and is out of scope for this foundation.

## Test strategy

Unit tests will cover domain and application behavior as it appears. Integration tests exercise HTTP contracts and will evolve to use PostgreSQL Testcontainers for data-changing behavior.
