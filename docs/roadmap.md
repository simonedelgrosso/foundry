# Foundry — Roadmap

> **Status:** In progress · **Last updated:** 2026-12-09
>
> This roadmap defines priorities, **not fixed deadlines**. Features may be revisited after initial hands-on use.

## Vision

Foundry is a personal workspace for collecting ideas and tracking software projects from planning through maintenance: tasks, bugs, progress, and technical decisions.

### Problem to solve

The earlier prototype stores data in the browser and does not synchronize changes across devices. Foundry provides centralized persistence and owner authentication for the private workspace. Its interactive demo uses a separate fictional dataset in browser memory.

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

### Domain

- [x] Define the initial `Project` entity and its invariants.
- [x] Define project categories and archive/restore behavior.
- [x] Define a shared `WorkItem` entity for tasks and bugs.
- [x] Define work item statuses, priorities, and the relationship to the project.

### Application

- [x] Define the project persistence abstraction.
- [x] Implement the project creation use case.
- [x] Implement the project retrieval use case with status filtering.
- [x] Implement the read-only project lookup use case.
- [x] Implement the active project update use case.
- [x] Implement project archive and restore use cases.
- [x] Implement the permanent deletion use case.
- [x] Implement work item creation, listing, lookup, editing, and deletion use cases.

### Infrastructure and persistence

- [x] Integrate EF Core with SQL Server.
- [x] Implement the database context and project entity configuration.
- [x] Implement the initial project repository.
- [x] Configure local database connectivity and dependency injection.
- [x] Create and apply the initial database migration.
- [x] Query active or archived projects by ID.
- [x] Persist active project edits in a single conditional update.
- [x] Persist archive and restore transitions with a conditional update.
- [x] Conditionally delete archived projects in SQL Server.
- [x] Persist work items with their project relationship and cascade deletion.

### API

