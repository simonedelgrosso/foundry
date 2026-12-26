# Foundry — Roadmap

> **Status:** In progress · **Last updated:** 2026-12-26
>
> This roadmap defines priorities, **not fixed deadlines**. Features may be revisited after initial hands-on use.

## Vision

Foundry is evolving into a development workspace for AI agents. The owner sets requirements and reviews results. Agents choose eligible work across projects and submit draft PRs through GitHub.

### Current priority — M0 technical feasibility

The [release plan](release-plan.md) defines v1.0 commitments. The [M0.1 hosted API and SQL proof](validation/runs/2026-12-26-monsterasp-m01-001.md) passed for synthetic validation on MonsterASP.NET Free, including project and Owner session continuity across an IIS recycle. Data Protection key-ring persistence and wider provider qualification remain open. The published Free terms exclude production workloads. The M0.2 [local](validation/runs/2026-12-26-inspector-m02-001.md) and [hosted](validation/runs/2026-12-26-monsterasp-m02-001.md) Inspector controls passed. Axo reported successful [interactive](validation/runs/2026-12-26-axo-m02-001.md) and [scheduled](validation/runs/2026-12-26-axo-m02-003.md) probes. [M0.2 is complete](validation/runs/2026-12-26-monsterasp-m02-002.md). The probe is disabled, temporary access is revoked and the Owner confirmed that the job has no future runs.

