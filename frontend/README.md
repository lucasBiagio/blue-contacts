# Blue Contacts Frontend

Vue 3 application for the Blue Contacts API. It uses TypeScript, PrimeVue Aura, Pinia, Vue Router, Axios, Vitest, ESLint, and Prettier.

## Local development

From this directory:

```bash
npm ci
export VITE_API_BASE_URL='http://localhost:5000'
npm run dev
```

The development server listens on `http://127.0.0.1:5173`. `VITE_API_BASE_URL` is public browser configuration and must never hold a secret.

## Features

- Registration, login, logout, protected-route redirects, and session restoration through `GET /api/auth/me`.
- Bearer token injection for API calls and fail-closed cleanup on authenticated HTTP 401 responses.
- Server-side contacts search, sorting, pagination, creation, editing, favorites, and deletion confirmation.
- Cancellation and stale-response protection for concurrent contact-list requests.

The token is kept in `sessionStorage` for the MVP. This avoids persistence after the browser session but remains exposed to XSS; the API enforces authentication and owner isolation independently of the client.

## UI licensing

The application pins the MIT-licensed PrimeVue 4.5.5, PrimeIcons 7.0.0, and `@primeuix/themes` 2.0.3 releases. Review the package licenses and dependency graph before any future PrimeVue/PrimeUI major upgrade.

## Quality gates

```bash
npm run type-check
npm run lint
npm run format:check
npm run test:unit
npm run build
npm audit --omit=dev
```
