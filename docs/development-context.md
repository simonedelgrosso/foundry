# Foundry — Development Context

**Checkpoint:** 2026-11-26  
**Milestone:** Initial Domain and Application layers completed; Application pull request merged into `main`.  
**Next phase:** Infrastructure and EF Core.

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
| Persistence | Entity Framework Core, SQL Server / Azure SQL |
| Testing | xUnit; Moq for Application unit tests |
| Architecture | Lightweight Clean Architecture, single deployable backend |
| Source control | Git and GitHub, single repository |
| Frontend hosting | GitHub Pages (planned) |
| Backend hosting | Azure Container Apps Consumption (candidate, not finalized) |
| Database hosting | Azure SQL Database free tier (candidate, not finalized) |

Use personal cloud resources rather than employer-provided credits for production hosting. Hosting costs and configuration remain to be evaluated.

### Solution structure

```text
foundry/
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
│   │   └── 003-application-layer-design.md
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
- Invalid name, description or category raises `ArgumentException` with the relevant parameter name.
- Archived projects cannot be edited. Associated activities must eventually also be read-only until restoration.
- Archiving an already archived project or restoring an active project raises `InvalidOperationException`.
- Restoring a project enables editing again.
- Permanent deletion is conceptually distinct from archiving and should remove associated data; it is not implemented.
- Technology/platform tags may be added later; not part of the current slice.

Future backlog entities (tasks, bugs, notes, feature evaluations) are not finalized. A unified Issue model for tasks and bugs was discussed, but no decision or implementation should be assumed.

## 4. Application layer

### Established design (ADR-003)

- Dedicated use case classes organized by feature and operation.
- Constructor injection; native .NET DI planned for composition.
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
- Input: `ProjectStatusFilter` and cancellation token. Whether the final signature has a default filter was not explicitly confirmed in conversation; inspect source.
- Filter enum in Application, not Domain: `All = 0`, `Active = 1`, `Archived = 2`.
- Reject undefined enum values with `ArgumentException` and parameter name `statusFilter` before invoking the repository.
- Forward filter and cancellation token to `GetProjectsAsync`.
- Map results with LINQ to a materialized `IReadOnlyList<ProjectDto>`.
- `ProjectDto` includes Id, Name, Description, Category and IsArchived.
- One parameterized use case supports all three retrieval variations, avoiding duplicated orchestration.
- Application defines what to retrieve; Infrastructure applies filtering in the database query, not in application memory.
- Actual filtering and generated IDs must be verified with persistence integration tests.
- No pagination, sorting contract, or additional search criteria have been established yet.

## 5. Tests and verification

| Test suite | Cases implemented | Scope |
|---|---:|---|
| ProjectTests | 32 | Domain invariants, boundary values, mutations, archive/restore |
| CreateProjectUseCaseTests | 8 | Response mapping, persistence interaction, invalid request, null request, null repository, exception propagation, cancellation token, generated ID mapping |
| GetProjectsUseCaseTests | 9 | Full mapping, invalid filter and no repository call, null repository, exception propagation, cancellation token, empty collection, three filter values |
| Total | 49 | Expected test count based on implemented cases |

The Domain tests and CreateProject tests were reported as passing. The latest Application coverage report was inspected and confirms:
- Application line coverage: 100% (51/51).
- Application branch coverage: 100% (2/2 measured branches).
- The same report includes partial, indirect Domain coverage: 68.51% line and 50% branch coverage. This is not the combined solution result.
- Earlier dedicated Domain report: 98.14% line coverage (53/54) and 100% branch coverage (12/12). The only missing line was the Id getter, now exercised by Application tests.

A combined report should be capable of covering that getter as well, but aggregate coverage and the latest full solution test pass count were not independently verified from a test runner result. Do not claim 49 passing tests or 100% combined coverage solely from Cobertura XML.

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
dotnet test --collect:"XPlat Code Coverage"
```

Coverlet reports are per test project. If ReportGenerator is installed, remove stale reports before a fresh run and aggregate with:

