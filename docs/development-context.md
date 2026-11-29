# Foundry — Development Context

**Checkpoint:** 2026-11-29  
**Milestone:** Initial Domain, Application, Infrastructure and REST API implemented and verified locally; API PR merged into main and feature branch deleted (developer confirmed).  
**Next phase:** Angular create/list vertical slice with AI-assisted development.

## Purpose of this document

This is a handoff checkpoint for continuing Foundry development in a new conversation or with another AI assistant. It summarizes the current state, established decisions, working conventions and next steps. It is not a replacement for the source code, ADRs, roadmap or development log. If this document conflicts with the repository, inspect the current implementation and accepted ADRs before proceeding.

## 1. Project overview

Foundry is a personal full-stack application for managing software projects, ideas, backlog items, bugs, notes, roadmaps and technical decisions. It originated from a prototype called Officina Progetti.

Goals:
- Build a genuinely useful tool for managing personal software projects.
- Learn and practice software architecture, automated testing and deployment.
- Produce a maintainable portfolio project.
- Support a private owner account and, eventually, a public read-only demo with separate fictional data. Public registration is not planned.

The immediate objective is a small end-to-end vertical slice supporting project creation and retrieval. Other project management operations and domain entities are deferred.

## 2. Technology and architecture

| Area | Current decision or direction |
|---|---|
| Backend | C#, .NET 10, ASP.NET Core Web API |
| Frontend | Angular |
| Persistence | Entity Framework Core 10.0.15, SQL Server; Azure SQL hosting candidate |
| Testing | xUnit; Moq for unit tests and HTTP fault injection; SQL Server Testcontainers; WebApplicationFactory for HTTP integration tests |
| Architecture | Lightweight Clean Architecture, single deployable backend |
| Source control | Git and GitHub, single repository |
| Frontend hosting | GitHub Pages (planned) |
| Backend hosting | Azure Container Apps Consumption (candidate, not finalized) |
| Database hosting | Azure SQL Database free tier (candidate, not finalized) |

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
│   │   └── 005-rest-api-design-and-error-handling.md
│   ├── development-context.md
│   ├── development-log.md
│   └── roadmap.md
├── .github/
│   └── pull_request_template.md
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

The constructor receives name, description and category. Properties use private setters. Public behavior includes `SetName`, `SetDescription`, `SetCategory`, `Archive` and `Restore`. Private guards `EnsureNotArchived` and `EnsureArchived` enforce state transitions. The implementation uses `MemberNotNull` annotations on relevant setters to satisfy nullable analysis.

Domain rules:
- Invalid name, description or category raises `DomainValidationException` (derived from `ArgumentException`) with the relevant parameter name.
- Archived projects cannot be edited. Associated activities must eventually also be read-only until restoration.
- Archiving an already archived project or restoring an active project raises `InvalidOperationException`.
- Restoring a project enables editing again.
- Permanent deletion is conceptually distinct from archiving and should remove associated data; it is not implemented.
- Technology/platform tags may be added later; not part of the current slice.

Future backlog entities (tasks, bugs, notes, feature evaluations) are not finalized. A unified Issue model for tasks and bugs was discussed, but no decision or implementation should be assumed.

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
- Materialized collection results use `IReadOnlyList<T>`; no results means an empty collection, not null.

### Current feature structure

```text
Foundry.Application/
├── Abstractions/Persistence/IProjectRepository.cs
└── Projects/
    ├── CreateProject/
    │   ├── CreateProjectRequest.cs
    │   ├── CreateProjectResponse.cs
    │   └── CreateProjectUseCase.cs
    ├── GetProjects/GetProjectsUseCase.cs
    ├── Dtos/ProjectDto.cs
    └── Filters/ProjectStatusFilter.cs
```

### Persistence contract

The agreed interface has these operations (verify exact signatures against the merged source):

```csharp
Task AddAsync(Project project, CancellationToken cancellationToken = default);
Task<IReadOnlyList<Project>> GetProjectsAsync(
    ProjectStatusFilter statusFilter,
    CancellationToken cancellationToken = default);
```

