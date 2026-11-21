# Foundry

**From ideas to working software.**

Foundry is a personal workspace for collecting ideas, organizing software projects, and tracking their evolution: tasks, bugs, priorities, and, eventually, roadmaps and technical decisions.

It builds on *Officina Progetti*, an earlier prototype that stores data in the browser. The main goal is to turn it into a full-stack application with centralized persistence, accessible across devices, and a public read-only demo for the portfolio.

> **Status: In development — scaffolding / MVP planning.** The features, setup instructions, and deployment options described here reflect the intended architecture and may not have been implemented yet.

## Goals

- Manage projects, tasks, and bugs in one place.
- Store data in a database, independently of the browser being used.
- Provide private access for the owner, without public sign-up.
- Offer a browsable demo using isolated, fictional, read-only data.
- Document technical decisions and the project's evolution.

## Planned tech stack

| Area | Technology | Notes |
| --- | --- | --- |
| Frontend | Angular, TypeScript, SCSS | Single-page application |
| Backend | .NET 10, ASP.NET Core Web API | HTTP controllers |
| Architecture | Modular monolith, Clean Architecture principles | Explicit boundaries between layers |
| Persistence | Entity Framework Core, SQL Server | Preferred option; to be confirmed during integration |
| Testing | xUnit | Unit and integration tests |
| Frontend hosting | GitHub Pages | Planned |
| API hosting | Azure Container Apps | Candidate; costs to be verified |
| Cloud database | Azure SQL Database | Plan and quotas to be verified |
| CI/CD | GitHub Actions | Planned |

## Architecture

The backend is organized into four .NET projects. The Angular client lives in the same repository but **is not part of the .NET solution**.

```text
foundry/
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
│   │   └── 001-solution-structure.md
│   ├── development-log.md
│   └── roadmap.md
└── .github/
    └── workflows/
```

Project dependencies:

```text
Domain                (no dependencies on other Foundry projects)
Application  ───────► Domain
Infrastructure ─────► Application, Domain
Api          ───────► Application, Infrastructure
Client       ──HTTP► Api
```

- **Domain**: entities, value objects, and domain rules.
- **Application**: use cases and abstractions, independent of the database and HTTP transport.
- **Infrastructure**: persistence and external integrations.
- **Api**: endpoints, dependency composition, authentication, and authorization.
- **Client**: Angular UI and API calls.

For the rationale behind this structure, see [ADR-001 — Solution and repository structure](docs/decisions/001-solution-structure.md).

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
- Node.js and npm versions compatible with the installed Angular version
- Git
- A local or containerized SQL Server instance **once persistence is implemented**

### Backend

From the repository root:

```bash
dotnet restore Foundry.slnx
dotnet build Foundry.slnx
dotnet test Foundry.slnx
dotnet run --project src/Foundry.Api
```

### Frontend

In a separate terminal:

```bash
cd src/Foundry.Client
npm install
npm start
```

The Angular CLI prints the development URL (usually `http://localhost:4200`). The API will expose a configurable local address, which must be connected to the client when the first endpoints are available.

> These commands apply once the projects have been created and dependencies installed. Additional configuration may be needed before the application can run end to end. Update this section when database access and authentication are introduced.

## Configuration and security

- Do not commit credentials, tokens, or sensitive connection strings.
- Use untracked local configuration or .NET User Secrets for local development.
- Use the selected cloud provider's configuration and secrets facilities for deployment.
- Enforce authentication and authorization **at the API level**; hiding buttons in the frontend is not a security measure.
- The demo must access fictional data only and must not allow write operations.

The authentication strategy and demo-data isolation mechanism have yet to be defined.

## Documentation

| Document | Description |
| --- | --- |
| [ADR-001 — Solution and repository structure](docs/decisions/001-solution-structure.md) | Architectural decision and project dependencies |
| [Development Log](docs/development-log.md) | Significant development work, issues, and decisions |
| [Roadmap](docs/roadmap.md) | Development phases, MVP scope, and completion criteria |

## Project status

Foundry is an **early-stage personal project**, intended for private use and as a portfolio showcase. It is not a SaaS product and does not offer registration to external users.

This README will be updated as scaffolding, the MVP, tests, and deployment are completed.

## License

**To be determined.** Publishing source code in a public repository does not automatically make it open source under a license.
