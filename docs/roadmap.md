# Foundry — Roadmap

> **Status:** Initial draft · **Last updated:** 2026-11-21
>
> This roadmap defines priorities, **not fixed deadlines**. Features may be revisited after initial hands-on use.

## Vision

Foundry is a personal workspace for collecting ideas and tracking software projects from planning through maintenance: tasks, bugs, progress, and technical decisions.

### Problem to solve

The current prototype stores data in the browser and does not synchronize changes across devices. Foundry must provide **centralized persistence**, secure personal access, and a public demo that neither exposes nor modifies real data.

### Initial non-goals

- Multi-user SaaS, public registration, complex roles, or billing.
- Microservices, Kubernetes, or distributed infrastructure.
- GitHub integration, automation, or advanced statistics before the MVP is complete.
- A full replica of Jira or other project management tools.

## Phase 0 — Technical foundations

**Expected outcome:** A cloneable repository with applications that build locally.

- [x] `.slnx` solution containing `Domain`, `Application`, `Infrastructure`, and `Api`.
- [x] Separate Angular frontend in the same repository.
- [x] Test projects and initial example tests.
- [x] Local configuration, `.gitignore`, README, and initial documentation.
- [x] Successful .NET and Angular builds.
- [x] First commit pushed to GitHub.

**Completion criterion:** From a fresh clone, it is possible to restore dependencies, build the backend and frontend, run tests, and start the API locally by following the README.

## Phase 1 — Functional MVP

**Expected outcome:** Use Foundry daily to create and update projects, tasks, and bugs in a persistent database.

### Domain and persistence

- [ ] Define minimal entities and invariants (`Project`, `ProjectTask`, `Issue`, or equivalents; avoid unnecessary overlap).
- [ ] Integrate EF Core with SQL Server and create the first migration.
- [ ] Define required fields, statuses, priorities, and essential relationships.

### API

- [ ] Project CRUD operations.
- [ ] Create, update, complete, and list tasks by project.
- [ ] Record and manage bugs by project.
- [ ] Input validation, appropriate HTTP status codes, error handling, and OpenAPI.

### Frontend

- [ ] Project list and project details.
- [ ] Screens for creating and editing projects, tasks, and bugs.
- [ ] Basic filters by status and priority.
- [ ] Layout suitable for desktop and mobile devices.
- [ ] Loading, error, and empty states.

### Security and access

- [ ] Design and implement owner-only authentication.
- [ ] Protect all write endpoints and endpoints returning private data **on the server side**.
- [ ] Define a demo mode with a separate fictional dataset and read-only access.
- [ ] Verify that the demo cannot read or modify personal data, including through direct API calls.

### Verification

- [ ] Unit tests for domain rules and primary use cases.
- [ ] Integration tests for key endpoints and persistence.
- [ ] Manually verify the complete flow: create a project → add a task/bug → change its status → reload → confirm the data is still there.

**Completion criterion:** Data and changes persist across application restarts; core workflows operate correctly; authorization prevents modification through the demo.

## Phase 2 — Migration and real-world use

**Expected outcome:** Foundry replaces the previous prototype for daily use.

- [ ] Determine how to export existing data from the browser/prototype.
- [ ] Define a versioned import format (e.g., JSON) with validation.
- [ ] Run a trial migration using copied data and compare record counts and contents.
- [ ] Import real data, preserving useful information and preventing duplicates.
- [ ] Document database backup and restore procedures.
- [ ] Use the application on at least two devices and verify data consistency.

**Completion criterion:** Imported data can be viewed and edited consistently across devices, and a backup can be restored using a documented procedure.

## Phase 3 — Deployment and portfolio

**Expected outcome:** A private application accessible online and a browsable public demo.

- [ ] Verify Azure quotas and terms using a personal subscription (without company credits).
- [ ] Evaluate Azure Container Apps for the API and Azure SQL Database Free for persistence; confirm costs before provisioning.
- [ ] Deploy the client to GitHub Pages with working SPA routing.
- [ ] Configure HTTPS, CORS, secrets, and connection strings securely.
- [ ] Add GitHub Actions workflows for build, tests, and deployment.
- [ ] Provide a public demo with fictional data and read-only permissions.
- [ ] Publish a complete README, screenshots, and a project page in the portfolio.

**Completion criterion:** The owner can access their data online; visitors can explore the demo without registering or changing any data; builds and deployments are repeatable.

## Phase 4 — Future enhancements (backlog, not MVP)

- [ ] Visual roadmaps and milestones.
- [ ] Architectural decision log for each project.
- [ ] Task dependencies and suggested priorities.
- [ ] Dashboards and progress metrics.
- [ ] Integration with GitHub repositories and issues.
- [ ] Advanced search, tags, attachments, and notifications.
- [ ] Manual import/export and additional automation.

## Open decisions

| Topic | Current assumption | To verify |
| --- | --- | --- |
| Backend | ASP.NET Core Web API on .NET 10 | No changes planned for the MVP |
| Frontend | Angular on GitHub Pages | SPA route handling and `baseHref` |
| Database | SQL Server + EF Core | Data model and actual free cloud option |
| API hosting | Azure Container Apps | Quotas, scale-to-zero, ancillary costs |
| Access | Single personal account + read-only demo | Identity implementation and dataset isolation |
| Migration | JSON import | Prototype data export support and format |

## Prioritization rule

Before adding a feature, assess whether it improves at least one of these outcomes:

1. **Data persistence and reliability**.
2. **Daily usability** for projects, tasks, and bugs.
3. **Security** of the personal account and demo.
4. **Code maintainability and verifiability**.

Features that do not directly contribute to these goals can wait until a later phase.
