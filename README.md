# Foundry

**From ideas to working software.**

Foundry is a personal workspace for collecting ideas, organizing software projects, and tracking their evolution: tasks, bugs, priorities, and, eventually, roadmaps and technical decisions.

It builds on *Officina Progetti*, an earlier prototype that stores data in the browser. The goal is a private full-stack workspace with centralized persistence across devices and an interactive public demo for the portfolio.

> **Status: In development.** Project, task, and bug management, owner authentication, and the interactive browser demo are implemented. The interactive demo is published on GitHub Pages and linked from the portfolio. Hosted owner access is pending.

## Goals

- Manage projects, tasks, and bugs in one place.
- Store data in a database, independently of the browser being used.
- Provide private access for the owner, without public sign-up.
- Offer an interactive demo using fictional data that resets on page refresh.
- Document technical decisions and the project's evolution.

## Technology stack

| Area | Technology | Notes |
| --- | --- | --- |
| Frontend | Angular, TypeScript, SCSS | Single-page application |
| Backend | .NET 10, ASP.NET Core Web API | HTTP controllers |
| Architecture | Modular monolith, Clean Architecture principles | Explicit boundaries between layers |
| Persistence | Entity Framework Core, SQL Server | Implemented; EF Core 10.0.15 |
| Testing | xUnit, Moq, Testcontainers, WebApplicationFactory, Vitest | Backend unit and integration tests and Angular tests |
| Frontend hosting | GitHub Pages | Default HTTPS hostname |
| API hosting | MonsterASP.NET | Default HTTPS hostname |
| Cloud database | SQL Server | Hosted database setup pending |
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

The backend includes domain invariants, application use cases, SQL Server persistence, versioned EF Core migrations, centralized error handling and native OpenAPI documentation. The Angular Projects page offers status filters, a creation dialog and responsive light and dark themes adapted from the portfolio. Cards preview up to three lines of the description. Select a card to open `/#/projects/:id` and read the full description, category and status. A project bookmark resumes after sign-in. **← Projects** opens the list with the `All` filter.

The project detail uses the same content width as the list. On an active project's detail page, **Edit project** opens a prefilled form. **Save changes** returns to the updated detail. **Cancel** discards the draft. **Archive project** asks for confirmation. Archived projects remain readable and offer **Restore project**, which makes the project editable again. **Delete permanently** is available from the archived detail, requires confirmation, and returns to the `All` list after success.

Project details also show **Work items**. Active projects support creating, editing, and deleting tasks and bugs. Both types share the statuses `Open`, `InProgress`, and `Done` and the priorities `High`, `Medium`, and `Low`. New items start at `Open` with `Medium` selected by default. The private workspace and demo both support combining status, priority, and type filters. Archived projects keep their work items readable until restoration or permanent deletion. Permanently deleting a project also removes its work items.

