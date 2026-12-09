# ADR-001 — Solution and repository structure

- **Status:** Accepted
- **Date:** 2026-11-21
- **Last updated:** 2026-12-09
- **Scope:** Foundry — code architecture

## Context

Foundry evolves from a personal prototype used to organize software development: ideas, projects, tasks, bugs, roadmaps, and technical decisions. The prototype stores data in the browser; the goal is to introduce a backend and a database so the same data can be accessed from different devices.

The application will primarily be used by its owner. It will also provide an interactive public demo using fictional data, with no external-user registration. The codebase should be understandable, testable, and suitable for a portfolio, without adding complexity that the features do not justify.

## Decision

Adopt a **modular monolith** with separation inspired by **Clean Architecture**. Keep the .NET projects in a single solution (`Foundry.slnx`) and the Angular client in the same repository, but outside the .NET solution.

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
│   ├── development-log.md
│   └── roadmap.md
└── .github/
    └── pull-request-template.md
```

### Responsibilities

| Project | Responsibility |
| --- | --- |
| `Foundry.Domain` | Entities, value objects, domain rules, and invariants. No dependencies on other Foundry projects. |
| `Foundry.Application` | Use cases, contracts/ports, and application-level validation; independent of databases and HTTP. |
| `Foundry.Infrastructure` | Data access, implementations of application contracts, and external integrations. |
| `Foundry.Api` | HTTP endpoints, dependency composition, configuration, authentication, and authorization. |
| `Foundry.Client` | Angular UI, routing, and HTTP communication with the API. |
| `tests/*` | Unit tests for the domain and application layers; integration tests for the API and persistence. |

### Dependency direction

```text
Domain            (no references to other Foundry projects)
Application    -> Domain
Infrastructure -> Application, Domain
Api            -> Application, Infrastructure
Client  --HTTP--> Api
```

The original scope of the `Api` reference to `Infrastructure` was dependency composition and application startup. Project and work item controllers delegate to Application use cases. The owner authentication implementation described in [ADR-007](007-owner-authentication.md) extends the use of this reference at runtime. `OwnerAuthentication` uses Infrastructure's `OwnerSessionStore` during sign-in, session validation, and sign-out. Domain and Application remain independent of persistence technology and HTTP transport.

### Initial conventions

- Organize use cases in `Application` **by feature** (e.g., `Projects`, `Tasks`, `Issues`) instead of accumulating classes in generic folders.
- Prefer ASP.NET Core controllers for MVP endpoints; this does not prevent adopting Minimal APIs later.
- Introduce interfaces when they establish meaningful boundaries or improve testability; avoid automatic generic repositories and unnecessary abstractions over EF Core.
- Add further libraries and patterns (e.g., MediatR, explicit CQRS) only when justified by a use case.
- Keep a single deployable API. Scheduled jobs may be added later without prematurely splitting Foundry into microservices.

## Alternatives considered

| Alternative | Reason for not choosing it |
| --- | --- |
| A single ASP.NET Core project | Simpler initially, but less aligned with the goal of practicing architectural boundaries and isolated testing. |
| Microservices | Operational, networking, and deployment complexity is not justified for a small personal application. |
| One project per feature | Increases the number of assemblies and maintenance overhead before there is a concrete need. |
| Angular in a separate repository | Feasible, but a monorepo simplifies coordinating the API, client, and documentation during the MVP. |
| Azure Functions as the main backend | A valid serverless alternative, but a standard ASP.NET Core Web API is preferred for predominantly CRUD endpoints. |

## Consequences

**Benefits**

- Explicit dependencies and testable use cases.
- Ability to change cloud providers or databases with a limited impact.
- A single repository for code, tests, documentation, and pipelines.
- A structure that can be explained in the portfolio.

**Costs and trade-offs**

- More projects and initial setup than an API contained in a single `.csproj`.
- Risk of over-abstraction: the number of classes and interfaces must remain proportionate to the MVP.
- Clean Architecture does not guarantee good design on its own; boundaries must be respected during implementation.

## Related decisions and open questions

This ADR does **not** automatically approve the following choices:

- **Persistence:** SQL Server and EF Core are established in [ADR-004](004-persistence-and-integration-testing.md). Production database hosting and configuration remain open.
- **Hosting:** GitHub Pages is the target for the Angular client and MonsterASP.NET is the target for the API, using their default HTTPS hostnames. Deployment verification is pending.
- **Cloud database:** SQL Server, with hosted setup pending.
- **Authentication and hosting:** [ADR-007](007-owner-authentication.md) records the local owner account and hosting targets. [ADR-006](006-angular-client-architecture-and-theming.md) describes the browser-only demo.
- **Data import:** the export format and export capabilities of the prototype must be verified.

Record these choices in separate ADRs once confirmed.

## Review criteria

Revisit this decision if the structure creates systematic duplication, significantly slows development, or if new requirements (e.g., independent processing or multiple users) call for different boundaries.
