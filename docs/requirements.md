# Blue Contacts requirements

## Original requirements

- Address-book CRUD with name, email, and telephone.
- .NET 6 or newer backend and Vue.js frontend.
- Business rules and validation.
- Repositories, services, controllers, interfaces, and dependency injection.
- Entity Framework, Swagger, clean organization, and backend test coverage.
- Strong frontend componentization.

## Requested differentiators

- CQRS.
- Authentication and security.
- RabbitMQ.
- Frontend tests.
- Dockerfile.

## Delivered implementation

The final delivery implements the original required scope and the selected differentiators:

- Complete owner-isolated contact CRUD, including searching, pagination, sorting, and favorites.
- ASP.NET Core Identity authentication, JWT issuance and validation, lockout, authorization, and input validation.
- Vue 3/TypeScript frontend with PrimeVue componentization, protected routes, contact management, and authenticated API consumption.
- Simplified CQRS: commands and queries are represented separately without claiming a full mediator, event-sourcing, or read-model architecture.
- Backend unit and PostgreSQL/Testcontainers integration tests, plus frontend Vitest coverage.
- Backend and frontend Dockerfiles, the isolated Docker Compose evaluation stack, and GitHub Actions CI with independent backend, frontend, and Docker smoke jobs.

RabbitMQ is a requested differentiator but is not implemented in this delivery. It was intentionally excluded to prioritize the required scope, validation, Docker operation, and delivery quality; it is not classified as a mandatory requirement or a delivery blocker.