`AddAsync` means actual successful persistence, not just attaching an entity to the EF Core change tracker. Upon successful completion, the generated identifier is available on the supplied instance. The repository does not construct the domain entity.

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

## 5. Infrastructure layer

### Established design (ADR-004, approved 2026-11-28)

- EF Core with the SQL Server provider; persistence-specific configuration stays outside Domain and Application.
- `FoundryDbContext` exposes `DbSet<Project> Projects` and applies `ProjectConfiguration` in `OnModelCreating`.
- `ProjectConfiguration` uses the Fluent API: identity primary key, required Name (maximum 255), required Description (no additional maximum), required Category and IsArchived. Category is stored as an integer.
- `ProjectRepository` implements `IProjectRepository`; constructor guards a null context.
- `AddAsync` adds the entity and awaits `SaveChangesAsync(cancellationToken)` before returning. SQL Server generates the ID.
- `GetProjectsAsync` uses `AsNoTracking`, applies All/Active/Archived filtering in SQL, throws `ArgumentOutOfRangeException` for unsupported filters, and materializes with `ToListAsync(cancellationToken)`.
- No sorting guarantee, pagination, generic repository or explicit Unit of Work.
- Api is the composition root: `AddDbContext` with `UseSqlServer`, scoped repository and use cases. Controllers must depend on Application rather than access the database directly.

```text
Foundry.Infrastructure/
└── Persistence/
    ├── FoundryDbContext.cs
    ├── Configurations/ProjectConfiguration.cs
    ├── Repositories/ProjectRepository.cs
    └── Migrations/
```

### Local database and migrations

- Local SQL Server 2022 runs in Docker; dedicated development database, separate from test databases.
- Connection string key: `ConnectionStrings:FoundryDatabase`, configured through User Secrets in `Foundry.Api`. Do not commit credentials.
- SQL Server provider and EF Core Tools version 10.0.15; Tools installed in Api for migration tooling.
- Initial migration `20261126214859_InitialCreate` generated and applied; schema inspected by the developer. Projects contains int identity Id, nvarchar(255) Name, nvarchar(max) Description, int Category, bit IsArchived; non-null columns and primary key.
- Migrations and model snapshot live in Infrastructure and are version-controlled. Explicit migration execution; no automatic migration on API startup at this stage.
- Developer prefers Visual Studio Package Manager Console. From the solution, use:

```powershell
Add-Migration InitialCreate -Project Foundry.Infrastructure -StartupProject Foundry.Api -OutputDir Persistence/Migrations -Args '--environment Development'
Update-Database -Project Foundry.Infrastructure -StartupProject Foundry.Api -Args '--environment Development'
```

The initial migration already exists; the first command is historical, not an instruction to recreate it. Production hosting, secrets and migration deployment remain open.

### Persistence integration testing

- `Foundry.IntegrationTests` uses xUnit v2 and `Testcontainers.MsSql`; Docker must be running.
- `Fixtures/SqlServerFixture.cs` implements `IAsyncLifetime`; one container per test class, image `mcr.microsoft.com/mssql/server:2022-CU14-ubuntu-22.04`.
- Fixture starts and disposes its container; exposes `ConnectionString`, `GetConnectionString(string databaseName)` and `CreateDbContext(string databaseName)` using `SqlConnectionStringBuilder.InitialCatalog` and typed EF options.
- `Persistence/ProjectRepositoryTests` implements `IClassFixture<SqlServerFixture>, IAsyncLifetime`; each test uses a unique `FoundryTest_{Guid.NewGuid():N}` database, applies migrations in `InitializeAsync`, and deletes its database in `DisposeAsync`.
- xUnit manages both lifecycles. Never manually call the fixture's initialization/disposal from the test class. Destructive cleanup must stay confined to dedicated test databases.
- Write tests verify generated ID and persistence using separate read/write contexts, without calling `SaveChangesAsync` after repository writes. Read tests seed directly through the context, then verify repository results by count, identity and archive state independently of ordering.
- Eight cases: connectivity, generated ID, persistence, All/Active/Archived (three Theory cases), empty result, invalid filter (including parameter name).