```bash
reportgenerator "-reports:tests/**/coverage.cobertura.xml" "-targetdir:CoverageReport" "-reporttypes:Html"
```

## 6. Git and documentation workflow

- GitHub Flow: short-lived feature branches from `main`; no direct pushes to `main`.
- Use pull requests and merge commits to preserve meaningful history.
- Conventional Commits for ordinary commits and PR titles, e.g. `feat(application): implement project creation and retrieval use cases`.
- PR template sections: Summary, Changes, Design Decisions, Testing, Out of Scope.
- Merge message style: `Merge PR #<number>: <short description>`; extended description summarizes the change and references relevant ADRs.
- All repository documentation, source code identifiers, comments, commits and PRs are in English.
- Update `docs/development-log.md`, `docs/roadmap.md` and relevant ADRs at meaningful increments. Do not create an ADR for every small implementation detail.

Completed PRs: Project domain model and tests; initial Application use cases and tests. The user confirmed the Application PR was merged. Local branch cleanup and current working tree status are not independently confirmed.

## 7. Next phase — Infrastructure and EF Core

Suggested branch: `feature/project-infrastructure`.

Before starting, synchronize local `main` and check the working tree:

```bash
git switch main
git pull --ff-only
git status
git switch -c feature/project-infrastructure
```

Proceed incrementally:
1. Review the existing Infrastructure project and decide EF Core package/provider configuration and dependency placement.
2. Design and implement `FoundryDbContext`.
3. Configure mapping for `Project`, including generated identity, required properties and name length. Verify EF Core materialization with the existing domain constructor and private setters rather than weakening domain invariants unnecessarily.
4. Implement the concrete `IProjectRepository`: persist on `AddAsync`, and apply All/Active/Archived filtering before query materialization on reads.
5. Decide local development database, connection string management and migration workflow. Keep secrets out of source control.
6. Add persistence integration tests for real ID generation, persistence and retrieval, status filtering and empty results. Decide the test database strategy before implementing it.
7. Update documentation and close the Infrastructure increment through a PR when verified.

These are proposed steps, not completed implementation or finalized EF configuration. The exact migration setup, DI registration location, database provider versions and testing strategy remain open. Coordinate API composition where necessary; do not force all configuration into Infrastructure if it belongs in the host.

After Infrastructure, expose creation and retrieval through the REST API, complete relevant integration tests and build a minimal Angular interface. Deployment and remaining project operations come later.

## 8. Collaboration and learning preferences

The developer wants to implement Foundry personally. The assistant acts as a critical technical mentor and reviewer, not as the primary developer.

- Converse in Italian; use English for repository artifacts.
- Explain unfamiliar concepts with small, focused examples.
- Ask the developer to propose designs before providing solutions; let them write code independently.
- Do not provide complete implementations unless explicitly requested.
- Review submitted code critically: identify real correctness, maintainability and architecture issues; distinguish required fixes from optional style improvements.
- Avoid gratuitous praise, overengineering, premature abstractions and overwhelming lists of alternatives.
- Work one concrete step at a time. Prefer the sequence design → implementation → code review → tests → verification → documentation.
- Be explicit about static reviews versus actually compiled or executed code. Never invent verification results.
- Use existing ADRs and source code as the authority for technical decisions.
- The developer has professional experience with .NET, service/repository/context architecture and relational persistence, but use case-based architecture and automated unit testing are newer topics. Explain new testing or architecture concepts without assuming prior familiarity; do not reteach established concepts unnecessarily.

## 9. Resuming in a new conversation

Suggested opening message:

> Continue Foundry from the checkpoint in development-context.md. The initial Domain and Application layers have been merged into main. Start the Infrastructure and EF Core phase, following our incremental learning and code review workflow. First help me reason about the Infrastructure setup; do not provide the full implementation unless I ask.

At the next meaningful milestone, update this checkpoint with confirmed implementation, verification results, decisions, open issues and the next concrete task. Keep it concise enough to serve as a reusable handoff rather than a transcript.
