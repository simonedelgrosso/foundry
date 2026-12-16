# ADR-006 — Angular Client Architecture and Theming

- **Status:** Accepted
- **Date:** 2026-11-29
- **Last updated:** 2026-12-16
- **Scope:** Foundry.Client

## Context

The first Angular increment exposes project creation and listing through the existing REST API. It must work on desktop and mobile browsers and share the visual identity of the portfolio. The portfolio will eventually link to a public demo, and the owner will use a private workspace.

## Decision

### Feature structure and state

Use the Angular router and standalone components. The Projects page is at the root route, and project details are at `/projects/:id`. Keep both pages, the shared project dialog, the HTTP service and TypeScript contracts in the Projects feature.

The list owns the selected filter and list state. Angular signals expose UI state and RxJS `switchMap` cancels superseded GET requests. After successful creation, the list refetches the server data. Creating while viewing `Archived` switches the filter to `Active`. Keep creation confirmation separate from list errors so retrying a failed refresh only repeats the GET.

The shared dialog uses typed Reactive Forms and prevents duplicate submissions while a POST or PUT is pending. Only active details offer **Edit project**. Editing prefills the form, and a successful PUT replaces the displayed details with the response. Cancel discards the draft. Closing the dialog after a 404 or 409 refreshes the detail. The detail and the dialog own their state.

Active details offer **Archive project** with a native confirmation dialog. Archived details offer **Restore project** directly. While a transition is pending, the detail blocks duplicate submissions and editing. Success and conflicts refresh the current detail. If the refresh fails, **Retry** repeats the GET. The detail announces the outcome and updates the available actions from the refreshed project.

Archived details also offer **Delete permanently**. The native confirmation dialog names the project, explains that deletion is irreversible, and initially focuses **Cancel**. Cancel and Escape return focus to the trigger. Pending deletion blocks duplicate requests and restoration. A successful DELETE replaces the detail route with the `All` list, focuses the list heading, and announces the result for that navigation. A 404 or 409 refreshes the detail and a refresh retry sends only a GET.

Project details include a work item list with local filter selections and server-side status and priority filtering. The shared form uses **Description** for tasks and **Steps to reproduce** for bugs. A type change retains the existing text. The deletion confirmation names the item and requires a separate action. A successful write refreshes the list using the selected filters. Archived projects show the list in read-only mode. The project deletion confirmation explains that the associated work items are also removed.

### HTTP integration

Use `HttpClient` and explicit TypeScript types for the HTTP contract defined in [ADR-005](005-rest-api-design-and-error-handling.md). The server owns persistence and project filtering. The client performs immediate form validation and presents API validation errors in the form.

Feature services use relative `/api` URLs. The Angular CLI proxy sends them to the API's loopback HTTP profile at `http://localhost:5204` during development. For deployment, the interceptor prefixes those URLs with the configured HTTPS API origin and attaches the in-memory owner token. Angular uses hash-based routes for GitHub Pages. See [ADR-007](007-owner-authentication.md).

### UI and portfolio theme

Use native HTML controls, including a modal `<dialog>` for creation and editing and buttons with `aria-pressed` for status filters. The detail heading and panel share the width of the project list through the application container. Use SCSS for responsive layouts and keep a small set of semantic CSS tokens in Foundry for the portfolio's typography, surfaces and accent colors. Keep the tokens local so the client can build and run independently of the portfolio.

The header's theme button switches between the light and dark palettes. In the absence of an explicit choice, Foundry follows the system color scheme and its changes. The portfolio and Foundry use the same `localStorage` key, `theme`, so pages served from the same origin load the same preference. A script in the document head applies the saved theme before rendering. If storage is blocked, the button still changes the theme for the current page.

Use Font Awesome Free Solid SVG icons to match the portfolio. Import individual icons in the Angular components that render them. Icons next to descriptive text are decorative and hidden from assistive technology.

## Alternatives considered

- Angular Material supplies a themed component library and test harnesses. Its benefits grow as more screens reuse those components. The initial page and dialog use native controls and the portfolio's existing style.
- Angular CDK supplies reusable dialog and overlay behavior with custom styling. A single native dialog meets the current interaction requirements.
- A shared state store can coordinate data used by multiple routes. The list and detail can each load the data they use and keep UI state local.

## Consequences

Feature code owns responsive layout and accessible error feedback. Vitest, Angular TestBed and HTTP mocks cover the client flow. Browser checks cover keyboard interaction and the local proxy against the API.

The client must follow changes to the HTTP contract when maintaining its TypeScript types. Portfolio design changes may require corresponding token updates in Foundry.

The demo shares the project and work item screens on the anonymous routes `/#/demo` and `/#/demo/projects/:id`. Angular providers on the parent route supply in-memory project and work item operations to the shared components. Both demo routes share one fictional dataset, and a page refresh resets it. Demo navigation stays under `/demo` and makes no API requests. The owner routes continue to use HTTP and require server-side owner authorization.

## Related decisions and verification

- [ADR-001 — Solution and repository structure](001-solution-structure.md)
- [ADR-005 — REST API Design and Error Handling](005-rest-api-design-and-error-handling.md)
- [Development Log — Angular project creation and listing](../development-log.md#2026-11-29--angular-project-creation-and-listing)
- [Development Log — Active project editing](../development-log.md#2026-11-30--active-project-editing)
- [Development Log — Interactive browser demo](../development-log.md#2026-12-09--interactive-browser-demo)
