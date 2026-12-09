# ADR-005 — REST API Design and Error Handling

- **Status:** Accepted
- **Date:** 2026-11-29
- **Last updated:** 2026-12-09
- **Scope:** Foundry.Api and HTTP integration testing

## Context

The initial Project creation and retrieval use cases and SQL Server persistence are implemented under ADR-001 through ADR-004. The Angular client requires a stable HTTP boundary without coupling transport concerns to Domain or Application. Creation and listing shipped first, followed by project details. The edit increment extends the project resource with an active-only update.

## Decision

### HTTP endpoints and contracts

Expose project and work item operations through ASP.NET Core controllers with `[ApiController]` under `/api/projects`. Inject dedicated Application use cases, propagate cancellation tokens, and map HTTP DTOs manually.

| Method and route | Input | Success |
| --- | --- | --- |
| `POST /api/projects` | JSON creation request | `201 Created`, `ProjectDto`, `Location` for the new project's detail URL |
| `GET /api/projects` | Optional `status` query parameter | `200 OK`, array of `ProjectDto` |
| `GET /api/projects/{id}` | Positive `int` route ID | `200 OK`, `ProjectDto` for an active or archived project |
| `PUT /api/projects/{id}` | Positive `int` route ID and all three editable fields | `200 OK`, updated `ProjectDto` |
| `POST /api/projects/{id}/archive` | Positive `int` route ID | `204 No Content` |
| `POST /api/projects/{id}/restore` | Positive `int` route ID | `204 No Content` |
| `DELETE /api/projects/{id}` | Positive `int` route ID | `204 No Content` |

The creation request contains `name`, `description`, and `category`. All are required; name and description must not be blank, name has a maximum length of 255, and category must be valid. Nullable request DTO properties and data annotations allow missing/null values to be rejected by automatic MVC validation. Domain invariants remain authoritative.

The shared API `ProjectDto` contains `id`, `name`, `description`, `category`, and `isArchived`. API DTOs are separate from Application contracts. JSON uses camelCase property names. Category values are textual enum names (`Other`, `Web`, `Mobile`, `Desktop`, `Game`, `Embedded`); numeric JSON enum values are rejected. Configure `JsonStringEnumConverter(allowIntegerValues: false)` in MVC JSON options and HTTP JSON options so generated OpenAPI reflects the enum representation.

Creation uses `CreatedAtAction` to include the detail endpoint in `Location` and returns the existing body with the persisted identifier and initial archive state. Listing returns an empty array when no projects match. No ordering, pagination, or additional search contract is established.

Use the unconstrained `{id}` route segment and MVC `int` binding with a range of 1 through `int.MaxValue`. Malformed, out-of-range and nonpositive IDs return 400 with an `id` error in `ValidationProblemDetails`. A valid ID without a matching project returns 404 with `ProblemDetails`. Application validates its own input and returns a nullable `ProjectDto`. Infrastructure looks up the primary key with `AsNoTracking()` and SQL Server's existing schema.

### Project editing

PUT requires a nonblank `name` of at most 255 characters, a nonblank `description`, and one textual `category` name. Category names are accepted case-insensitively. HTTP validation runs before project lookup. A valid request for a missing project returns 404. A valid request for an archived project returns 409. Archived projects remain readable through GET.

Domain validates the three fields before changing any of them. The repository saves them in one update conditioned on the project still being active. When two writes succeed for the same active project, the last completed write determines the stored fields. Repeating a successful request with the same values returns 200.

### Project archiving and restoration

The archive and restore endpoints take no request body. They use the existing route ID validation and missing-project response. Archiving transitions an active project to archived. Restoration transitions an archived project to active. Both endpoints return 409 with Problem Details if the transition is incompatible with the current state, including repeated requests for the same transition.

The dedicated use cases call the domain transition methods. The repository changes only `IsArchived` in a single update conditioned on the project ID and its required starting state. If the update affects no row, a new lookup distinguishes a missing project from a conflict. The detail and status-filtered list endpoints reflect the persisted state. Archived projects remain readable and reject edits until restored.