The work item endpoints are under `/api/projects/{projectId}/work-items`. See [ADR-005](docs/decisions/005-rest-api-design-and-error-handling.md#project-work-items) for the API contract.

## MVP scope

The first release aims to replace the prototype's essential functionality:

- Project management.
- Task and bug management within projects.
- Work item filtering by type, status, and priority, with a visible result count out of the project total and a single reset action.
- Persistence in a relational database.
- Private access for the owner.
- An interactive public demo using fictional data in memory and making no API calls.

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

Apply the migrations, including `AddOwnerAuthentication`, explicitly before starting the API. In Visual Studio Package Manager Console:

```powershell
Update-Database -Project Foundry.Infrastructure -StartupProject Foundry.Api -Args '--environment Development'
```

Create the owner from an interactive terminal in the repository root. Choose a username, then enter and confirm the password without echoing it. On subsequent runs, press Enter to keep the current username or enter a new one to rename the same account. Setting the password unlocks the account and revokes existing sessions.

```bash
dotnet run --project src/Foundry.Api --launch-profile http -- owner set-password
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

Owner authentication verification on 2026-12-08 passed 185 backend tests and 41 Angular tests. The local Chrome test passed with the built client, the real API, and disposable SQL Server. See the [development log](docs/development-log.md#2026-12-08--local-owner-authentication).

Interactive demo verification on 2026-12-09 passed 185 backend tests, including 104 SQL Server integration tests, and 44 Angular tests. The production client build succeeded. Headless Chromium verified the demo with the API stopped, recorded zero API requests during the flow, and confirmed that reloading restored the initial data. See the [development log](docs/development-log.md#2026-12-09--interactive-browser-demo).

GitHub Pages preparation on 2026-12-13 passed 45 Angular tests and the production build with the `/foundry/` base href. Chromium verified direct demo links, data reset on reload, and the landing page without a configured API. See the [development log](docs/development-log.md#2026-12-13--github-pages-demo-preparation).

### Frontend

In a separate terminal:

```bash
cd src/Foundry.Client
npm ci
npm start
```

Open the URL printed by Angular, usually `http://localhost:4200`. The development proxy forwards `/api/**` to the local API. Keep both development servers on loopback.

Sign in with the configured username and password. A session lasts one hour and stays in the current page's memory. Sign-out revokes it on the server. Reloading prompts for sign-in and preserves a project bookmark such as `/#/projects/42`.

Run the client build and automated tests from `src/Foundry.Client`:

```bash
npm run build
npm test -- --watch=false
```

### Interactive demo

Start the Angular client and choose **Try the demo** on the sign-in page or open `/#/demo` directly. The demo runs without the API or SQL Server. Changes to fictional projects, tasks, and bugs persist in memory across demo screens until a page refresh restores the initial data.

Use the moon or sun button in the header to change the theme. Foundry follows the system preference until you choose a theme. The browser remembers your choice, and the portfolio uses it when both sites share an origin.

### GitHub Pages deployment

On pushes to `main`, the [client workflow](.github/workflows/pages.yml) tests and builds the standalone demo, then publishes it to GitHub Pages. The build and artifact upload have passed on GitHub Actions. Pages is enabled and the hosted demo was verified live on 2026-12-22; the portfolio pages link to it. See the [client README](src/Foundry.Client/README.md#github-pages) for the publishing source and expected public URL.

## Configuration and security

- Do not commit credentials, tokens, or sensitive connection strings.
- Use untracked local configuration or .NET User Secrets for local development.
- Use the selected cloud provider's configuration and secrets facilities for deployment.
- Enforce authentication and authorization **at the API level**; hiding buttons in the frontend is not a security measure.

For hosted owner access, set `Client__Origin` in the API to the exact GitHub Pages origin, such as `https://<owner>.github.io`, without the repository path. Configure the Angular production API origin as described in the [client README](src/Foundry.Client/README.md#github-pages). Use HTTPS for both hosted URLs and apply migrations with the database administrator before enabling hosted owner access.

For hosted owner provisioning or recovery, use a trusted workstation and the administrative connection to the deployed database. MonsterASP.NET supports [IP-restricted remote database access](https://help.monsterasp.net/databases/mssql/remote-access). Supply the administrative connection securely for the command invocation and disable temporary remote access after the operation.

## Documentation

| Document | Description |
| --- | --- |
| [ADR-001 — Solution and repository structure](docs/decisions/001-solution-structure.md) | Architectural decision and project dependencies |
| [ADR-002 — Project Domain Model and Lifecycle](docs/decisions/002-project-domain-model.md) | Domain rules and lifecycle |
| [ADR-003 — Application Layer Design](docs/decisions/003-application-layer-design.md) | Use cases and persistence contracts |
| [ADR-004 — Persistence and Integration Testing](docs/decisions/004-persistence-and-integration-testing.md) | EF Core, SQL Server and test isolation |
| [ADR-005 — REST API Design and Error Handling](docs/decisions/005-rest-api-design-and-error-handling.md) | HTTP contracts and integration tests |
| [ADR-006 — Angular Client Architecture and Theming](docs/decisions/006-angular-client-architecture-and-theming.md) | Feature structure, UI state, development proxy and portfolio theme |
| [ADR-007 — Local owner authentication](docs/decisions/007-owner-authentication.md) | Account creation, session expiry, and revocation |
| [Development Context](docs/development-context.md) | Current checkpoint and handoff |
| [AGENTS.md](AGENTS.md) | Coding-agent collaboration instructions |
| [Development Log](docs/development-log.md) | Significant development work, issues, and decisions |
| [Roadmap](docs/roadmap.md) | Development phases, MVP scope, and completion criteria |

## Project status

Foundry is an **early-stage personal project**, intended for private use and as a portfolio showcase. It is not a SaaS product and does not offer registration to external users.

The [Roadmap](docs/roadmap.md) tracks the remaining MVP work, including hosted owner verification.

## License

**To be determined.** Publishing source code in a public repository does not automatically make it open source under a license.
