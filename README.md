# Foundry

**From ideas to working software.**

Foundry is a personal workspace for collecting ideas, organizing software projects, and tracking their evolution: tasks, bugs, priorities, and, eventually, roadmaps and technical decisions.

It builds on *Officina Progetti*, an earlier prototype that stores data in the browser. The main goal is to turn it into a full-stack application with centralized persistence, accessible across devices, and a public read-only demo for the portfolio.

> **Status: In development.** Project, task, and bug management are available on `main`. Authentication, authorization, demo isolation, and deployment are pending.

## Goals

- Manage projects, tasks, and bugs in one place.
- Store data in a database, independently of the browser being used.
- Provide private access for the owner, without public sign-up.
- Offer a browsable demo using isolated, fictional, read-only data.
- Document technical decisions and the project's evolution.

## Technology stack

| Area | Technology | Notes |
| --- | --- | --- |
| Frontend | Angular, TypeScript, SCSS | Single-page application |
| Backend | .NET 10, ASP.NET Core Web API | HTTP controllers |
| Architecture | Modular monolith, Clean Architecture principles | Explicit boundaries between layers |
| Persistence | Entity Framework Core, SQL Server | Implemented; EF Core 10.0.15 |
| Testing | xUnit, Moq, Testcontainers, WebApplicationFactory, Vitest | Backend unit and integration tests and Angular tests |
| Frontend hosting | GitHub Pages | Planned |
| API hosting | Azure Container Apps | Candidate; costs to be verified |
| Cloud database | Azure SQL Database | Plan and quotas to be verified |
| CI/CD | GitHub Actions | Planned |

## Architecture

The backend is organized into four .NET projects. The Angular client lives in the same repository but **is not part of the .NET solution**.

```text
foundry/
├── AGENTS.md
├── coverage.runsettings
├── Foundry.slnx
├── src/
│   ├── Foundry.Domain/
│   ├── Foundry.Application/
│   ├── Foundry.Infrastructure/
│   ├── Foundry.Api/
│   └── Foundry.Client/              # Angular
├── tests/
│   ├── Foundry.Domain.Tests/
│   ├── Foundry.Application.Tests/
│   └── Foundry.IntegrationTests/
├── docs/
│   ├── decisions/
│   │   └── ...                       # Architectural decision records
│   ├── development-context.md
│   ├── development-log.md
│   └── roadmap.md
└── .github/
    └── pull-request-template.md
```

Project dependencies:

```text
Domain             (no dependencies on other Foundry projects)
Application    --> Domain
Infrastructure --> Application, Domain
Api            --> Application, Infrastructure
Client   --HTTP--> Api
```

- **Domain**: entities, value objects, and domain rules.
- **Application**: use cases and abstractions, independent of the database and HTTP transport.
- **Infrastructure**: persistence and external integrations.
- **Api**: endpoints, dependency composition, authentication, and authorization.
- **Client**: Angular UI and API calls.

For the rationale behind this structure, see [ADR-001 — Solution and repository structure](docs/decisions/001-solution-structure.md).

## Implemented functionality

| Method | Endpoint | Behavior |
| --- | --- | --- |
| POST | `/api/projects` | Create a project. Returns 201 Created, the persisted project and a `Location` header pointing to its detail endpoint |
| GET | `/api/projects` | List projects; optional case-insensitive `status` filter (`All`, `Active`, `Archived`), defaults to All when omitted |
| GET | `/api/projects/{id}` | Read an active or archived project. Returns 200, 400 with Validation Problem Details for an invalid ID, or 404 with Problem Details for a missing project |
| PUT | `/api/projects/{id}` | Update the name, description and category of an active project. Returns 200 with the saved project, 400 for invalid input, 404 for a missing project, or 409 for an archived project |
| POST | `/api/projects/{id}/archive` | Archive an active project. Returns 204, 400 for an invalid ID, 404 for a missing project, or 409 for a conflicting archive state |
| POST | `/api/projects/{id}/restore` | Restore an archived project. Returns 204, 400 for an invalid ID, 404 for a missing project, or 409 for a conflicting archive state |
| DELETE | `/api/projects/{id}` | Permanently delete an archived project. Returns 204, 400 for an invalid ID, 404 for a missing project, or 409 for an active project |

