# Foundry — Development Context

**Checkpoint:** 2026-12-26

**Milestone:** The project lifecycle, project-scoped task and bug management, owner authentication, and the interactive browser demo are implemented. The original demo was merged in [PR #12](https://github.com/simonedelgrosso/foundry/pull/12). The standalone demo is published on GitHub Pages under `/foundry/` and linked from the English and Italian portfolio pages; it was verified live on 2026-12-22 (loads, shows the three demo projects, no owner sign-in). The [Pages workflow](../.github/workflows/pages.yml) deploys automatically on pushes to `main`. Recent merges through PR #18 (2026-12-20) were UI polish: theme toggle, filter borders, required-field indicators, work item type filter and result count.

**M0.1 evidence:** The [local run and provider preflight](validation/runs/2026-12-26-local-m01-001.md) established the baseline. [Local preparation](validation/runs/2026-12-26-local-m01-002.md) patched two Identity findings, restricted allowed hosts and recorded zero Gitleaks findings. The [hosted run](validation/runs/2026-12-26-monsterasp-m01-001.md) demonstrated HTTPS startup, SQL marker verification, and authenticated persistence and Owner session continuity across an IIS recycle on MonsterASP.NET Free. The published Free terms permit synthetic validation and exclude production workloads. Data Protection key-ring persistence and provider qualification remain open.

**M0.2 evidence:** Both the [local Inspector control](validation/runs/2026-12-26-inspector-m02-001.md) and the [hosted Inspector control through IIS](validation/runs/2026-12-26-monsterasp-m02-001.md) passed. The hosted probe was disabled after the first run, then [reactivated and verified with a new short-lived credential](validation/runs/2026-12-26-monsterasp-m02-002.md) for the Owner-run Axo checks.

**Next step:** Axo reported successful [interactive](validation/runs/2026-12-26-axo-m02-001.md), [delegated background](validation/runs/2026-12-26-axo-m02-002.md) and [scheduled](validation/runs/2026-12-26-axo-m02-003.md) calls. [M0.2 is closed](validation/runs/2026-12-26-monsterasp-m02-002.md). Foundry disabled the probe and verified that the revoked credential retained in Axo is rejected. The Owner confirmed that the scheduled job has no future runs. Continue with the M0.3 authentication compatibility check. Keep the Data Protection check in the hosting evidence backlog. The [migration run](validation/runs/2026-12-26-local-m01-004.md#remote-migration-execution-follow-up) records three Identity index-width warnings for features the current Owner flow does not use. Review the production hosting decision under ADR-010 before stable exposure. The [release plan](release-plan.md) defines approved scope under the [design freeze](design-review.md#design-freeze). REV-003 has an approved replacement under [ADR-011](decisions/011-agent-owned-assignments.md). Verify agent isolation and versioned transfers in M0.4 and run [M0.6](implementation-plan.md#m06--first-agent-pilot) before M1. Tool 22 implementation moves to M6.

- Preserve the existing Owner workflow and isolated demo. The API still reads Client:Origin until the planned endpoint migration.
- Use [infrastructure qualification](validation/infrastructure-matrix.md), [client qualification](mcp-client-compatibility.md), [security](validation/security-authorization.md) and [concurrency](validation/workflow-concurrency.md) for evidence.
- Use [agent workspace rules](agent-workspace.md), [ranking vectors](ranking/README.md) and [MCP contracts](mcp-tools.md) as design references. M5 uses a dedicated test repository. M6 requires three supervised changes to Foundry itself.

**PR CI:** The [early PR workflow](implementation-plan.md#early-pull-request-ci) passed local and hosted verification and was merged in [PR #22](https://github.com/simonedelgrosso/foundry/pull/22). Hosted failure reporting and required checks on `main` remain pending.

## Purpose of this document

This is a handoff checkpoint for continuing Foundry development in a new conversation or with another AI assistant. It summarizes the current state, established decisions, working conventions and next steps. It is not a replacement for the source code, ADRs, roadmap or development log. If this document conflicts with the repository, inspect the current implementation and accepted ADRs before proceeding.

## 1. Project overview

Foundry is evolving into a development workspace for AI agents. It originated from Officina Progetti. The implementation sections below describe the current owner workspace.

Goals:
- Build a genuinely useful tool for managing personal software projects.
- Learn and practice software architecture, automated testing and deployment.
- Produce a maintainable portfolio project.
- Support a private local owner account and an interactive public demo with fictional data that resets on page refresh. Public registration is outside the scope.

The API requires a valid owner session for project and work item reads and writes. The demo has its own fictional dataset in browser memory.

## 2. Technology and architecture

| Area | Current decision or direction |
|---|---|
| Backend | C#, .NET 10, ASP.NET Core Web API |
| Frontend | Angular |
| Persistence | Entity Framework Core 10.0.15 and SQL Server |
| Testing | xUnit; Moq for unit tests and HTTP fault injection; SQL Server Testcontainers; WebApplicationFactory for HTTP integration tests |
| Architecture | Lightweight Clean Architecture, single deployable backend |
| Source control | Git and GitHub, single repository |
| Frontend hosting | GitHub Pages, default HTTPS hostname |
| Backend hosting | MonsterASP.NET, default HTTPS hostname |
| Database hosting | Hosted SQL Server setup pending |

Use personal cloud resources rather than employer-provided credits for production hosting. Hosting costs and configuration remain to be evaluated.

### Solution structure

```text
foundry/
├── AGENTS.md                  # Repository-wide coding agent instructions
├── Foundry.slnx
├── src/
│   ├── Foundry.Domain/
│   ├── Foundry.Application/
│   ├── Foundry.Infrastructure/
│   ├── Foundry.Api/
│   └── Foundry.Client/          # Angular, outside the .NET solution
├── tests/
│   ├── Foundry.Domain.Tests/
│   ├── Foundry.Application.Tests/
│   └── Foundry.IntegrationTests/
├── docs/
│   ├── decisions/
│   │   ├── 001-solution-structure.md
│   │   ├── 002-project-domain-model.md
│   │   ├── 003-application-layer-design.md
│   │   ├── 004-persistence-and-integration-testing.md
│   │   ├── 005-rest-api-design-and-error-handling.md
│   │   ├── 006-angular-client-architecture-and-theming.md
│   │   └── 007-owner-authentication.md
│   ├── development-context.md
│   ├── development-log.md
│   └── roadmap.md
├── .github/
│   └── pull-request-template.md
└── README.md
```

This is the established layout; check actual paths and project references before editing.

### Dependency direction

- Domain has no dependency on other Foundry layers.
- Application depends on Domain.
- Infrastructure depends on Application and Domain and implements persistence abstractions.
- Api depends on Application and Infrastructure, including composition and dependency injection.
- Client communicates with the API over HTTP.

Avoid introducing MediatR, generic repositories, explicit Unit of Work, microservices, or other abstractions without a concrete requirement. These decisions can be revisited when justified.

## 3. Domain layer

### Project entity

`Foundry.Domain.Models.Project` is implemented and tested.

| Property | Type | Rules |
|---|---|---|
| Id | int | Database-generated; private setter; default 0 before persistence |
| Name | string | Required, not whitespace; maximum 255 characters; duplicates allowed |
| Description | string | Required, not whitespace; maximum length not decided |
| Category | ProjectCategory | Must be a defined enum value |
| IsArchived | bool | Initially false; changed through domain behavior |

`ProjectCategory` is defined in `Foundry.Domain.Enums`. Established categories: Other, Web, Mobile, Desktop, Game, Embedded. Check actual enum values in source before relying on numeric representations.

The constructor receives name, description and category. Properties use private setters. Public behavior includes `UpdateDetails`, the individual field setters, `Archive` and `Restore`. Private guards `EnsureNotArchived` and `EnsureArchived` enforce state transitions. The implementation uses `MemberNotNull` annotations on methods that initialize the required text properties.

Domain rules:
- Invalid name, description or category raises `DomainValidationException` (derived from `ArgumentException`) with the relevant parameter name.
- `UpdateDetails` validates all three values before assigning any field.
- Archived projects and their work items are read-only until restoration.
- Archiving an already archived project or restoring an active project raises `InvalidOperationException`.
- Restoring a project enables editing again.
- Permanent deletion requires an archived project and removes its work items through the database foreign key.
- Technology/platform tags may be added later; not part of the current slice.

### WorkItem entity

`Foundry.Domain.Models.WorkItem` represents either a `Task` or a `Bug` and belongs to one project. Its title is required and limited to 255 characters. Description and completion criteria are optional. Type can be changed while preserving the description. New items start at `Open` with `Medium` priority by default. The shared states are `Open`, `InProgress`, and `Done`. The priorities are `High`, `Medium`, and `Low`. Transitions between the three states are allowed in either direction.

## 4. Application layer

### Established design (ADR-003)

- Dedicated use case classes organized by feature and operation.
- Constructor injection; native .NET DI configured in Api.
- Explicit request/response contracts when useful; simple DTOs use positional records.
- Manual mapping; no mapping library.
- Domain entities enforce domain invariants; Application validates its own inputs and guards null dependencies/requests.
- Persistence interfaces reside in Application and are implemented in Infrastructure.
- Repository writes persist before completing; no explicit Unit of Work at this stage.
- Repository reads return domain entities; use cases map them to DTOs.
- Async I/O and cancellation token propagation.
- Exceptions propagate unless a use case needs to handle them; HTTP translation belongs in Api.
- Materialized collections use `IReadOnlyList<T>`. A work item list returns an empty collection for an existing project with no matching items and null for a missing project.

### Current feature structure

```text
Foundry.Application/
├── Abstractions/Persistence/
│   ├── IProjectRepository.cs
│   └── IWorkItemRepository.cs
├── Exceptions/
├── Projects/
│   ├── ArchiveState/
│   ├── CreateProject/
│   ├── DeleteProject/
│   ├── Dtos/
│   ├── Filters/
│   ├── GetProjectById/
│   ├── GetProjects/
│   └── UpdateProject/
└── WorkItems/
    ├── CreateWorkItemUseCase.cs
    ├── DeleteWorkItemUseCase.cs
    ├── GetWorkItemUseCase.cs
    ├── GetWorkItemsUseCase.cs
    ├── UpdateWorkItemUseCase.cs
    ├── WorkItemDto.cs
    ├── WorkItemRequests.cs
    └── WorkItemWriteStatus.cs
```

### Persistence contract

`IProjectRepository` exposes the following operations.

```csharp
Task AddAsync(Project project, CancellationToken cancellationToken = default);
Task<IReadOnlyList<Project>> GetProjectsAsync(
    ProjectStatusFilter statusFilter,
    CancellationToken cancellationToken = default);
Task<Project?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
Task<bool> TryUpdateActiveAsync(Project project, CancellationToken cancellationToken = default);
Task<bool> TrySaveArchiveStateAsync(Project project, CancellationToken cancellationToken = default);
Task<bool> TryDeleteArchivedAsync(int id, CancellationToken cancellationToken = default);
```

`AddAsync` means actual successful persistence, not just attaching an entity to the EF Core change tracker. Upon successful completion, the generated identifier is available on the supplied instance. The repository does not construct the domain entity.

`IWorkItemRepository` scopes reads and writes by project. The five work item use cases validate inputs, coordinate persistence, and report missing records or archived-project conflicts to the API.

### CreateProjectUseCase

- Input: `CreateProjectRequest(string Name, string Description, ProjectCategory Category)`.
- Dependency: `IProjectRepository`.
- Guards: null repository in constructor and null request in execution (`ArgumentNullException`).
- Flow: construct `Project`, await `AddAsync` with the cancellation token, map the persisted entity to `CreateProjectResponse`.
- Response: Id, Name, Description, Category, IsArchived.
- Domain validation is not duplicated in the use case.

### GetProjectsUseCase

- Dependency: `IProjectRepository`; null dependency guarded.
- Input: `ProjectStatusFilter` and cancellation token. The use case requires an explicit filter; HTTP defaults are handled by Api.
- Filter enum in Application, not Domain: `All = 0`, `Active = 1`, `Archived = 2`.
- Reject undefined enum values with `ApplicationValidationException` (derived from `ArgumentException`) and parameter name `statusFilter` before invoking the repository.
- Forward filter and cancellation token to `GetProjectsAsync`.
- Map results with LINQ to a materialized `IReadOnlyList<ProjectDto>`.
- `ProjectDto` includes Id, Name, Description, Category and IsArchived.
- One parameterized use case supports all three retrieval variations, avoiding duplicated orchestration.
- Application defines what to retrieve; Infrastructure applies filtering in the database query, not in application memory.
- Actual filtering and generated IDs have been verified with persistence integration tests.
- No pagination, sorting contract, or additional search criteria have been established yet.

### GetProjectByIdUseCase

- Validates a positive `int` ID, forwards the ID and cancellation token to `GetByIdAsync`, and maps the result to the existing `ProjectDto`.
- Returns null for a missing project. Infrastructure reads both archive states by primary key with `AsNoTracking()`.

### UpdateProjectUseCase

- Loads a project by positive ID, applies `UpdateDetails` and passes the validated project to `TryUpdateActiveAsync`.
- Returns an updated project, a missing-project result or an archived-project result. If the conditional write affects no row, it rechecks whether the project exists.

### ArchiveProjectUseCase and RestoreProjectUseCase

- Validate the ID and call the corresponding domain transition. A successful conditional write changes only `IsArchived`. Missing projects and invalid transitions have distinct results.

### DeleteProjectUseCase

- Validates the ID and attempts conditional deletion. If no row is deleted, it looks up the ID to distinguish a missing project from a conflict.

## 5. Infrastructure layer

### Established design (ADR-004, approved 2026-11-28)

- EF Core with the SQL Server provider; persistence-specific configuration stays outside Domain and Application.
- `FoundryDbContext` derives from `IdentityDbContext<IdentityUser>` and maps projects, work items, Identity records, and owner sessions.
- `ProjectConfiguration` uses the Fluent API: identity primary key, required Name (maximum 255), required Description (no additional maximum), required Category and IsArchived. Category is stored as an integer.
- `ProjectRepository` implements `IProjectRepository`; constructor guards a null context.
- `AddAsync` adds the entity and awaits `SaveChangesAsync(cancellationToken)` before returning. SQL Server generates the ID.
- `GetProjectsAsync` uses `AsNoTracking`, applies All/Active/Archived filtering in SQL, throws `ArgumentOutOfRangeException` for unsupported filters, and materializes with `ToListAsync(cancellationToken)`.
- `TryUpdateActiveAsync` uses one `ExecuteUpdateAsync` call to replace the three editable fields for the matching active row and reports whether it was updated.
- `TrySaveArchiveStateAsync` uses one `ExecuteUpdateAsync` call to change only `IsArchived` for the matching project in the required starting state. The existing schema supports both transitions.
- `TryDeleteArchivedAsync` uses one `ExecuteDeleteAsync` call restricted to the matching ID with `IsArchived` set. SQL Server cascades the delete to related work items.
- `WorkItemRepository` scopes reads and writes by project. It reads the parent state in a SQL Server repeatable-read transaction and holds the shared parent lock through each work item write. Archiving, restoration, and project deletion need an exclusive lock on the same row.
- No sorting guarantee, pagination, generic repository or explicit Unit of Work.
- Api is the composition root for `AddDbContext`, the SQL Server provider, scoped repositories, and use cases. Project and work item controllers delegate to Application use cases. The owner authentication service uses ASP.NET Core Identity and Infrastructure's `OwnerSessionStore`, as recorded in [ADR-001](decisions/001-solution-structure.md#dependency-direction) and [ADR-007](decisions/007-owner-authentication.md).

```text
Foundry.Infrastructure/
├── Identity/
│   ├── OwnerSession.cs
│   └── OwnerSessionStore.cs
└── Persistence/
    ├── FoundryDbContext.cs
    ├── Configurations/
    │   ├── ProjectConfiguration.cs
    │   └── WorkItemConfiguration.cs
    ├── Migrations/
    └── Repositories/
        ├── ProjectRepository.cs
        └── WorkItemRepository.cs
```

### Local database and migrations

- Local SQL Server 2022 runs in Docker; dedicated development database, separate from test databases.
- Connection string key: `ConnectionStrings:FoundryDatabase`, configured through User Secrets in `Foundry.Api`. Do not commit credentials.
- SQL Server provider and EF Core Tools version 10.0.15; Tools installed in Api for migration tooling.
- Initial migration `20261126214859_InitialCreate` generated and applied; schema inspected by the developer. Projects contains int identity Id, nvarchar(255) Name, nvarchar(max) Description, int Category, bit IsArchived; non-null columns and primary key.
- Migration `20261208153839_AddWorkItems` creates the work item table with an indexed project foreign key and cascade deletion. Apply the migration explicitly before using the work item endpoints.
- Migrations and model snapshot live in Infrastructure and are version-controlled. Explicit migration execution; no automatic migration on API startup at this stage.
- Developer prefers Visual Studio Package Manager Console. From the solution, use:

```powershell
Update-Database -Project Foundry.Infrastructure -StartupProject Foundry.Api -Args '--environment Development'
```

Migration `20261208181903_AddOwnerAuthentication` adds the Identity and owner session tables. Apply outstanding migrations explicitly before provisioning the owner. Hosted configuration and deployment verification are pending.

### Persistence integration testing

- `Foundry.IntegrationTests` uses xUnit v2 and `Testcontainers.MsSql`; Docker must be running.
- `Fixtures/SqlServerFixture.cs` implements `IAsyncLifetime`; one container per test class, image `mcr.microsoft.com/mssql/server:2022-CU14-ubuntu-22.04`.
- Fixture starts and disposes its container; exposes `ConnectionString`, `GetConnectionString(string databaseName)` and `CreateDbContext(string databaseName)` using `SqlConnectionStringBuilder.InitialCatalog` and typed EF options.
- `Persistence/ProjectRepositoryTests` implements `IClassFixture<SqlServerFixture>, IAsyncLifetime`; each test uses a unique `FoundryTest_{Guid.NewGuid():N}` database, applies migrations in `InitializeAsync`, and deletes its database in `DisposeAsync`.
- xUnit manages both lifecycles. Never manually call the fixture's initialization/disposal from the test class. Destructive cleanup must stay confined to dedicated test databases.
- Write tests verify generated ID and persistence using separate read/write contexts, without calling `SaveChangesAsync` after repository writes. Read tests seed directly through the context, then verify repository results by count, identity and archive state independently of ordering.
- Repository tests cover connectivity, identity, persistence, listing, lookup, a conditional edit rejected after archiving, and a stale archive-state write rejected after a concurrent change. HTTP integration tests cover permanent deletion, including concurrent deletion and restoration.

## 6. API layer (ADR-005)

- `ProjectsController` uses `[ApiController]`, route `api/projects`, dedicated Application use cases and manual mappings.
- POST `/api/projects`: required name (maximum 255), description and category. After persistence, returns 201 and the API `ProjectDto`, with `Location` pointing to the detail endpoint.
- GET `/api/projects`: optional `status` (All/Active/Archived, case-insensitive). Default All only when absent; empty, whitespace, numeric, unknown and comma-separated values return 400. Returns array, including empty array; no ordering guarantee.
- GET `/api/projects/{id}`: returns the same API `ProjectDto` for an active or archived project. MVC validates the route ID as a positive `int` and returns 400 with `ValidationProblemDetails` for invalid IDs. A valid ID without a match returns 404 with `ProblemDetails`.
- PUT `/api/projects/{id}` requires name, description and a textual category. It returns the saved project with 200, validation details with 400, or Problem Details with 404 for a missing project and 409 for an archived project. Domain validates the full edit before assigning fields. A single conditional SQL update persists the edit while the project is active.
- POST `/api/projects/{id}/archive` and POST `/api/projects/{id}/restore` take no body. A successful transition returns 204. Invalid IDs return 400, missing projects return 404, and invalid transitions return 409.
- DELETE `/api/projects/{id}` takes no body. An archived project is permanently deleted with 204. Invalid IDs return 400, missing projects return 404 and active projects return 409.
- `WorkItemsController` delegates the five project-scoped operations to dedicated Application use cases. See [ADR-005](decisions/005-rest-api-design-and-error-handling.md#project-work-items) for requests, filters, and error responses.
- The fallback authorization policy protects private project and work item endpoints with owner bearer sessions. `POST /api/auth/login` is anonymous and rate limited. `POST /api/auth/logout` requires a valid session and revokes it. See [ADR-007](decisions/007-owner-authentication.md).
- API DTOs separate from Application DTOs. `CreateProjectRequestDto` uses nullable properties with required annotations; shared `ProjectDto` contains Id, Name, Description, Category, IsArchived. JSON camelCase; textual enum names; numeric JSON enum values rejected.
- Configure both MVC JSON and HTTP JSON options with `JsonStringEnumConverter(allowIntegerValues: false)`; latter corrected the OpenAPI enum schema.
- `GlobalExceptionHandler` translates only `DomainValidationException` and `ApplicationValidationException` to 400 ValidationProblemDetails (`Validation failed`, parameter name or empty key). MVC input validation and invalid query filters also return validation details. Generic exceptions fall back to 500 ProblemDetails; no sensitive internal details in Production.
- Api composition root resolves the connection string within the AddDbContext options callback. Repository/use cases remain scoped. Native OpenAPI exposed in Development; no custom transformers.
- Known OpenAPI limitations: status values/default, request nullability, error media types and numeric output schemas. Revisit before generated clients.

### HTTP integration tests

- `FoundryWebApplicationFactory` overrides `ConnectionStrings:FoundryDatabase`; `Program` is public partial for WebApplicationFactory.
- `ProjectsControllerTests` reuses the SQL Server fixture, one unique migrated database and host/client per test; dispose host/client before database deletion. Independent persistence checks and direct EF seeding for GET.
- `ExceptionHandlingTests` replaces the repository with Moq via ConfigureTestServices and WithWebHostBuilder in Production. Valid POST triggers controlled exceptions; asserts error response and repository invocation. No database required.

## 7. Tests and verification

### GitHub Pages preparation

- The client passed all 45 Angular tests, and the production bundle built with the `/foundry/` base href.
- Local Chromium opened the demo and an individual demo bookmark, created a fictional project, and restored the original data on reload. The local server received no API requests. The bundle offered the demo without an owner sign-in form on a hostname that requires an explicit API origin. GitHub Actions completed the build and uploaded the artifact on the initial PR workflow. The deployment from `main` remains unverified. See the [development log](development-log.md#2026-12-13--github-pages-demo-preparation).

### Interactive demo verification

- The production client build with the `/foundry/` base href succeeded. All 44 Angular tests and 185 backend tests passed, including 104 SQL Server integration tests.
- Headless Chromium exercised the demo at 360 px with the API stopped. It recorded zero API requests during the flow and confirmed that reloading restored the initial data. See the [development log](development-log.md#2026-12-09--interactive-browser-demo).

### Owner authentication verification

- The final authentication increment passed 185 backend tests and 41 Angular tests, and the production client build succeeded. Local Chrome verification used the built client, the real API, and disposable SQL Server. See the [development log](development-log.md#2026-12-08--local-owner-authentication).

### Work item verification

- The backend suite passed 175 tests, including 94 SQL Server integration tests. The Angular build and all 38 tests passed. Headless Chrome verified the flow with the API and disposable SQL Server. See the [development log](development-log.md#2026-12-08--project-work-items).

### Permanent project deletion verification

- The .NET build succeeded with zero warnings and errors. All 161 backend tests passed, including 87 SQL Server integration tests.
- The Angular production build succeeded and all 35 Angular tests passed. See the [development log](development-log.md#2026-12-06--permanent-project-deletion) for commands and acceptance checks.

### Project archiving and restoration verification

- The .NET build succeeded with zero warnings and errors. All 151 backend tests passed, including 81 SQL Server integration tests.
- The Angular production build succeeded and all 31 Angular tests passed. See the [development log](development-log.md#2026-12-01--project-archiving-and-restoration) for commands and acceptance checks.
- Headless Chrome verified the transitions, conflict refresh and keyboard cancellation through the Angular proxy and a disposable SQL Server database. The live OpenAPI document includes both operations and their expected responses.

### Active project editing verification

- The isolated .NET build succeeded with zero warnings and errors, and all 135 backend tests passed, including 71 SQL Server integration tests. The Angular production build and all 27 frontend tests passed.
- Headless Chrome verified editing through the development proxy and disposable SQL Server, including persistence after reload, cancellation and archived detail after a conflict. Separate GETs confirmed that rejected updates preserved all fields. Chrome also measured matching edges for the grid, detail heading and detail panel at 1024, 1280 and 1600 px. The live OpenAPI document includes the PUT operation and its response statuses.
- Commands and acceptance checks are recorded in the [development log](development-log.md#2026-11-30--active-project-editing).

### Project details verification

- `dotnet build Foundry.slnx --artifacts-path artifacts/project-details` succeeded with zero warnings and errors. The separate output directory avoided assemblies locked by an already running Foundry API.
- `dotnet test Foundry.slnx --artifacts-path artifacts/project-details` passed 110 tests, including 57 integration tests with Docker and SQL Server.
- `npm run build` succeeded and `npm test -- --watch=false` passed 22 tests using Node 26.0.0 and npm 11.12.1 from nvm.
- Headless Chrome used the Angular development proxy and a disposable SQL Server database with the existing migrations applied. It verified active and archived details, direct navigation, reload, keyboard navigation back to `All`, invalid and missing IDs, and layout at 360 px in light and dark themes. The [development log](development-log.md#2026-11-29--read-only-project-details) records the smoke test results.

### Create/list baseline

| Suite | Cases |
|---|---:|
| ProjectTests | 32 |
| CreateProjectUseCaseTests | 8 |
| GetProjectsUseCaseTests | 9 |
| ProjectRepositoryTests | 8 |
| ProjectsControllerTests | 33 |
| ExceptionHandlingTests | 8 |
| **Total** | **98** |

All 98 tests were reported passing by the developer; integration tests took approximately 34 seconds. Aggregated fresh Cobertura reports exclude generated OpenAPI source under `obj` and retain EF migrations.

| Layer | Lines covered | Branches covered |
|---|---:|---:|
| Domain | 60/60 | 12/12 |
| Application | 57/57 | 2/2 |
| Infrastructure | 123/127 | 5/6 |
| Api | 112/112 | 13/14 |
| **Total** | **352/356 (98.88%)** | **32/34 (94.12%)** |

Uncovered: connection string guard, repository constructor null guard, initial migration Down method. No coverage-only tests required. ProjectsController and GlobalExceptionHandler each have full measured line and branch coverage. The assistant inspected reports and aggregated metrics, but did not execute the tests.

Test conventions:
- Arrange–Act–Assert; descriptive method names in English.
- Use `[Theory]` for meaningful input variations.
- Moq `Setup`, `Verify`, `It.IsAny`, `It.Is`, `ThrowsAsync`, `Callback`, and `VerifyNoOtherCalls` where appropriate.
- Verify exception identity with `Assert.Same` where propagation is the contract.
- Constructor guard tests are synchronous.
- Reflection is currently used in tests to simulate database-generated IDs without changing the private domain setter; this does not validate real EF behavior.
- Keep tests focused on behavior rather than chasing coverage percentages.

Run from the repository root:

```bash
dotnet test --collect:"XPlat Code Coverage" --settings coverage.runsettings
```

The root `coverage.runsettings` excludes `**/obj/**`. Coverlet reports are per test project. If ReportGenerator is installed, remove stale reports before a fresh run and aggregate with:

```bash
reportgenerator "-reports:tests/**/coverage.cobertura.xml" "-targetdir:CoverageReport" "-reporttypes:Html"
```

## 8. Git and documentation workflow

- GitHub Flow: short-lived feature branches from `main`; no direct pushes to `main`.
- Use pull requests and merge commits to preserve meaningful history.
- Conventional Commits for ordinary commits and PR titles, e.g. `feat(application): implement project creation and retrieval use cases`.
- The [PR template](../.github/pull-request-template.md) includes Summary, Changes, Design decisions, Testing, Out of scope / Known limitations, and References.
- Merge message style: `Merge PR #<number>: <short description>`; extended description summarizes the change and references relevant ADRs.
- All repository documentation, source code identifiers, comments, commits and PRs are in English.
- Update `docs/development-log.md`, `docs/roadmap.md` and relevant ADRs at meaningful increments. Do not create an ADR for every small implementation detail.

Merged milestones include the initial project vertical slice (PR #5), project details (PR #6), active editing (PR #7), archiving and restoration (PR #8), permanent deletion (PR #9), project-scoped work items (PR #10), owner authentication (PR #11), and the original interactive demo (PR #12). Repository-wide agent instructions are maintained in `AGENTS.md`.

## 9. Angular project vertical slice

The accepted client decisions are recorded in [ADR-006](decisions/006-angular-client-architecture-and-theming.md).

The root Angular route renders the standalone Projects page. The feature owns typed API contracts, an `HttpClient` service, list state and the shared project dialog. A `switchMap` pipeline cancels superseded GETs. A successful POST refreshes the current filter and switches `Archived` to `Active` so the new project can be seen. Creation confirmation and list errors have separate UI states.

Each project card links to the hash route `#/projects/:id` and previews up to three lines of the project description. The detail page displays the complete description and uses the same status badge as the list. It reads the route ID and validates it before calling `ProjectsApi`. It renders loading, invalid ID, missing project and general error states. A general error can be retried for the current ID and a route ID change cancels a pending request. The **← Projects** link opens the root list with its default `All` filter.

Active project details offer **Edit project**. The dialog shares the creation form and preloads the three editable fields. A successful save replaces the detail with the PUT response. Cancel discards the draft. If a save reports that the project is missing or archived, closing the dialog refreshes the detail.

Active details offer **Archive project** with confirmation. Archived details offer **Restore project** directly. The detail refreshes after a successful transition or a conflict and displays the actions appropriate to the persisted status.

Archived details offer **Delete permanently** with a native confirmation dialog. Success returns to the `All` list and announces the deletion. A missing project or a conflict refreshes the detail.

For local development, Angular proxies `/api/**` to the API HTTP profile at `http://localhost:5204`. The dialog uses native `<dialog>` and typed Reactive Forms. The client uses local light and dark palettes adapted from the portfolio. The header offers a theme toggle on sign-in, demo, and owner pages. Foundry follows the system preference until the user chooses a theme, and shares the saved choice with the portfolio when both are served from the same origin. See [ADR-006](decisions/006-angular-client-architecture-and-theming.md#ui-and-portfolio-theme).
The list and detail use the same application container, which caps the content width at 70 rem.

The project detail renders `ProjectWorkItems`, with a shared form, an archived read-only view, and deletion confirmation. The private workspace sends status and priority filters to the API. Both the private workspace and demo apply the **Type** filter to the loaded results in the shared component, without an extra request. Beside **Reset filters**, the work item count shows the matching items out of the project total. When status or priority is selected, the component also loads the unfiltered collection to get the total. **Reset filters** clears all three selections. The form labels the shared description field **Steps to reproduce** for bugs.

The owner workspace starts at an Angular sign-in page and protects project routes. The API validates its SQL-backed owner session on every protected request. The interactive `owner set-password` command lets the owner choose or change the username, provisions or recovers the same account, and invalidates earlier sessions after a reset. See [ADR-007](decisions/007-owner-authentication.md) and the [local setup](../README.md#local-development).

The interactive demo reuses the list, project details, dialogs, and work item screens under `/#/demo`. Route-scoped providers supply the same client operations from a fictional dataset in browser memory. The list and detail share changes during navigation. A page refresh restores the initial records. The landing page links to the demo and offers owner sign-in when the API is configured or the client is running on a supported loopback hostname. See the [client README](../src/Foundry.Client/README.md#github-pages) for build configuration.

## 10. Collaboration and learning preferences

The developer is moving from primarily manual implementation to a hybrid AI-assisted workflow, including Codex working directly with the repository. The developer retains ownership of requirements, architectural decisions, review and acceptance. The agent may implement scoped components, services, models, tests and documentation when requested.

Follow `AGENTS.md` for repository-wide agent instructions and the Plan → Build → Code Review → Verify workflow. Discuss architecture before substantial implementation; do not introduce dependencies or expand scope without agreement. Explain unfamiliar concepts and distinguish actual execution from static review. Use Italian in conversation and English for repository artifacts.

The developer has professional experience with .NET and Angular and wants to understand and maintain the resulting code. Avoid overengineering and unnecessary teaching of familiar concepts.

## 11. Resuming in a new conversation or Codex session

Suggested opening message:

> Read `AGENTS.md`, this development context, the roadmap, the development log and the relevant ADRs. Read the release plan and implementation plan for the current slice. Consult the agent workspace and ranking specifications as applicable. Inspect Git status and relevant implementation. Use the development log for recorded verification results. Agree on the next project increment before implementation.

At the next meaningful milestone, update this checkpoint with confirmed implementation, verification results, decisions, open issues and the next concrete task. Keep it a reusable handoff rather than a transcript.
