# Foundry design review

Phase 9 · Closed 2026-12-25 · **Design Approved — Technical Validation Pending**

## 9.1. Scope and method

Review Foundry as a personal development workspace for AI agents, a learning project and a portfolio demonstration. Assess functional correctness, consistency, completeness, feasibility, security, reliability, testability, maintainability, cost, scope, learning and portfolio value against the [approved design](agent-workspace.md) and current implementation.

Discuss and obtain Owner approval before revising accepted decisions. Keep new features outside this review except necessary correctness or security gaps. Record alternatives without changing release scope. Reserve ADRs for significant architectural decisions.

| Section | Review | Status |
| --- | --- | --- |
| 9.1 | Scope, criteria and register | Approved |
| 9.2 | Product vision and scope consistency | Approved |
| 9.3 | Domain model and data integrity | Approved |
| 9.4 | Ranking algorithm | Approved |
| 9.5 | Agent workflow and concurrency | Approved |
| 9.6 | MCP contracts | Approved |
| 9.7 | Security and authorization | Approved |
| 9.8 | Infrastructure and operations | Approved |
| 9.9 | Complexity and maintainability | Approved |
| 9.10 | Final assessment, resolutions and outstanding decisions | Approved |

### Classification

Critical blocks affected implementation until security, integrity or fundamental feasibility is addressed. High requires resolution before the affected increment. Medium requires a planned correction. Low can be handled during documentation consolidation. These levels are independent of validation priorities P0–P3.

Categories are Contradiction, MissingRule, Ambiguity, SecurityRisk, FeasibilityRisk, ComplexityRisk, DocumentationDrift and ImplementationGap. A planned feature absent from current code warrants a finding only when it needs a decision, migration or compatibility handling.

Keep stable sequential REV identifiers. Open means identified, UnderReview means active discussion, ResolutionApproved records agreement and Resolved requires verified alignment. Deferred needs a revisit point, AcceptedRisk needs explicit Owner acceptance and Dismissed needs evidence. Preserve the rationale and verification for each disposition.

## Findings register

| ID | Severity | Category | Review | Status |
| --- | --- | --- | --- | --- |
| REV-001 | High | Contradiction | 9.5–9.6 | ResolutionApproved |
| REV-002 | High | Contradiction | 9.6 | ResolutionApproved |
| REV-003 | Critical | FeasibilityRisk | 9.6–9.7 | ResolutionApproved |
| REV-004 | Medium | Ambiguity | 9.8 | ResolutionApproved |
| REV-005 | High | MissingRule | 9.3 | ResolutionApproved |
| REV-006 | High | ComplexityRisk | 9.2 and 9.9 | ResolutionApproved |
| REV-007 | High | SecurityRisk | 9.7 | ResolutionApproved |
| REV-008 | High | MissingRule | 9.3–9.4 | ResolutionApproved |
| REV-009 | Low | DocumentationDrift | Phase 11 | Resolved |
| REV-010 | High | MissingRule | 9.3 | ResolutionApproved |
| REV-011 | Medium | Ambiguity | 9.3 | ResolutionApproved |
| REV-012 | High | MissingRule | 9.3 | ResolutionApproved |
| REV-013 | Medium | MissingRule | 9.3 | ResolutionApproved |
| REV-014 | High | Contradiction | 9.3 | ResolutionApproved |
| REV-015 | Medium | MissingRule | 9.3 | ResolutionApproved |
| REV-016 | Medium | MissingRule | 9.3 | ResolutionApproved |
| REV-017 | High | MissingRule | 9.3 | ResolutionApproved |
| REV-018 | Medium | Ambiguity | 9.4 | ResolutionApproved |
| REV-019 | Medium | Contradiction | 9.4 | ResolutionApproved |
| REV-020 | Medium | ComplexityRisk | 9.4 | ResolutionApproved |
| REV-021 | Medium | MissingRule | 9.4 | ResolutionApproved |
| REV-022 | Medium | ImplementationGap | 9.4 | ResolutionApproved |
| REV-023 | High | MissingRule | 9.5 | ResolutionApproved |
| REV-024 | High | Ambiguity | 9.5 | ResolutionApproved |
| REV-025 | High | MissingRule | 9.5 | ResolutionApproved |
| REV-026 | High | FeasibilityRisk | 9.5 | ResolutionApproved |
| REV-027 | Medium | ComplexityRisk | 9.5 | ResolutionApproved |
| REV-028 | Medium | ImplementationGap | 9.5 | ResolutionApproved |
| REV-029 | Medium | Contradiction | 9.6 | ResolutionApproved |
| REV-030 | Medium | ImplementationGap | 9.6 | ResolutionApproved |
| REV-031 | High | SecurityRisk | 9.7 | ResolutionApproved |
| REV-032 | High | SecurityRisk | 9.7 | ResolutionApproved |
| REV-033 | Medium | Ambiguity | 9.8 | ResolutionApproved |
| REV-034 | High | FeasibilityRisk | 9.8 | ResolutionApproved |
| REV-035 | High | ComplexityRisk | 9.9 | ResolutionApproved |