| Delivery | Milestones | Status |
| --- | --- | --- |
| Feasibility | M0 hosting, CI, transport, authentication gate, session transfer harness, restart and [First Agent Pilot](implementation-plan.md#m06--first-agent-pilot) | In progress |
| Personal workspace | M1 domain and M2 ranking | Planned |
| Coordination | M3 reads and M4 assignments | Planned |
| Delivery | M5 supervised draft and M6 three real Foundry changes | Planned |
| Qualification | M7 safeguards, M8 all tools, M9 release evidence | Planned |

The [early PR CI workflow](implementation-plan.md#early-pull-request-ci) is on `main` after passing local and hosted verification in [PR #22](https://github.com/simonedelgrosso/foundry/pull/22). Hosted failure reporting and required checks remain pending.

### Agent workspace decisions and delivery checklist

The checkboxes distinguish approved design from delivered software. The existing phase numbers below preserve earlier milestones. Migration and hosted access remain pending.

- [x] Agree on [permissions, project and work item fields, dependencies, eligibility and seven lifecycle states](agent-workspace.md).
- [x] Approve [ranking v1.0](ranking-algorithm.md) after a standalone simulation.
- [x] Agree on agent identity, concurrent sessions, exclusive claims and assignment history.
- [x] Agree on four-hour agent leases, explicit renewal, lazy expiration and optional progress checkpoints.
- [ ] Include recovery and checkpoint support in the first assignment implementation.
- [x] Agree on draft PR submissions, manual change requests and a separate Revision Queue.
- [ ] Implement submission history, revision claims and resubmission across agents.
- [x] Agree on completion after merge for agent work, controlled reopening, restoration and status history.
- [ ] Include complete status history from the first lifecycle increment and test dependent work across transitions.
- [x] Agree on analysis-only proposals, optional rating suggestions, duplicate handling and complete review history.
- [ ] Implement proposal creation and owner review with original content retention and idempotent retries.
- [x] Select a single remote Streamable HTTP endpoint in Foundry.Api ([ADR-008](decisions/008-mcp-server-architecture-and-transport.md)).
- [x] Select OAuth 2.1 Authorization Code with mandatory PKCE and separate agent authorization ([ADR-009](decisions/009-mcp-authentication-and-authorization.md)).
- [x] Prefer integrated OpenIddict subject to the approved [feasibility spike](agent-workspace.md#822-authorization-server-feasibility-spike).
- [ ] Run the spike with real MCP clients and free MonsterASP.NET hosting. Review compatibility, costs and maintenance before confirming adoption.
- [x] Bind each OAuth authorization to one agent explicitly selected by the owner at consent.
- [x] Define reference token lifetimes, mandatory refresh rotation and a fixed 180-day consent limit.
- [x] Define four Contributor scopes, consent presets and per-connection project access with SelectedProjects as the default.
- [ ] Implement owner-managed project selection with immediate enforcement and change history.
- [x] Define immediate recovery, permanent grant revocation, reversible global suspension and access history.
- [ ] Include Emergency Stop, scoped revocation, atomic assignment recovery and AgentAccessEvent history in the first agent access increment.
- [x] Define owner and agent isolation policies and required automated coverage (8.2.7).
- [ ] Implement and verify fail-closed policies, visibility filtering and isolation tests.
- [x] Define owner-managed registration, computed agent status, archiving, restoration and restricted deletion (8.3.1).
- [ ] Implement agent management and verify history preservation, revocation and deletion restrictions.
- [x] Define explicit operational sessions, activity tracking, sequential assignments and closure rules (8.3.2).
- [x] Adopt agent ownership, public session IDs, versioned transfers and [Tool 22](mcp/resume-assignment.md).
- [ ] Verify explicit resume, stale writer rejection and agent isolation per client.
- [x] Define 12-hour sliding session expiry, deadline precedence and voluntary recovery through a dedicated lookup (8.3.4).
- [x] Approve the [22 MCP tools](mcp-tools.md), scopes and session requirements (8.4).
- [x] Approve [common MCP contract conventions](mcp-tools.md#851-common-contract-conventions) (8.5.1).
- [x] Define [pagination, filtering and search](mcp-tools.md#852-pagination-filtering-and-search) (8.5.2).
- [x] Define [response detail and context efficiency](mcp-tools.md#853-response-detail-and-context-efficiency) (8.5.3).
- [x] Define [MCP errors and recovery](mcp-errors.md) (8.5.4).
- [x] Define [idempotency and retry policies](mcp-tools.md#855-idempotency-and-retry-policies) (8.5.5).
- [x] Define [contract versioning and compatibility](mcp-tools.md#856-contract-versioning-and-compatibility), deprecation and Maintenance Mode (8.5.6).
- [x] Define [Tool 01 — get_agent_identity](mcp/identity-and-session.md) (8.5.7.1).
- [x] Define [Tool 02 — start_agent_session](mcp/identity-and-session.md#02-start_agent_session) (8.5.7.1).
- [x] Define [Tool 03 — get_current_session](mcp/identity-and-session.md#03-get_current_session).
- [x] Draft [Tool 04 — end_agent_session](mcp/identity-and-session.md#04-end_agent_session), [Tools 05–06 — project discovery](mcp/project-discovery.md) and [Tool 07 — list_work_items](mcp/work-item-discovery.md).
- [x] Draft [Tools 08–09 — detail and history](mcp/work-item-discovery.md#08-get_work_item), [10–12 — work selection](mcp/work-selection.md) and [13–14 — claim and assignment lookup](mcp/assignment-management.md).
- [x] Draft [Tools 15–18 — assignment operations](mcp/assignment-management.md#15-renew_assignment), [19–20 — submission and proposal](mcp/submission-and-proposal.md) and [21 — workspace overview](mcp/workspace-overview.md).
- [x] Approve [all 22 tool designs](mcp-tools.md#857-individual-tool-contracts) after review R01–R08 (8.5.7).
- [x] Define [four instruction sources and static, versioned server guidance](mcp-agent-instructions.md) (8.6.1–8.6.2).
- [x] Define [adaptive session initialization](mcp-agent-instructions.md#863-session-initialization) and parallel session guidance (8.6.3).
- [x] Define [contextual work selection](mcp-agent-instructions.md#864-work-selection-strategy), optional claim rationale and [claim-time ranking history](ranking-algorithm.md#claim-time-history) (8.6.4).
- [ ] Implement owner-visible assignment history, verify atomic capture and measure ordinary claim latency under contention.
- [x] Define the [development workflow](mcp-agent-instructions.md#865-development-workflow) and [operational impediments](agent-workspace.md#operational-impediments) (8.6.5).
- [ ] Implement atomic release reporting, authorized detail and history, and private owner review and resolution.
- [x] Define [lease and checkpoint guidance](mcp-agent-instructions.md#866-lease-and-checkpoint-management) and [code availability](agent-workspace.md#checkpoint-code-availability) (8.6.6).
- [x] Define the [GitHub and pull request workflow](mcp-agent-instructions.md#867-github-and-pull-request-workflow) (8.6.7).
- [x] Define [error handling and recovery](mcp-agent-instructions.md#868-error-handling-and-recovery) (8.6.8).
- [x] Define [communication and owner interaction](mcp-agent-instructions.md#869-communication-and-owner-interaction) (8.6.9).
- [x] Define [session completion and handoff](mcp-agent-instructions.md#8610-session-completion-and-handoff) (8.6.10).
- [x] Define [enforcement principles](agent-workspace.md#871-enforcement-principles) including bounded cleanup capacity and owner oversight (8.7.1).
- [x] Define [concurrent session limits](agent-workspace.md#872-concurrent-session-limits), owner termination confirmation and recovery at capacity (8.7.2).
- [x] Define [assignment duration and renewals](agent-workspace.md#874-assignment-duration-and-renewal-limits) with owner extensions in the initial scope (8.7.4).
- [ ] Implement owner extensions, deadline history and renewal monitoring with the agent assignment lifecycle.
- [x] Define [claim controls](agent-workspace.md#875-work-item-hoarding-and-claim-abuse) including cooldowns, quotas, occupancy and individual selection filtering (8.7.5).
- [x] Define [weighted MCP rate limiting](agent-workspace.md#876-mcp-rate-limiting), concurrency and reserved cleanup (8.7.6).
- [ ] Verify hosting process topology, proxy handling, HTTP thresholds, real-client throttling and measured tool costs before relying on in-memory limits.
- [x] Define [work item proposal limits](agent-workspace.md#877-work-item-proposal-limits), quality guidance and owner oversight (8.7.7).
- [ ] Implement owner-managed proposal quotas, atomic admission and usage visibility with proposal review.
- [x] Define [resource consumption limits](agent-workspace.md#878-resource-consumption-limits), including 50 direct prerequisites and adaptive pagination (8.7.8).
- [ ] Verify legacy data compatibility, worst-case response sizes, graph performance, snapshot storage and timeouts on the target host.
- [x] Define [anomaly detection and owner visibility](agent-workspace.md#879-anomaly-detection-and-owner-visibility) (8.7.9).
- [ ] Include private owner APIs and Angular Agents Overview, Agent Details and Monitoring views in the first agent-enabled release. Implement deterministic alerts, usage aggregates, security records and bounded retention. Verify confidentiality, concurrency and telemetry failure handling.
- [x] Define [enforcement actions and recovery](agent-workspace.md#8710-enforcement-actions-and-recovery) (8.7.10).
- [ ] Implement both individual restriction modes, confirmed impact checks, recovery and immutable administrative history in the first agent-enabled release.
- [x] Define [client compatibility levels, gates and evidence](mcp-client-compatibility.md#881-compatibility-strategy) (8.8.1).
- [x] Approve the [target client matrix](mcp-client-compatibility.md#882-target-clients-and-capability-matrix), validation order, controlled test client and zero incremental cost objective (8.8.2).
- [x] Define [transport](mcp-client-compatibility.md#transport-scenarios) and [OAuth](mcp-client-compatibility.md#oauth-scenarios) compatibility scenarios (8.8.3–8.8.4).
- [x] Define Gate B for operational sessions and agent isolation.
- [x] Define [tool compatibility](mcp-client-compatibility.md#886-tool-discovery-and-contract-compatibility) and [autonomous execution](mcp-client-compatibility.md#887-tool-confirmation-and-autonomous-execution) checks (8.8.6–8.8.7).
- [x] Define [GitHub delivery](mcp-client-compatibility.md#888-repository-and-github-integration-compatibility) and [recovery](mcp-client-compatibility.md#889-reliability-recovery-and-long-running-execution) checks (8.8.8–8.8.9).
- [x] Define [progressive validation](validation/README.md) and index the [150 MCP scenarios](validation/scenario-catalog.md) (8.8.10).
- [ ] Verify at least one L3 configuration for initial development workspace release. Pursue L4 autonomy.
- [x] Adopt portable, restart-safe split hosting under [ADR-010](decisions/010-hosting-strategy-and-infrastructure-constraints.md) (8.9.1).
- [x] Define five environments, isolation, capacity thresholds and 30 [hosting validation](hosting-validation.md) scenarios (8.9.2–8.9.3).
- [x] Define [network](agent-workspace.md#894-domains-https-and-network-configuration) and [retention](agent-workspace.md#895-database-hosting-capacity-and-retention) policies including Razor Pages consent and storage protection (8.9.4–8.9.5).
- [x] Define [key management](agent-workspace.md#896-secrets-key-management-and-data-protection) and 20 isolated KM scenarios (8.9.6).
- [x] Define [continuous delivery](deployment-strategy.md), release checks, maintenance and rollback.
- [x] Preserve submitted commit history with merge commits only for Foundry (8.9.7).
- [x] Define [migration, backup and recovery procedures](operations/README.md) and 30 DR checks (8.9.8).
- [x] Define [logging and Owner operations](operations/monitoring.md) and 30 OM scenarios (8.9.9).
- [x] Define [infrastructure qualification](validation/infrastructure-matrix.md), cost reviews and provider exit controls (8.9.10).
- [x] Phase 9.1 — Approve the [design review method and findings register](design-review.md).
- [x] Phase 9.2 — Approve [product boundaries](design-review.md#92-product-vision-and-scope-consistency), personal ranking and independent aging.
- [ ] Implement the Owner ranking with an Agent Eligible filter and two independent eligibility clocks. Preserve MCP visibility.
- [x] Phase 9.3.1–9.3.6 — Approve [domain invariants](design-review.md#93-domain-model-and-data-integrity), assignment constraints, migration and eligibility clocks.
- [x] Phase 9.3.7–9.3.10 — Approve dependency integrity, history, deletion and consistency boundaries.
- [x] Phase 9.4.1–9.4.3 — Approve [ranking modes and time precision](design-review.md#94-ranking-algorithm).
- [x] Phase 9.4.4–9.4.5 — Approve inheritance, impact and the initial warning for redundant dependency paths.
- [x] Phase 9.4.6–9.4.7 — Approve deterministic ordering, ranking visibility and individual exclusion reasons.
- [x] Phase 9.4.8–9.4.10 — Approve ranking v1.0 and [reference vectors](ranking/README.md). Runtime qualification remains pending.
- [x] Phase 9.5 — Approve workflow and concurrency rules and define [30 planned scenarios](validation/workflow-concurrency.md).
- [x] Phase 9.6–9.7 — Approve contracts and security review with [30 security scenarios](validation/security-authorization.md) and [GitHub checklist](validation/github-access-checklist.md). Agent isolation remains unverified.
- [x] Phase 9.8–9.9 — Approve infrastructure qualification order, restart validation and vertical increments.
- [x] Phase 9.10 — Close the [design review](design-review.md#910-final-design-assessment). Design approved, technical validation pending.
- [x] Phase 10 — Approve [v1.0 scope and milestones](release-plan.md).
- [ ] Demonstrate [First Agent Delivery](design-review.md#first-agent-delivery) under supervision on a dedicated validation repository before release qualification.
- [ ] Start [Foundry Dogfooding](design-review.md#foundry-dogfooding) after First Agent Delivery. Use supervised, bounded changes on the real repository and keep the stable instance isolated.
- [x] Phase 11 — Consolidate product terminology, repository instructions and handoff.
- [x] Phase 12 — Document the [implementation sequence and first spike](implementation-plan.md).
- [x] M0.1 — Verify the local baseline and hosted API and SQL feasibility for synthetic validation.
- [x] M0.2 — Complete the [transport feasibility experiment](validation/runs/2026-12-26-monsterasp-m02-002.md) and verify revocation of temporary access.
- [ ] Introduce [backend and frontend PR CI](implementation-plan.md#early-pull-request-ci) during M0 before agent delivery. Keep demo publication separate.
- [x] Define informational thresholds for repeated renewals (8.7.4). Owner visibility is defined in 8.7.9.
- [x] Define [agent-wide assignment capacity](agent-workspace.md#873-agent-wide-assignment-capacity) across sessions and grants (8.7.3). Default to one active assignment per agent.
- [ ] Implement owner configuration (1–10), atomic enforcement across Work and Revision, isolated availability reporting and concurrency tests.
- [ ] Verify public session context, protected OAuth credentials and structured responses during the client spike.
- [ ] Implement and verify the catalog, including permission-filtered overview totals and optional assignment release reasons.
- [ ] Implement recoverable work lookup and verify deadline ordering, access isolation and fresh claims.
- [ ] Implement and verify session requirements for reads and writes, capacity, termination and retained history.
- [ ] Verify the candidate host and draft contracts against the approved implementation sequence.
- [ ] Validate discovery, access isolation, write confirmations and renewal with a real MCP client early in implementation.
- [ ] Implement the approved model, dependency checks and eligibility tracking.
- [ ] Deliver a global ranked backlog with explanations and reproducible tests.
- [ ] Verify agent access, competing claims and an end-to-end draft PR with a real agent.

**Target outcome:** An agent can choose any eligible item and submit work for owner review. Only the owner accepts completion.

- [ ] Implement Tool 22 in M6 before sustained dogfooding. Keep its approved contract outside the eight-tool pilot.

### Future agent access

- [ ] Evaluate a dedicated HTTP API for agents unable to use MCP. Reuse authorization and domain rules. No endpoint or delivery date is committed.

## Historical roadmap and future ideas

Phases 0–3 describe the original Owner workspace and prototype migration plans. Their non-goals and unchecked tasks are historical context. The current [release plan](release-plan.md) governs commitments, including MCP and agent-driven GitHub drafts. Phase 4 retains future ideas subject to that plan.

### Problem to solve

The earlier prototype stores data in the browser and does not synchronize changes across devices. Foundry provides centralized persistence and owner authentication for the private workspace. Its interactive demo uses a separate fictional dataset in browser memory.

### Initial non-goals of the Owner MVP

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
- [x] Publish the standalone demo on GitHub Pages and verify it live.
- [x] Link both portfolio pages to the published demo.
- [ ] Deploy the API to MonsterASP.NET using its default HTTPS hostname and configure a hosted SQL Server database.
- [ ] Configure hosted owner access, including HTTPS, CORS, secrets, and database connection strings.
- [ ] Verify owner sign-in, session revocation, and private project and work item flows with the deployed client and API.

**Completion criterion:** The owner can access their private workspace online. Visitors can try the demo without registering, and each refresh starts with the original fictional data. Builds and deployments are repeatable.

## Phase 4 — Future enhancements (backlog, not MVP)

- [ ] Evaluate independent review by a second agent before owner review, including permissions and coordination.

- [ ] **Owner Notification Center** — Collect drafts awaiting review, pending decisions, operational impediments and proposed work in one owner view.

- [ ] **Owner Decisions Registry** — Record owner decisions, questions, rationale, dates and supersession against projects and work items for authorized agents to consult across sessions.

- [ ] Let the owner customize [MCP agent instructions](mcp-agent-instructions.md#862-storage-and-customization) with supplemental operating preferences. Preserve the versioned baseline, security controls, permissions and domain rules.

- [ ] Revisit the owner **To do** view across active projects, including in-progress work and high-priority open items with project links. Keep it separate from agent eligibility.

- [ ] Add a per-project **Board** with **Open**, **In progress**, and **Done** columns. Start with a status control on each card and evaluate drag-and-drop after trying the board.
- [ ] Add a per-project **Technical decision log** with a date, decision, rationale, and an optional link to a pull request or ADR for each entry.
- [ ] Visual roadmaps and milestones.
- [ ] Evaluate prototype work item fields for classification, roadmap phase, estimates, interest, impact, risks, open decisions, and evidence or results.
- [ ] Dashboards and progress metrics.
- [ ] Evaluate read-only GitHub integration for independent PR, branch and commit verification.
- [ ] Extend the isolated browser demo after initial release with fictional ranking explanations, dependencies, agents, assignments, checkpoints, revisions, history, draft PRs, monitoring and a simulated two-agent development workflow.
- [ ] Add Dependency Graph Visualization for the Owner. Highlight prerequisites, dependents and the paths supplying effective priority and urgency.
- [ ] Add Neglected Work Items so the Owner can identify long-eligible work that has never been selected. Keep scores and ordering unchanged.
- [ ] Add full work item field change history, including text edits, previous and new values, actor and UTC time. Dependency and lifecycle history ship with their respective initial increments.
- [ ] Add Owner-only Workspace Export after initial release. Package versioned JSON and a manifest in a private ZIP with original IDs, relationships, UTC timestamps, projects, items, dependencies, agents, assignments, checkpoints, submissions, revisions, transitions and proposals. Exclude credentials, hashes, session binding, private access configuration, secrets and diagnostics. Keep full database backup separate. Consider CSV later. No automatic import planned.
- [ ] Evaluate OpenTelemetry for interoperable metrics and tracing.
- [ ] Add configurable external Owner notifications, category and severity preferences, summaries and repeat limits.
- [ ] Evaluate independent availability monitoring for outages without artificial keep-alive traffic.
- [ ] Automate recurring operational maintenance progressively with bounded execution and evidence.
- [ ] Evaluate structured incident management if private reports and existing alerts become insufficient.
- [ ] Prioritize automated backup creation, independent encrypted transfer and verification after initial release, subject to supported provider interfaces, cost and credential approval.
- [ ] Evaluate capability-aware work selection to help agents identify feasible work by project access, tooling and test requirements while preserving ranking and agent choice.
- [ ] Integration with GitHub repositories and issues.
- [ ] Advanced search, tags, attachments, and notifications.
- [ ] Manual import/export and additional automation.

## Original assumptions to recheck

| Topic | Current decision / assumption | To verify |
| --- | --- | --- |
| Backend | ASP.NET Core Web API on .NET 10 | No changes planned for the MVP |
| Frontend | Angular on GitHub Pages | Published hash routes and repository base path |
| Database | SQL Server + EF Core (ADR-004) | Production database hosting, costs, and migration deployment |
| Persistence testing | xUnit + SQL Server Testcontainers (ADR-004) | CI compatibility and execution time as the test suite grows |
| HTTP API | Controllers, explicit DTOs, textual enums, Problem Details (ADR-005) | OpenAPI schema refinements before generated-client adoption |
| Task and bug modeling | Shared WorkItem entity (ADR-002) | Additional prototype fields deferred |
| API hosting | MonsterASP.NET | HTTPS, configuration, and deployed authentication |
| Access | Local owner account + interactive demo (ADR-007) | Verify hosted owner access |
| Migration | JSON import | Prototype data export support and format |

## Prioritization rule

Apply the [approved scope criteria](design-review.md#99-complexity-and-maintainability) before adding work to v1.0. For broader backlog prioritization, assess these outcomes.

1. **Data persistence and reliability**.
2. **Daily usability** for projects, tasks, and bugs.
3. **Security** of the personal account and demo.
4. **Code maintainability and verifiability**.
5. **Agent autonomy within owner-defined permissions**, including explainable work selection and review.

Features that do not directly contribute to these goals can wait until a later phase.