Creation requires `name`, `description`, and a textual `category` (`Other`, `Web`, `Mobile`, `Desktop`, `Game`, `Embedded`). Names are limited to 255 characters. Responses contain `id`, `name`, `description`, `category`, and `isArchived`. Invalid requests return HTTP 400 with validation details; unexpected failures return HTTP 500 with generic Problem Details in Production.

The backend includes domain invariants, application use cases, SQL Server persistence, versioned EF Core migrations, centralized error handling and native OpenAPI documentation. The Angular Projects page offers status filters, a creation dialog and responsive light and dark themes adapted from the portfolio. Cards preview up to three lines of the description. Select a card to open `/projects/:id` and read the full description, category and status. The detail URL supports direct navigation and reload. **← Projects** opens the list with the `All` filter.

The project detail uses the same content width as the list. On an active project's detail page, **Edit project** opens a prefilled form. **Save changes** returns to the updated detail. **Cancel** discards the draft. **Archive project** asks for confirmation. Archived projects remain readable and offer **Restore project**, which makes the project editable again. **Delete permanently** is available from the archived detail, requires confirmation, and returns to the `All` list after success.

Project details also show **Work items**. Active projects support creating, editing, and deleting tasks and bugs. Both types share the statuses `Open`, `InProgress`, and `Done` and the priorities `High`, `Medium`, and `Low`. New items start at `Open` with `Medium` selected by default. Status and priority filters can be combined. Archived projects keep their work items readable until restoration or permanent deletion. Permanently deleting a project also removes its work items.