- [x] Expose project creation through a REST endpoint.
- [x] Expose project retrieval with status filtering through a REST endpoint.
- [x] Expose project details by ID and return its URL in the creation response.
- [x] Expose active project editing with validation and archived-project conflicts.
- [x] Expose archive and restore endpoints with transition conflicts.
- [x] Expose permanent deletion for archived projects.
- [x] Create, list, read, update, and delete tasks and bugs by project.
- [x] Validate inputs and translate errors into HTTP status codes and Problem Details for project and work item operations.
- [ ] Refine the OpenAPI schemas for filters, request bodies, and error responses before adopting generated clients. See [ADR-005](decisions/005-rest-api-design-and-error-handling.md#composition-and-openapi).

### Frontend

The project lifecycle and work item flows are available on `main`.

#### Initial project vertical slice

- [x] Define the initial Angular architecture.
- [x] Configure HTTP communication with the API.
- [x] Implement project models and API contracts.
- [x] Implement project listing.
- [x] Implement project creation.
- [x] Implement project status filtering.
- [x] Handle loading, error, and empty states.
- [x] Implement a responsive application layout with light and dark themes adapted from the portfolio.
- [x] Add a light and dark theme toggle with a saved preference shared with the portfolio on the same origin.
- [x] Add frontend automated tests.
- [x] Verify end-to-end project creation and retrieval, including persistence after reload.

- [x] Implement read-only project details with direct URLs and return navigation.
- [x] Implement active project editing.

#### Remaining MVP functionality

- [x] Implement project archiving and restoration.
- [x] Implement project deletion with confirmation on archived details.
- [x] Manage both tasks and bugs from the project detail.
- [x] Filter work items by type, status, and priority, with a single reset action in the private workspace and demo.
- [x] Show the number of matching work items out of the project total beside the filter reset.

### Security and access

- [x] Implement owner-only authentication and protect private reads and writes in the API. See [ADR-007](decisions/007-owner-authentication.md).
- [x] Implement the interactive demo using a fictional dataset in browser memory, reset on each page refresh.
- [x] Verify that demo workflows work with the API stopped, send no API requests, and reset changes on refresh. See the [development log](development-log.md#2026-12-09--interactive-browser-demo).

### Verification

- [x] Unit tests for the initial Project domain model.
- [x] Unit tests for project creation and retrieval use cases.
- [x] Establish SQL Server integration testing infrastructure using Testcontainers.
- [x] Verify initial project persistence and retrieval through integration tests.
- [x] Cover project editing and lifecycle rules in domain and use case tests. Cover work item defaults and validation in domain tests.
- [ ] Review unit test coverage for work item use cases. Their end-to-end behavior is covered by HTTP integration tests.
- [x] Verify work item persistence, project scoping, archive restrictions, and cascade deletion through SQL Server-backed HTTP tests.
- [x] Integration tests for project creation, retrieval and centralized exception handling.
- [x] Add project detail tests for lookup, HTTP errors and creation's `Location` header, plus Angular routing and state tests.
- [x] Verify read-only project details and return navigation locally through Angular, the API and isolated SQL Server. See the [development log](development-log.md#2026-11-29--read-only-project-details).
- [x] Verify that project edits persist after a reload and rejected saves preserve all fields. See the [development log](development-log.md#2026-11-30--active-project-editing).
- [x] Verify archive and restore persistence, filter membership, concurrent duplicates and field preservation. See the [development log](development-log.md#2026-12-01--project-archiving-and-restoration).
- [x] Verify permanent deletion, filter membership, concurrent requests and rejected deletion after restoration. See the [development log](development-log.md#2026-12-06--permanent-project-deletion).
- [x] Aggregate backend coverage with generated OpenAPI code excluded.
- [x] Verify owner sign-in, session expiry and revocation, protected reads and writes, and the CORS origin in HTTP integration tests.
- [x] Verify work item creation, status changes, reload, and deletion in the browser against the API and SQL Server. See the [development log](development-log.md#2026-12-08--project-work-items).

**Completion criterion:** Owner data persists across application restarts, private reads and writes require an owner session, and demo changes affect only the temporary fictional dataset.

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

**Expected outcome:** A standalone public demo on GitHub Pages, followed by hosted access to the private workspace.

- [x] Prepare a GitHub Actions workflow to test the Angular client and package the standalone demo.
- [x] Verify the standalone demo locally under `/foundry/`, including direct hash links and data reset on reload.
- [x] Add English and Italian Foundry portfolio pages with screenshots at `/{lang}/projects/foundry/`.
- [x] Verify the build and artifact on GitHub Actions.
- [x] Configure the deployment workflow to publish only on pushes to `main`.
- [ ] Enable GitHub Pages and verify the first automatic deployment and the hosted demo.
- [ ] Link both portfolio pages to the published demo.
- [ ] Deploy the API to MonsterASP.NET using its default HTTPS hostname and configure a hosted SQL Server database.
- [ ] Configure hosted owner access, including HTTPS, CORS, secrets, and database connection strings.
- [ ] Verify owner sign-in, session revocation, and private project and work item flows with the deployed client and API.

**Completion criterion:** The owner can access their private workspace online. Visitors can try the demo without registering, and each refresh starts with the original fictional data. Builds and deployments are repeatable.

## Phase 4 — Future enhancements (backlog, not MVP)

- [ ] Add a **To do** view across active projects that shows in-progress work and high-priority open tasks and bugs, with links to their projects.
- [ ] Add a per-project **Board** with **Open**, **In progress**, and **Done** columns. Start with a status control on each card and evaluate drag-and-drop after trying the board.
- [ ] Add a per-project **Technical decision log** with a date, decision, rationale, and an optional link to a pull request or ADR for each entry.
- [ ] Visual roadmaps and milestones.
- [ ] Task dependencies and suggested priorities.
- [ ] Evaluate prototype work item fields for classification, roadmap phase, estimates, interest, impact, risks, open decisions, and evidence or results.
- [ ] Dashboards and progress metrics.
- [ ] Integration with GitHub repositories and issues.
- [ ] Advanced search, tags, attachments, and notifications.
- [ ] Manual import/export and additional automation.

## Open decisions

| Topic | Current decision / assumption | To verify |
| --- | --- | --- |
| Backend | ASP.NET Core Web API on .NET 10 | No changes planned for the MVP |
| Frontend | Angular on GitHub Pages | Published hash routes and repository base path |
| Database | SQL Server + EF Core (ADR-004) | Production database hosting, costs, and migration deployment |
| Persistence testing | xUnit + SQL Server Testcontainers (ADR-004) | CI compatibility and execution time as the test suite grows |
| HTTP API | Controllers, explicit DTOs, textual enums, Problem Details (ADR-005) | OpenAPI schema refinements before generated-client adoption |
| Task and bug modeling | Shared WorkItem entity (ADR-002) | Additional prototype fields deferred |
| API hosting | MonsterASP.NET | HTTPS, configuration, and deployed authentication |
| Access | Local owner account + interactive demo (ADR-007) | Verify hosted owner access and publish the browser-only demo |
| Migration | JSON import | Prototype data export support and format |

## Prioritization rule

Before adding a feature, assess whether it improves at least one of these outcomes:

1. **Data persistence and reliability**.
2. **Daily usability** for projects, tasks, and bugs.
3. **Security** of the personal account and demo.
4. **Code maintainability and verifiability**.

Features that do not directly contribute to these goals can wait until a later phase.
