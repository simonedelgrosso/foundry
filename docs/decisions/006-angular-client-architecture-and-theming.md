# ADR-006 — Angular Client Architecture and Theming

- **Status:** Accepted
- **Date:** 2026-11-29
- **Scope:** Foundry.Client

## Context

The first Angular increment exposes project creation and listing through the existing REST API. It must work on desktop and mobile browsers and share the visual identity of the portfolio. The portfolio will eventually link to a public demo, and the owner will use a private workspace.

## Decision

### Feature structure and state

Use the Angular router and standalone components. The application shell hosts the Projects page at the root route. Group the page, creation dialog, HTTP service and TypeScript API contracts under the Projects feature.

The page owns the selected filter and list state. Angular signals expose UI state and RxJS `switchMap` cancels superseded GET requests. The dialog uses typed Reactive Forms for input and validation and tracks the POST while it is pending. After successful creation, the page refetches the server data. A creation made while viewing `Archived` switches the filter to `Active` so the new project is visible. Keep creation confirmation separate from list errors so retrying a failed refresh only repeats the GET.

### HTTP integration

Use `HttpClient` and explicit TypeScript types for the HTTP contract defined in [ADR-005](005-rest-api-design-and-error-handling.md). The server owns persistence and project filtering. The client performs immediate form validation and presents API validation errors in the form.

Use relative `/api` URLs. In local development, the Angular CLI proxy forwards these requests to the API's loopback HTTP profile at `http://localhost:5204`. The proxy keeps browser requests on the Angular development origin. Production routing and API origin configuration will be decided when the deployment topology is agreed.

### UI and portfolio theme

Use native HTML controls, including a modal `<dialog>` for creation and buttons with `aria-pressed` for status badges. Use SCSS for responsive layouts and keep a small set of semantic CSS tokens in Foundry for the portfolio's typography, surfaces and accent colors. The browser's color scheme preference selects the light or dark palette. Keep the tokens local so the client can build and run independently of the portfolio.

Use Font Awesome Free Solid SVG icons to match the portfolio. Import individual icons in the Angular components that render them. Icons next to descriptive text are decorative and hidden from assistive technology.

## Alternatives considered

- Angular Material supplies a themed component library and test harnesses. Its benefits grow as more screens reuse those components. The initial page and dialog use native controls and the portfolio's existing style.
- Angular CDK supplies reusable dialog and overlay behavior with custom styling. A single native dialog meets the current interaction requirements.
- A shared state store can coordinate data used by multiple routes. The initial feature has one page and a dialog, and their state can stay local.

## Consequences

Feature code owns responsive layout and accessible error feedback. Vitest, Angular TestBed and HTTP mocks cover the client flow. Browser checks cover keyboard interaction and the local proxy against the API.

The client must follow changes to the HTTP contract when maintaining its TypeScript types. Portfolio design changes may require corresponding token updates in Foundry.

The public demo will use fictional data and server-enforced read-only access. The private workspace will require server-side identity and authorization. The demo and workspace may share client presentation. Identity provider, data isolation design and hosting remain separate decisions.

## Related decisions and verification

- [ADR-001 — Solution and repository structure](001-solution-structure.md)
- [ADR-005 — REST API Design and Error Handling](005-rest-api-design-and-error-handling.md)
- [Development Log — Angular project creation and listing](../development-log.md#2026-11-29--angular-project-creation-and-listing)