The work item endpoints are under `/api/projects/{projectId}/work-items`. See [ADR-005](docs/decisions/005-rest-api-design-and-error-handling.md#project-work-items) for the API contract.

## Planned MVP

The first release aims to replace the prototype's essential functionality:

- Project management.
- Task and bug management within projects.
- Basic filtering by status and priority.
- Persistence in a relational database.
- Private access for the owner.
- A public read-only demo with simulated data, separated from real data.

**Out of scope for the MVP:** public registration, multi-user features, GitHub integration, notifications, advanced metrics, and graphical roadmaps.

See the [Roadmap](docs/roadmap.md) for detailed status and completion criteria.

## Local development

### Prerequisites

- .NET 10 SDK
- Node.js `^22.22.3`, `^24.15.0` or `>=26.0.0` for the locked Angular version, plus npm
- Git
- SQL Server 2022 (local development uses Docker)
- A running Docker engine for SQL Server integration tests

### Backend

From the repository root, restore and build:

```bash
dotnet restore Foundry.slnx
dotnet build Foundry.slnx
```

Start a local SQL Server instance and configure a dedicated development database. Store the connection string locally using .NET User Secrets (replace the placeholder with your own connection string):

```bash
dotnet user-secrets set "ConnectionStrings:FoundryDatabase" "<local-development-connection-string>" --project src/Foundry.Api
```

Apply the migrations, including `AddWorkItems`, explicitly before starting the API. In Visual Studio Package Manager Console:

```powershell
Update-Database -Project Foundry.Infrastructure -StartupProject Foundry.Api -Args '--environment Development'
```

Start the API using its local HTTP launch profile:

```bash
dotnet run --project src/Foundry.Api --launch-profile http
```

The API listens at `http://localhost:5204`. The native OpenAPI document is available at `/openapi/v1.json` in Development. Apply migrations before starting the API.

### Backend tests

With Docker running:

```bash
dotnet test Foundry.slnx
dotnet test Foundry.slnx --collect:"XPlat Code Coverage" --settings coverage.runsettings
```

Integration tests use isolated SQL Server databases and actual migrations, independently of the development database. Coverage reports are generated per test project and must be aggregated to measure solution-wide coverage. Remove stale reports before aggregating.

Baseline reported on 2026-11-29: 98 passing tests (49 unit, 49 integration), 98.88% aggregate line coverage and 94.12% branch coverage, excluding generated OpenAPI source under `obj`. These are historical local results, not a live CI status.

Project details verification on 2026-11-29 passed 110 backend tests (53 unit and 57 integration) and 22 Angular tests. Both builds and the local Chrome smoke test succeeded. See the [development log](docs/development-log.md#2026-11-29--read-only-project-details) for the commands and browser checks.

Project editing verification on 2026-11-30 passed 135 backend tests (64 unit and 71 integration) and 27 Angular tests. Both builds and the local Chrome smoke test succeeded. See the [development log](docs/development-log.md#2026-11-30--active-project-editing) for persistence and rejection checks.

Project archiving and restoration verification on 2026-12-01 passed 151 backend tests (70 unit and 81 integration) and 31 Angular tests. See the [development log](docs/development-log.md#2026-12-01--project-archiving-and-restoration) for the commands and checks.

Permanent deletion verification on 2026-12-06 passed 161 backend tests (74 unit and 87 integration) and 35 Angular tests. See the [development log](docs/development-log.md#2026-12-06--permanent-project-deletion) for the commands and checks.

Work item verification on 2026-12-08 passed 175 backend tests (81 unit and 94 integration) and 38 Angular tests. Both builds and the local Chrome smoke test succeeded. See the [development log](docs/development-log.md#2026-12-08--project-work-items) for the commands and checks.

### Frontend

In a separate terminal:

```bash
cd src/Foundry.Client
npm ci
npm start
```

Open the URL printed by Angular, usually `http://localhost:4200`. The development proxy forwards `/api/**` to the local API. Keep both development servers on loopback.

Run the client build and automated tests from `src/Foundry.Client`:

```bash
npm run build
npm test -- --watch=false
```

## Configuration and security

- Do not commit credentials, tokens, or sensitive connection strings.
- Use untracked local configuration or .NET User Secrets for local development.
- Use the selected cloud provider's configuration and secrets facilities for deployment.
- Enforce authentication and authorization **at the API level**; hiding buttons in the frontend is not a security measure.
- The demo must access fictional data only and must not allow write operations.

The authentication strategy and demo-data isolation mechanism have yet to be defined. Do not expose the current API or private data publicly before server-side access controls are implemented.

## Documentation

| Document | Description |
| --- | --- |
| [ADR-001 — Solution and repository structure](docs/decisions/001-solution-structure.md) | Architectural decision and project dependencies |
| [ADR-002 — Project Domain Model and Lifecycle](docs/decisions/002-project-domain-model.md) | Domain rules and lifecycle |
| [ADR-003 — Application Layer Design](docs/decisions/003-application-layer-design.md) | Use cases and persistence contracts |
| [ADR-004 — Persistence and Integration Testing](docs/decisions/004-persistence-and-integration-testing.md) | EF Core, SQL Server and test isolation |
| [ADR-005 — REST API Design and Error Handling](docs/decisions/005-rest-api-design-and-error-handling.md) | HTTP contracts and integration tests |
| [ADR-006 — Angular Client Architecture and Theming](docs/decisions/006-angular-client-architecture-and-theming.md) | Feature structure, UI state, development proxy and portfolio theme |
| [Development Context](docs/development-context.md) | Current checkpoint and handoff |
| [AGENTS.md](AGENTS.md) | Coding-agent collaboration instructions |
| [Development Log](docs/development-log.md) | Significant development work, issues, and decisions |
| [Roadmap](docs/roadmap.md) | Development phases, MVP scope, and completion criteria |

## Project status

Foundry is an **early-stage personal project**, intended for private use and as a portfolio showcase. It is not a SaaS product and does not offer registration to external users.

The [Roadmap](docs/roadmap.md) tracks the remaining MVP work, including owner-only access and the public read-only demo.

## License

**To be determined.** Publishing source code in a public repository does not automatically make it open source under a license.