### Permanent project deletion

DELETE takes no request body and uses the existing route ID validation. An archived project is permanently removed and returns 204. A missing project returns 404, including a retry after successful deletion. An active project returns 409.

The use case attempts a single SQL delete restricted to the project ID and archived state. If no row is deleted, it looks up the ID to distinguish 404 from 409. A restore that completes first prevents deletion. When deletion completes first, restoration finds no project.

### Project work items

The base route is `/api/projects/{projectId}/work-items`. Both route IDs are positive integers.

| Method and suffix | Input | Success |
| --- | --- | --- |
| `GET` collection | Optional `status` and `priority` filters | 200 with a possibly empty array |
| `GET /{id}` | Work item ID | 200 with the work item |
| `POST` collection | Type, title, optional description, completion criteria, and priority | 201 with the saved work item and its URL in `Location` |
| `PUT /{id}` | Type, title, status, priority, optional description and completion criteria | 200 with the saved work item |
| `DELETE /{id}` | Work item ID | 204 |

Requests use case-insensitive textual enum names. Filters can be combined and accept one value each. Invalid input returns 400 with Validation Problem Details. POST assigns `Open` and uses `Medium` when priority is omitted or null. PUT replaces all editable fields. Blank optional text is stored as null. Responses include `id`, `projectId`, `type`, `title`, `description`, `completionCriteria`, `status`, and `priority`.