### REV-001 — Operational modes

[Session contracts](mcp/identity-and-session.md) and [overview](mcp/workspace-overview.md) previously exposed only Normal and Maintenance. [Operations](operations/monitoring.md) distinguishes Operational, Draining, Maintenance and Recovery. Define the mapping, timing fields and denied calls for each state. Verify agents can distinguish allowed completion from blocked operations without exposing private recovery details.

### REV-002 — Permissions and current availability

Tool 01 previously described capabilities using Normal mode and scopes while [storage protection](mcp-tools.md#storage-protection) blocks new work even in an otherwise operational workspace. Distinguish permissions, current availability, item eligibility and final atomic checks. Compare capability responses with actual outcomes under simultaneous restrictions.

### REV-003 — Agent trust and operational session context

The original confidentiality requirement is superseded by [ADR-011](decisions/011-agent-owned-assignments.md). Owner accepts shared trust between conversations of one agent. Verify authorization boundaries and stale-context rejection in Gate B. No client qualification is implied.

### REV-004 — Frontend origin configuration

[Program.cs](../src/Foundry.Api/Program.cs) reads Client:Origin while [the target design](agent-workspace.md#894-domains-https-and-network-configuration) uses PublicEndpoints:ClientOrigin. Define one authoritative setting and a transition for existing installations. Test missing, conflicting and invalid origins.

### REV-005 — Existing work in progress

The [current enum](../src/Foundry.Domain/Enums/WorkItemStatus.cs) includes Open, InProgress and Done. The seven-state lifecycle requires assignment consistency. Use a clean development setup for test-only data. For populated upgrades use [explicit imported Owner assignments and technical dates](agent-workspace.md#work-item-integrity-and-migration). Verify populated upgrades, historical IDs and eligibility.

### REV-006 — First release complexity

The [roadmap](roadmap.md) combines delivery, coordination, security, monitoring, recovery and administration. Determine whether simultaneous implementation delays meaningful end-to-end feedback. Separate feasibility evidence, first useful workflow and release obligations. Retain all approved commitments until explicit scope decisions in Phase 10.

### REV-007 — Effective GitHub authority

Foundry cannot prevent external writes using independent credentials. Apply the three enforcement categories below and verify actual client and repository restrictions per configuration before claiming enforceable protections.

### REV-008 — Personal ranking

Agent-only eligibility excluded manual work. Approved distinct Owner and agent eligibility and aging with the Agent Eligible filter. Verify interval persistence, inheritance, impact and ties in 9.3–9.4 before closing.

### REV-009 — Original MVP terminology

Resolved in Phase 11. The [README](../README.md), [roadmap](roadmap.md), [repository instructions](../AGENTS.md) and [handoff](development-context.md) distinguish the original Owner MVP from the approved [agent release](release-plan.md). Agent-created GitHub drafts are in scope. Automated integration remains future work. The Phase 9 closeout snapshot below preserves the original disposition.

### REV-010 — Active assignment consistency

Concurrent claims could create multiple open assignments. Approved filtered uniqueness and atomic transitions. Verify simultaneous claims on one item and by one session across items, expired leases and rollback after a history write failure.

### REV-011 — Timestamp semantics

Activity could obscure the last actual edit or transition. Separate UpdatedAt and StatusChangedAt. Verify an edit, transition, renewal, checkpoint and repeated command independently.

### REV-012 through REV-017 — Domain review outcomes

See sections 9.3.7–9.3.10 for decisions and verification targets.

## Evidence and resolutions

Initial static review checked 20 example requests and 21 results against their respective draft JSON schemas. All 41 passed. This does not establish semantic correctness, runtime behavior or real-client compatibility. Section 9.2 approved directions for REV-007 and REV-008. Verification remains pending.

## 9.2. Product vision and scope consistency

**Development Workspace for AI Agents**

Foundry is a personal development workspace for AI agents. It helps the owner organize software projects, prioritize work and coordinate AI-assisted development through MCP, while retaining human control over requirements, reviews and final decisions.

All eight objectives remain represented: personal projects, MCP access, discovery, global ranking, free selection, autonomous development, GitHub draft delivery and Owner acceptance. The agent or its environment initiates execution. Foundry coordinates work. Agents implement and verify in their environment, GitHub stores code and hosts reviews, and the Owner controls requirements, review and completion. Ranking, pending revisions and recoverable work remain separate choices without a forced global order. Preserve manual use, demo isolation, L3 release readiness and L4 as the autonomy goal.

- Foundry-Enforced covers visibility, permissions, claims and state transitions.
- Environment-Enforced covers demonstrated restrictions in clients, tools and repository settings.
- Instruction-Governed covers expected behavior such as commit quality and any externally prohibited action lacking technical enforcement. Verify overlapping controls individually.

Keep multi-user SaaS, registration, teams, billing, agent marketplace, model hosting, backend execution of project code, internal orchestration, general chat, IDE features, GitHub or Jira replication, managed-project deployment, autonomous approval or merge and competitive agent scoring outside scope.

Review core value, essential enablers, operational safeguards, operational experience and future enhancements separately. No release commitments moved.

## 9.3. Domain model and data integrity

Sections 9.3.1–9.3.6 approved. See [persistence and migration](agent-workspace.md#work-item-integrity-and-migration) and [aging](ranking-algorithm.md#63-aging). Verification remains pending.

### 9.3.1–9.3.2. Lifecycle and assignment invariants

| WI-INV | Required behavior |
| --- | --- |
| WI-INV-01 | Each item belongs to exactly one project. |
| WI-INV-02 | Only defined states may be stored. |
| WI-INV-03 | Only InProgress permits an active assignment. |
| WI-INV-04 | After expiration reconciliation every InProgress item has exactly one active assignment. |
| WI-INV-05 | Ended assignments never reopen. |
| WI-INV-06 | Done cannot be claimed until reopened. |
| WI-INV-07 | Cancelled cannot be claimed until restored. |
| WI-INV-08 | Proposed and Rejected never enter ranking. |
| WI-INV-09 | Blocked items cannot begin ordinary claims. |
| WI-INV-10 | Completion requires all prerequisites Done. |
| WI-INV-11 | Submission ends the single active assignment. |
| WI-INV-12 | Every actual transition appends history. |
| WI-INV-13 | History and transition commit or roll back together. |
| WI-INV-14 | Agents cannot mark work Done. |
| WI-INV-15 | At most one revision request is pending per item. |

### 9.3.3–9.3.5. Dates, stored values and migration

Apply REV-005, REV-010 and REV-011 together. Test a fresh database and an isolated populated fixture covering all three original numeric states, archived projects and missing historical dates. Verify imported Owner work consumes no agent capacity.

### 9.3.6. Eligibility invariants

| AGE-INV | Required behavior |
| --- | --- |
| AGE-INV-01 | Elapsed and accumulated time stay nonnegative. |
| AGE-INV-02 | Each clock has at most one running interval. |
| AGE-INV-03 | Repeated pause adds no time. |
| AGE-INV-04 | Repeated resume preserves the start instant. |
| AGE-INV-05 | Agent time runs only while Owner time runs. |
| AGE-INV-06 | At a common instant Owner elapsed time is at least agent elapsed time. |
| AGE-INV-07 | Only scoring saturates at 90 days. |
| AGE-INV-08 | Ties use uncapped elapsed time. |
| AGE-INV-09 | Edits preserving eligibility leave intervals unchanged. |
| AGE-INV-10 | Reopening Done or restoring Cancelled resets both clocks. |

Review fractional interval boundaries and ranking effects under REV-008 in 9.4.

### 9.3.7. Dependency integrity

Apply the [graph constraints and edit rules](agent-workspace.md#dependency-integrity). Coordinate writes per project. Keep graph traversal and state validation in domain and application logic. Use relational constraints for endpoint integrity.

### 9.3.8. Historical integrity and deletion

Apply [restricted individual deletion, archive recovery and immutable history](agent-workspace.md#retention-and-deletion). Include dependency history immediately. Full field history remains a [future enhancement](roadmap.md).

### 9.3.9. Domain boundaries and consistency

Keep Project (configuration and lifecycle), WorkItem (requirements, state, ratings and aging), Agent (identity and limits), AgentSession (session lifecycle), WorkItemAssignment (lease and closure) and AgentAuthorization (consent and access) as separate aggregate boundaries. Query history separately with pagination. Avoid loading entire collections for single-record operations.

Domain owns invariants, transitions, aging and scoring. Application coordinates shared REST and MCP use cases and policies. Infrastructure implements queries, transactions, locking and persistence. Api authenticates, adapts transports and translates errors. Angular presents Owner interactions.

Commit each claim, release, submission, completion, reopening, dependency change, archive and suspension atomically with all affected records, capacity checks, recovery, clocks and history. Respect the different suspension modes. Use SQL Server rowversion on the six mutable aggregate roots alongside transaction and uniqueness guarantees. Reject stale writes and require a fresh read under the applicable contract. Keep immutable history free of rowversion. Test renewal contention.

Use .NET TimeProvider for one authoritative UTC instant per operation. Reconcile elapsed deadlines before validation and retain the actual deadline for deferred expiration events.

### 9.3.10. Domain review findings

| Finding | Approved resolution and pending verification |
| --- | --- |
| REV-012 — Concurrent cycles | Serialize graph edits. Race opposite links and concurrent additions at the limit. |
| REV-013 — Editing dependencies | Test both endpoint state matrices and confirmation before blocking active work. |
| REV-014 — History loss | Restrict deletion. Test pristine items, historical references and project deletion rollback. |
| REV-015 — Archive recovery | Close Owner work and preserve pending revisions. Restore without resurrecting assignments. |
| REV-016 — Link traceability | Append link events. Verify historical IDs after removal. |
| REV-017 — Stale writes | Test competing Owner edits and agent claims. Reject stale updates without partial changes. |

All fourteen final decisions approved. Implementation verification remains pending.

## 9.4. Ranking algorithm

### 9.4.1. Mathematical correctness and score distribution

Retain [configuration C](ranking-algorithm.md) and v1.0. Zero remains selectable. Accept starvation and keep future Neglected Work Items separate from scoring.

| ID | Property with other inputs fixed |
| --- | --- |
| RANK-INV-01 | Scores stay within 0–100 inclusive. |
| RANK-INV-02 | Higher effective priority cannot reduce score. |
| RANK-INV-03 | Higher effective urgency cannot reduce score. |
| RANK-INV-04 | Higher project priority cannot reduce score. |
| RANK-INV-05 | More eligible time cannot reduce score. |
| RANK-INV-06 | Higher impact cannot reduce score. |
| RANK-INV-07 | Lower difficulty cannot reduce score. |
| RANK-INV-08 | For shared candidates with the same graph and instant, Owner score is at least Agent score. |
| RANK-INV-09 | New claims leave historical claim scores unchanged. |
| RANK-INV-10 | Data, visibility, mode, instant and version determine rank uniquely. |

### 9.4.2. Owner and agent ranking

Switching modes recomputes eligibility, age, scores and order. Agent time is global and continues through operational pauses when intrinsic eligibility holds. For equal base scores of 40, A with 81 Owner days and zero Agent days beats B with 18 days on both clocks in Owner mode only. After another 90 eligible days both score 50 in each mode. Uncapped time preserves the opposite orders.

### 9.4.3. Aging integrity and time precision

Tick accumulation supersedes the whole-second storage decision in 9.3.6. Preserve full UTC evaluation precision and expose integral elapsed seconds.

| ID | Required behavior |
| --- | --- |
| AGE-INV-11 | Splitting a continuous interval preserves total time. |
| AGE-INV-12 | Pausing and resuming at the same instant loses no time. |
| AGE-INV-13 | Preserve fractional seconds internally. |
| AGE-INV-14 | Convert the combined duration to seconds once. |
| AGE-INV-15 | Identical inputs at the same instant produce identical results. |

All twelve decisions approved.

### 9.4.4. Priority and urgency inheritance

Use [independent maxima](ranking-algorithm.md#62-inheritance) through Open, InProgress and InReview dependents, including manual and blocked work. Use direct contributors and recursive item inspection with the existing 22 tools. Defer graph visualization to the roadmap.

| ID | Required behavior |
| --- | --- |
| RANK-INV-11 | Effective priority never falls below original priority. |
| RANK-INV-12 | Effective urgency never falls below original urgency. |
| RANK-INV-13 | Different sources can supply each maximum. |
| RANK-INV-14 | Multiple paths to one source never multiply inheritance. |
| RANK-INV-15 | Excluded states stop propagation. |
| RANK-INV-16 | Inheritance preserves original ratings. |

### 9.4.5. Unblocking impact

Retain [quadratic weighting](ranking-algorithm.md#64-weighted-fractional-unblocking). Allow explicit transitive shortcuts with an Owner warning in the first dependency UI. Verify the [reference graphs](ranking-algorithm.md#dependency-reference-cases) including reopening.

| ID | Required behavior |
| --- | --- |
| RANK-INV-17 | Each participating direct dependent contributes once. |
| RANK-INV-18 | Count all unfinished prerequisites in the denominator. |
| RANK-INV-19 | Indirect dependents contribute no direct impact. |
| RANK-INV-20 | Impact adds at most ten points. |
| RANK-INV-21 | Preserve uncapped raw impact for ties beyond four units. |
| RANK-INV-22 | Both modes use identical inheritance and impact on the same graph. |

All fourteen decisions approved. REV-008 remains pending verification.

### 9.4.6. Tie-breaking and determinism

REV-018 addresses hidden impact digits. Keep the [nine criteria](ranking-algorithm.md#65-ordering), fixed decimal operations and one immutable evaluation context. Verify shuffled reads, midpoint rounding and final ID ties.

| ID | Required behavior |
| --- | --- |
| RANK-INV-23 | Official two-decimal score sorts first. |
| RANK-INV-24 | Hidden score digits never break ties. |
| RANK-INV-25 | Compare official six-decimal uncapped impact. |
| RANK-INV-26 | Use one UTC instant per evaluation. |
| RANK-INV-27 | Database row order cannot affect results. |
| RANK-INV-28 | Ranks are unique and consecutive. |

### 9.4.7. Ranking visibility and authorization

REV-019 reconciles intrinsic eligibility with a missing individual rank in [Tool 08](mcp/work-item-discovery.md#08-get_work_item). Follow the [evaluation pipeline](ranking-algorithm.md#evaluation-and-visibility). Verify combined exclusions and visibility changes in both directions. Cross-cutting operational policy remains under REV-001.

| ID | Required behavior |
| --- | --- |
| RANK-INV-29 | Hidden projects cannot affect visible scores, ranks or counts. |
| RANK-INV-30 | Optional filters preserve scores. |
| RANK-INV-31 | Individual restrictions preserve intrinsic eligibility and age. |
| RANK-INV-32 | Claim rank ignores filters and pagination. |
| RANK-INV-33 | Invalidate snapshots when their authorized perimeter changes. |
| RANK-INV-34 | Never recalculate historical rank observations. |

All fourteen decisions approved. The final review follows.

### 9.4.8. Performance and scalability

Adopt the [execution strategy](ranking-algorithm.md#execution-strategy). Preliminary server-side P95 targets in milliseconds:

| Scenario | 1,000 items | 10,000 items |
| --- | --- | --- |
| Full in-memory engine | 50 | 250 |
| API including SQL | 500 | 1,500 |
| Claim with rank history | 1,000 | Unspecified |

Target 300 ms for a subsequent 20-item snapshot page. Measure cold and warm runs, database, compute, serialization, total server time and peak memory separately. Dataset sizes are test points, not product limits.

An exploratory in-memory C# probe used two layers of equal size, Open items, fixed project priority and difficulty, prebuilt adjacency and known topological order. It timed propagation, fractional impact, decimal scoring and sorting after two warm-ups. Median of eleven local runs, in milliseconds:

| Items | Edges | Candidates | Median ms |
| --- | --- | --- | --- |
| 1,000 | 2,000 | 500 | 0.30 |
| 10,000 | 20,000 | 5,000 | 3.25 |
| 50,000 | 100,000 | 25,000 | 22.80 |
| 10,000 | 250,000 | 5,000 | 13.34 |

These observations exclude graph construction, SQL, expiration, authorization, contention, serialization and network costs. No production targets or hosting qualification follow from this probe.

Tie fixture for REV-018: unfinished counts (9, 44) and (12, 13) give distinct internal impacts that both round to 0.012862. With base 40 and no age both scores are 40.03. With equal remaining keys the lower ID wins even when its internal impact is lower.

For REV-019 the draft schema accepted each exclusion and both together with null ranking. It rejected duplicates and unknown values. Runtime semantics remain unverified.

### 9.4.9. Simulations and edge cases

Use [six versioned suites](ranking/README.md) with deterministic unit tests, seeded xUnit property tests, SQL Server Testcontainers integration tests and performance runs at 100, 1,000, 10,000 and 50,000 items. Include chains, diamonds, shared dependencies, wide fan-out and 50 prerequisites. Exercise clock resets, project priority changes, snapshot revocation, retries and competing claims. Keep seed and failing inputs reproducible.

### 9.4.10. Ranking assessment

Approve v1.0 without formula changes. REV-020 requires claim profiling and comparator equivalence before optimization. REV-021 requires controlled graph failure and private monitoring. REV-022 adds versioned vectors pending production engine verification. Database, concurrency and hosting qualification remain open.

| ID | Required behavior |
| --- | --- |
| RANK-INV-35 | An incomplete graph never yields a partial ranking. |
| RANK-INV-36 | Reject cycles before returning results. |
| RANK-INV-37 | A targeted rank matches the equivalent full ranking. |
| RANK-INV-38 | Pure evaluation never mutates persistent state. |
| RANK-INV-39 | Each version identifies stable rules and reference vectors. |
| RANK-INV-40 | Node and edge loading order cannot change results. |

## 9.5. Agent workflow and concurrency

All fourteen decisions approved. Keep seven states and 22 tools.

### 9.5.1–9.5.4. Sessions, claims and deadlines

REV-023 requires atomic session admission across grants and atomic agent, session and item capacity checks. First valid transition wins, including Owner races. Same-session confirmation never duplicates an assignment. Independent claims may proceed concurrently.

REV-024 uses the authoritative transactional instant. Validity includes ClaimedAt and excludes effective expiry. Reconcile elapsed deadlines before mutation. Checkpoints must precede closure. Release, submission and expiration cannot produce multiple terminal outcomes. Revocation closes even a renewed lease.

### 9.5.5–9.5.7. Interventions, retry and delivery

REV-025 preserves assignments across rating edits, changed requirements and confirmed new blockers. Enforce [current requirements at submission](mcp-tools.md#requirements-concurrency). Disabling item or project access, archiving, relevant grant revocation or explicit revocation triggers affected agent recovery. Cancellation closes work for that cycle.

Reauthorize before replay. Preserve original successful observations without restoring expired powers. Never repeat charges, renewals, checkpoints, proposals, releases or submissions. Keep authorized session start and closure exceptions.

REV-026 separates GitHub delivery from SQL. Save checkpoints before publication, recheck authority before push and draft creation, then record available branch, commit and PR evidence promptly. Reconcile GitHub and Foundry before retrying. Reuse matching drafts. No automatic external rollback.

### 9.5.8–9.5.10. Transactions and verification

REV-027 uses short transactions. Coordinate necessary global controls, agents and grants, sessions, projects, items, assignments and related records in consistent order, ascending ID within each type. Verify physical lock order during persistence design. Avoid global serialization, external calls and user waits inside transactions. Allow at most three total attempts for transient technical failures only when idempotent and prior outcome established. Revalidate each attempt. Never automatically retry business conflicts or uncertain commits.

REV-028 defines [30 planned scenarios](validation/workflow-concurrency.md) with synchronized SQL Server tests and controlled time. All six findings await implementation verification.

## 9.6. MCP contracts

REV-001 and REV-002 adopt the [mode matrix and separate permissions and availability](mcp-tools.md#operational-availability). REV-029 aligns every effective assignment deadline including lifetime. REV-030 requires future MCP CI checks for unique names, input and result schemas, example validation, enum and error catalog consistency, scopes, version compatibility, live replay authority, response limits and accurate availability under combined restrictions. Retain 22 tools and unpublished contract 1.0.0.

## 9.7. Security and authorization

Apply [Gate B](mcp-client-compatibility.md#885-operational-session-context) under ADR-011. REV-007 retains Foundry-Enforced, Environment-Enforced and Instruction-Governed controls with the [repository checklist](validation/github-access-checklist.md).

REV-031 adopts the [untrusted content policy](mcp-agent-instructions.md#untrusted-content-policy). REV-032 requires [authorization precedence](mcp-tools.md#authorization-sequence) and transactional revalidation against revocation. Keep replay, visibility and assignment checks independent. Verify with [30 planned scenarios](validation/security-authorization.md). All sixteen design decisions approved. Runtime evidence remains pending.

## 9.8–9.9. Infrastructure and complexity

All sixteen decisions approved. Keep the [ADR-010 architecture](decisions/010-hosting-strategy-and-infrastructure-constraints.md) subject to technical qualification.

### 9.8. Infrastructure and operations

REV-004 adopts PublicEndpoints:ClientOrigin and PublicEndpoints:ApiOrigin. Remove Client:Origin with the configuration, documentation and test migration. Verify obsolete, conflicting, missing and malformed settings at startup while preserving local development behavior. The current API still reads the old key.

Run technical spikes in order. Record results independently from design approval.

1. Hosting fundamentals and SQL connectivity.
2. Remote MCP transport with a real client.
3. OAuth consent and OpenIddict compatibility.
4. OAuth-bound public session IDs, same-agent transfer and stale-write rejection.
5. Persistence across process recycling.
6. Resource consumption under realistic load.
7. End-to-end delivery on a dedicated test repository.
8. Backup and recovery rehearsal.

Revisit the affected decision immediately if any of the first four fails. Prefer configuration fixes, implementation optimization, compatible free alternatives and then affordable hosting. Require explicit Owner approval before any cost. Preserve security, integrity and reliability throughout.

REV-033 distinguishes general hosting P95 targets from dataset-specific regression targets. REV-034 requires the [cross-cutting restart scenario](hosting-validation.md#application-recycling). Verify durable application state and protected key material independently. Recompute current scores and transient calculations on demand.

### 9.9. Complexity and maintainability

REV-006 adopts progressive vertical increments. Use technical spikes, personal workspace, personal ranking, read-only MCP, assignments, delivery, controlled autonomy and release qualification as the planning sequence. Preserve every first-release commitment until explicit scope decisions in Phase 10. Keep initial Angular views focused on lists, forms, item details, ranking explanations, history, operational controls, a basic dashboard and sensitive confirmations.

Keep the modular monolith, dedicated use cases, EF Core, SQL Server, local Angular state, shared API host and lazy expiration. Exclude microservices, event sourcing, brokers, Redis, external distributed locks, dedicated CQRS infrastructure, mediator frameworks, generic repositories, external workflow engines, mandatory scheduling, a separate ranking service, internal model orchestration and global Angular state unless a concrete need justifies reconsideration.

Admit new first-release proposals only when needed for core delivery, security or integrity, interruption recovery, Owner control or a demonstrated usage problem. Record other ideas in the backlog. This screen does not remove existing commitments.

### First Agent Delivery

REV-035 introduces an intermediate supervised milestone. Use an isolated environment, dedicated validation repository, at least one compatible real client, real OAuth and verified agent isolation and session transfer. Meet applicable safety and validation gates before external writes.

The Owner creates a project, links the repository and prepares several items. An authorized agent starts a session, consults ranking v1.0, selects an item, claims it atomically under a live lease, develops and checks the change, saves a checkpoint, opens a real GitHub draft PR and submits it in Foundry. The Owner reviews, merges and completes the item manually.

Retain sanitized evidence of the session, selection, assignment, checkpoint, PR, submission and Owner decision. Reuse matching evidence for [client validation](mcp-client-compatibility.md). A single delivery does not establish L3 qualification, authorize unattended work or constitute a release. Full administrative UI completion is not a prerequisite for this demonstration.

## 9.10. Final design assessment

All twelve decisions approved. Phase 9 is closed. **Design Approved — Technical Validation Pending** applies to the agent workspace. The product, lifecycle, ranking, workflow and preliminary contracts are coherent enough for release planning. Technical validation, implementation and release qualification are separate milestones. Authentication, real client behavior, hosting, operational reliability and costs still require evidence.

The register contains 35 findings (one Critical, 18 High, 15 Medium and one Low). The Owner approved resolutions for 33, pending verification. At closeout REV-003 remained open pending the confidential binding spike. REV-009 was deferred to Phase 11 documentation consolidation.

The current register has 34 approved resolutions pending verification and one resolved finding (REV-009). [ADR-011](decisions/011-agent-owned-assignments.md) supersedes the original REV-003 requirement. Verify operational session context under Gate B before qualification.

### Foundry Dogfooding

After [First Agent Delivery](#first-agent-delivery) on a dedicated validation repository, use the stable Owner-controlled instance to coordinate supervised changes to Foundry itself. Start with ordinary documentation, additional tests, UI fixes, Angular components and bounded application features. Ranking, database migrations and MCP contracts require explicit supervision. Initially exclude authentication, authorization, agent safeguards, CI/CD, deployment and secret management.

The Owner selects work with IsAgentEnabled and checks [repository authority](validation/github-access-checklist.md). Item selection alone cannot restrict file access. Review actual diffs and environmental controls. Keep the running instance isolated from development changes and deny direct agent modification of that instance. Require a draft PR, automated checks, Owner review, Owner approval and merge, then controlled deployment. Dogfooding does not grant unattended authority.

### Design freeze

Use the approved design as the baseline for Phase 10 release scope and milestones. Reopen decisions for demonstrated spike incompatibilities, security or integrity issues, implementation contradictions, explicit Owner decisions or concrete dogfooding needs. Route other ideas to the backlog. Preserve release commitments until the Owner explicitly changes them.
