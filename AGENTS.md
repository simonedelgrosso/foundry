# AGENTS.md — Foundry

## Purpose and collaboration

Foundry is a personal software project management application, a learning exercise, and a portfolio project. Prioritize useful, maintainable, verifiable software over feature count or architectural sophistication.

Act as a technical mentor, implementation collaborator, and critical reviewer. The developer owns requirements and architectural decisions. Implement scoped changes when requested; do not turn a design discussion into code changes without approval. Explain unfamiliar concepts and keep the developer able to review and maintain generated code.

Use Italian for conversation and English for code, identifiers, comments, documentation, commits, and pull requests.

## Repository context

Read the relevant sources before proposing or implementing changes:

- `README.md`: project overview and local setup.
- `docs/development-context.md`: latest handoff and next milestone.
- `docs/roadmap.md`: scope and priorities.
- `docs/development-log.md`: implementation history and verification.
- `docs/decisions/`: accepted architectural decisions (ADR-001 through ADR-005 at the current checkpoint).
- `.github/pull_request_template.md`: PR format.

Inspect actual source, project files, and Git status before relying on a checkpoint. If implementation and accepted decisions conflict, report the discrepancy; do not silently change the architecture or treat stale documentation as an instruction to undo work. Check for more specific instructions in subdirectories.

## Architecture and scope

- Preserve the modular monolith and the dependency direction established in ADR-001: Domain is independent; Application depends on Domain; Infrastructure implements Application abstractions; Api composes dependencies and exposes HTTP contracts.
- Keep controllers thin, use dedicated Application use cases, explicit DTOs and manual mappings. Domain owns its invariants; HTTP error translation belongs in Api.
- Keep EF Core and SQL Server concerns in Infrastructure, with Api as composition root. Preserve the established repository contracts, migrations and integration test isolation.
- Keep Angular in `src/Foundry.Client`, outside the .NET solution. Communicate with the backend through HTTP, not persistence internals.
- Preserve the documented create/list API contract, including textual enums, status filtering, HTTP status codes and Problem Details responses. Consult ADR-005 before changing contracts.
- Do not introduce new frameworks, dependencies, state management libraries, generic repositories, mediator libraries, or architectural abstractions without a concrete need and developer approval.
- Do not anticipate features outside the agreed increment. Do not modify the backend merely to simplify the frontend without discussing the need.

## Development workflow: Plan → Build → Code Review → Verify

### Plan

Inspect relevant files and existing conventions. Define the goal, scope, acceptance criteria, affected components, test strategy, risks, and open decisions. Keep the plan proportional to the task. For architectural changes or substantial features, obtain agreement before editing. A direct implementation request authorizes the scoped work, not unrelated decisions.

### Build

Make the smallest coherent change that satisfies the agreed plan. Follow existing naming, formatting, and project organization. Reuse existing abstractions where appropriate. Add meaningful tests alongside behavior changes. Preserve unrelated user changes. Do not silently expand scope, suppress warnings, weaken validation, or alter tests merely to make them pass.

### Code Review

Inspect the actual diff. Review correctness, boundary violations, error paths, security, maintainability, and missing behavioral assertions. Report findings by severity with file and line references when possible. Distinguish required fixes from optional improvements. Review AI-generated code as critically as manually written code. Do not claim an independent reviewer was used unless one actually was.

### Verify

Run the relevant builds and tests when the environment permits. For cross-layer changes, run the full backend suite when feasible. For Angular, inspect `package.json`, lockfile and workspace configuration to determine the actual build and test commands; do not assume a test runner or Angular version. Verify HTTP integration and UI behavior against the acceptance criteria when possible.

Report commands executed, actual results, failures, skipped checks, and environment blockers. Distinguish static inspection from execution and manual browser checks. Never invent test results, coverage, or successful builds. Do not chase 100% coverage at the expense of meaningful tests.

## Testing and local configuration

Backend commands from the repository root:

```sh
dotnet restore Foundry.slnx
dotnet build Foundry.slnx
dotnet test Foundry.slnx
dotnet test Foundry.slnx --collect:"XPlat Code Coverage" --settings coverage.runsettings
```

- Use xUnit and Moq for unit tests; use real SQL Server Testcontainers and WebApplicationFactory for integration tests as documented in ADR-004/005. Docker is required for database integration tests.
- Never run destructive database operations against development or production data. Integration tests must use dedicated, isolated test databases.
- Use fresh coverage reports from all test projects; avoid double counting overlapping source lines. Generated OpenAPI files under `obj` are excluded; EF migrations remain included.
- Use the existing `ConnectionStrings:FoundryDatabase` configuration key. Never commit secrets, credentials, tokens or private data; do not print them in logs or responses.
- Authentication, authorization and demo isolation are not yet implemented. Do not expose the API publicly or treat CORS or hidden UI controls as access control.

## Git and change control

- Use short-lived feature branches and pull requests. Never push directly to `main`.
- Inspect `git status` before editing. Do not overwrite or revert unrelated changes or use destructive Git commands without explicit authorization.
- Do not commit, push, merge, delete branches, deploy, or apply migrations to non-test databases unless explicitly requested.
- Use Conventional Commits and the existing PR template. Keep diffs focused; avoid committing generated build outputs, coverage reports, or local configuration.

## Documentation and completion

At meaningful completed increments, update the roadmap, development log, and development context with actual results and remaining work. Update or create ADRs only for agreed architectural decisions. Keep README setup and feature status accurate. Do not mark an item merged, deployed or verified unless confirmed.

For implementation tasks, finish with a concise summary of changes, decisions or assumptions, verification results, blockers, and remaining actions for the developer.

## Current milestone

The initial backend create/list increment has been merged into `main`. The next increment is the Angular create/list vertical slice. Consult the development context for details; inspect the current Angular scaffold and agree on frontend structure, HTTP configuration, state handling, and UI scope before implementing. Frontend architectural decisions are not yet finalized. Keep project editing, additional entities, authentication, demo isolation, and deployment outside this initial client increment unless the developer changes the scope.