## 6. API layer (ADR-005)

- `ProjectsController` uses `[ApiController]`, route `api/projects`, dedicated Application use cases and manual mappings.
- POST `/api/projects`: required name (maximum 255), description, category; returns 201 and API `ProjectDto` after persistence. Location deferred until get-by-ID exists.
- GET `/api/projects`: optional `status` (All/Active/Archived, case-insensitive). Default All only when absent; empty, whitespace, numeric, unknown and comma-separated values return 400. Returns array, including empty array; no ordering guarantee.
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
- PR template sections: Summary, Changes, Design Decisions, Testing, Out of Scope.
- Merge message style: `Merge PR #<number>: <short description>`; extended description summarizes the change and references relevant ADRs.
- All repository documentation, source code identifiers, comments, commits and PRs are in English.
- Update `docs/development-log.md`, `docs/roadmap.md` and relevant ADRs at meaningful increments. Do not create an ADR for every small implementation detail.

Completed and merged PRs: initial Project Domain, Application use cases, Infrastructure, and REST API. The developer confirmed the API merge and feature branch deletion on 2026-11-29. Verify the local checkout before starting new work. Earlier documents may still describe the API merge as pending; that status is superseded by this checkpoint. Repository-wide coding-agent instructions are maintained in `AGENTS.md`.

## 9. Next phase — Angular vertical slice

Synchronize local main and create a new feature branch (suggested name `feature/project-client`). Verify the working tree and actual repository state before proceeding. The API PR is already merged.

The immediate goal is to create and list projects through the Angular UI using the established HTTP contract. Inspect the existing Angular scaffolding and dependencies before selecting implementation details. Start with a minimal layout and HTTP integration; support project creation, listing and status filtering, including loading, error and empty states, a responsive layout, and focused automated frontend tests. Verify browser-to-API connectivity and persistence after reload. Determine local CORS or development proxy configuration as needed; do not treat it as authorization.

Frontend architecture, state management, styling and routing details are not yet decided. Remaining project operations, tasks/bugs, authentication, demo isolation and deployment follow the roadmap. Do not expose private data or write operations publicly without server-side authorization.

## 10. Collaboration and learning preferences

The developer is moving from primarily manual implementation to a hybrid AI-assisted workflow, including Codex working directly with the repository. The developer retains ownership of requirements, architectural decisions, review and acceptance. The agent may implement scoped components, services, models, tests and documentation when requested.

Follow `AGENTS.md` for repository-wide agent instructions and the Plan → Build → Code Review → Verify workflow. Discuss architecture before substantial implementation; do not introduce dependencies or expand scope without agreement. Explain unfamiliar concepts and distinguish actual execution from static review. Use Italian in conversation and English for repository artifacts.

The developer has professional experience with .NET and Angular and wants to understand and maintain the resulting code. Avoid overengineering and unnecessary teaching of familiar concepts.

## 11. Resuming in a new conversation or Codex session

Suggested opening message:

> Read AGENTS.md, docs/development-context.md, docs/roadmap.md and the relevant ADRs. The initial backend create/list API is merged into main, and its feature branch was deleted. The locally reported baseline is 98 passing tests and aggregate coverage of 98.88% line / 94.12% branch. Inspect the current Git status and Angular scaffold in src/Foundry.Client, including dependencies and workspace configuration. Propose a minimal plan for project listing, creation, status filtering, responsive layout, loading/error/empty states, HTTP integration and frontend tests. Explain architectural trade-offs and identify any backend configuration changes required. Do not edit files until we agree on the initial design. After approval, implement in small reviewable increments and verify actual results.

At the next meaningful milestone, update this checkpoint with confirmed implementation, verification results, decisions, open issues and the next concrete task. Keep it a reusable handoff rather than a transcript.