A missing project or an absent work item under the specified project returns 404. Archived projects support reads and return 409 for writes to their work items. The SQL Server transaction and cascade behavior are described in [ADR-004](004-persistence-and-integration-testing.md#work-item-persistence).

### Status filtering

Accept `All`, `Active`, and `Archived` case-insensitively. An absent `status` defaults to `All`; explicitly empty, whitespace-only, numeric, unknown, and comma-separated values are rejected with 400. Validate the textual query parameter against enum names before parsing into the Application filter. JSON enum converters do not govern query binding. Filtering remains in the persistence query.

### Validation and error handling

Use automatic MVC validation for malformed JSON and invalid request DTOs, and `ValidationProblem(ModelState)` for invalid query filters and invalid PUT category names. Use `AddProblemDetails`, `AddExceptionHandler<GlobalExceptionHandler>`, and exception handling middleware for centralized exception translation.

| Condition | Response |
| --- | --- |
| Invalid HTTP input | 400, ValidationProblemDetails |
| DomainValidationException or ApplicationValidationException | 400, ValidationProblemDetails with title `Validation failed` |
| No project matches a valid ID | 404, ProblemDetails with title `Project not found.` |
| An archived project cannot accept an edit | 409, ProblemDetails with title `Cannot modify an archived project.` |
| An archive request conflicts with the project state | 409, ProblemDetails with title `Cannot archive an archived project.` |
| A restore request conflicts with the project state | 409, ProblemDetails with title `Cannot restore an active project.` |
| A delete request targets an active project | 409, ProblemDetails with title `Cannot delete an active project.` |
| Unexpected exception | 500, generic ProblemDetails via middleware |

The custom validation exceptions derive from `ArgumentException` (ADR-002 and ADR-003). The handler uses the parameter name as the error key, or an empty key when absent, and preserves the validation message. Generic argument errors, null guards and invalid operation errors are not automatically classified as client validation failures. Unexpected error details must not be disclosed in Production. Error-key normalization is deferred until justified.

### Composition and OpenAPI

Keep native dependency injection in Api. Resolve the configured SQL Server connection string inside the DbContext options callback so test configuration can override it before resolution. Repository and use cases remain scoped. Expose the native OpenAPI document in Development only. No additional OpenAPI library or custom transformer is introduced for this increment.

Known documentation limitations include the allowed project and work item filter values, the project status filter default, textual values accepted in request bodies, required nullable request properties, error media types, and numeric property schemas. Revisit before relying on generated clients. Response enums use textual schemas.

### HTTP integration testing

Use `Microsoft.AspNetCore.Mvc.Testing`, `WebApplicationFactory<Program>` and a public partial `Program` declaration. Reuse the SQL Server fixture described in ADR-004, exposing a database-specific connection string. Override `ConnectionStrings:FoundryDatabase` through test configuration. Each controller test uses a unique migrated database and its own host/client; dispose host/client before deleting the database. Verify actual persistence through independent contexts. Seed GET scenarios directly through EF Core rather than through POST. Do not depend on result ordering.

Test centralized exception handling separately using a Production test host and Moq fault injection: register the test owner authentication scheme and replace `IProjectRepository` through `WithWebHostBuilder` and `ConfigureTestServices`. Send valid requests, verify repository invocation and the actual HTTP error contract, including non-disclosure of internal error details. These tests do not require SQL Server.

The read-only detail integration tests verify responses for both archive states, invalid and missing IDs, and following the creation response's `Location` to retrieve the persisted project.

The edit integration tests use independent GET requests to compare all project fields after successful and rejected PUT requests. A repository test verifies the conditional write when a project is archived after the edit reads it.

The archive and restore integration tests cover invalid and missing IDs, concurrent duplicate requests, and persisted details and list membership. A repository test verifies that a pending archive preserves a newer edit and rejects a second transition based on the previous state.

The deletion integration tests cover invalid IDs, concurrent deletion and restoration, duplicate deletes, field preservation after a conflict, and independent reads of the detail and filtered lists.

## Alternatives considered

- Returning Domain entities directly: rejected to keep the HTTP contract separate from domain behavior.
- Mapping all argument exceptions to 400: rejected because programming/configuration errors would be misclassified.
- Relying on default enum query binding: rejected because the desired textual-only filter contract is stricter.
- Testing every exception through a real database failure: rejected in favor of deterministic fault injection for middleware behavior.
- Custom OpenAPI transformers were deferred until consumers require a more precise generated contract.

## Consequences

The initial HTTP contract is explicit and exercised through the real ASP.NET Core pipeline. Manual mapping and separate DTOs add small amounts of code. SQL Server integration tests cost more time than unit tests but verify actual persistence. Fault injection verifies translation, not the source of domain validation errors. Coverage is not a substitute for behavioral assertions.

## Verification and follow-up

For the initial API increment, the developer reported 98 passing tests (49 unit, 49 integration), with integration tests taking approximately 34 seconds. The baseline Cobertura reports excluding `obj` measured 352/356 lines (98.88%) and 32/34 branches (94.12%). `ProjectsController` and `GlobalExceptionHandler` both had full measured line and branch coverage at that checkpoint. The baseline gaps were configuration and constructor guards and the initial migration rollback.

The initial API increment was verified locally and merged into `main` on 2026-11-29. The development log records verification for [permanent project deletion](../development-log.md#2026-12-06--permanent-project-deletion) and [project work items](../development-log.md#2026-12-08--project-work-items).

[ADR-007](007-owner-authentication.md) adds bearer-protected reads and writes. Protected requests without a valid session return 401 and the `WWW-Authenticate: Bearer` header. `POST /api/auth/login` is anonymous and requires nonblank `username` and `password` JSON fields, limited to 256 and 128 characters respectively. It returns 200 with `accessToken` on success, 400 on invalid input, 401 on a rejected login, or 429 on rate limiting. `POST /api/auth/logout` requires a valid session, revokes it, and returns 204. The API sends `Cache-Control: no-store` for these responses and the protected API routes.

## Related decisions

- [ADR-001 — Solution and repository structure](001-solution-structure.md)
- [ADR-002 — Project Domain Model and Lifecycle](002-project-domain-model.md)
- [ADR-003 — Application Layer Design](003-application-layer-design.md)
- [ADR-004 — Persistence and Integration Testing](004-persistence-and-integration-testing.md)
