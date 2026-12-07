# API contract

All bodies and errors are JSON. Invalid input returns HTTP 400 with `ProblemDetails`; conflict returns 409; unknown or cross-owner contacts return 404.

## Authentication

| Endpoint | Request | Success | Failure |
| --- | --- | --- | --- |
| `POST /api/auth/register` | `{ "email", "password" }` | 201, `{ accessToken, expiresAtUtc, user }` | 400, 409 |
| `POST /api/auth/login` | `{ "email", "password" }` | 200, same response | 400, 401 generic credentials message |
| `GET /api/auth/me` | Bearer JWT | 200, `{ id, email }` | 401 |

Passwords require at least eight characters with upper case, lower case and a digit. Logout is client-side token disposal.

## Contacts

All contact endpoints require `Authorization: Bearer <accessToken>`.

| Endpoint | Request/query | Success | Failure |
| --- | --- | --- | --- |
| `GET /api/contacts` | `search`, `page`, `pageSize`, `sortBy`, `sortDirection`, `favoritesOnly` | 200, `{ items, page, pageSize, totalCount, totalPages }` | 400, 401 |
| `GET /api/contacts/{id}` | — | 200 contact | 401, 404 |
| `POST /api/contacts` | `{ name, email, phone }` | 201 contact + Location | 400, 401, 409 |
| `PUT /api/contacts/{id}` | `{ name, email, phone }` | 200 contact | 400, 401, 404, 409 |
| `PATCH /api/contacts/{id}/favorite` | `{ isFavorite }` | 200 contact | 400, 401, 404 |
| `DELETE /api/contacts/{id}` | — | 204 | 401, 404 |

A public contact is `{ id, name, email, phone, isFavorite, createdAtUtc, updatedAtUtc }`. `OwnerId`, normalized e-mail and persistence fields are never client inputs or response fields. Listing defaults to `name asc`, uses ID as a deterministic tie breaker, and supports page sizes 1–100.
