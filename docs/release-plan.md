# Foundry release plan

Phase 10 approved 2026-12-25 · Target v1.0.0 · Technical validation pending

One stable release. Each intermediate version is a planning target for a usable increment. A milestone can span multiple pull requests. Tags, prereleases, publication and deployment require separate decisions. Set dates after feasibility evidence. The [roadmap](roadmap.md) tracks progress and backlog. Use this plan for scope and sequence.

## Milestones and exit criteria

All milestones are pending. Apply the relevant safety controls before enabling each capability, including during supervised trials. A later milestone completes coverage of controls already needed earlier.

| ID | Target | Scope | Demonstration required to exit |
| --- | --- | --- | --- |
| M0 | Unversioned experiments | Hosting, SQL, early PR CI, interactive and background transport probes, authentication selection, session transfer harness and restart tests. | Verify isolated access and finish [M0.6 — First Agent Pilot](implementation-plan.md#m06--first-agent-pilot) with eight tools, a supervised draft PR on a synthetic repository and a matching submission. No production qualification. |
| M1 | v0.1.0 | Project and item fields, seven states, completion criteria, requirements versions, dependencies, blocking, Owner assignments, history, timestamps, concurrency, protected deletion, reopening, cancellation and Angular editing. | The Owner manages real personal work across projects with verified persistence and lifecycle rules. |
| M2 | v0.2.0 | Personal ranking, Agent Eligible mode, both clocks, inheritance, impact, explanations, search, filters and pagination. | Prioritize the real backlog, including remaining Foundry work. Pass all [46 reference cases](ranking/README.md) and property checks. |
| M3 | v0.3.0 | Production MCP integration, consent, agent registration, project access modes, revocation, session isolation, reads, ranking, overview and initial instructions. | A real authorized client explains visible work and cannot read hidden projects or mutate work through read-only access. |
| M4 | v0.4.0 | Agent-owned assignments, explicit versioned resume, transfer history, atomic claims, capacity, leases, renewal, checkpoints, CodeAvailability, release, lazy expiration, recovery, history, replay, Owner revocation and Emergency Stop. | Safely claim, record progress, interrupt and recover work. Verify races and revocation before exposing writes. |
| M5 | v0.5.0 | [First Agent Delivery](design-review.md#first-agent-delivery), branch, implementation, checks, GitHub draft, submission, review, revisions, resubmission and external recovery. | On an isolated validation repository, demonstrate one real draft delivery through Owner review, merge and completion. Validate revision and recovery paths. |
| M6 | v0.6.0 | [Foundry Dogfooding](design-review.md#foundry-dogfooding) after implementing and verifying Tool 22, on the real repository through a separate stable instance under Owner supervision. | Complete at least three real Foundry items via reviewed draft PRs. Prefer different categories. Record friction and resulting improvements. |
| M7 | v0.7.0 | Complete configurable limits, proposal quotas, cooldown, occupancy, lifetime and Owner extensions, pause, suspension, rate and resource limits, anomaly detection, monitoring and administrative history. | Demonstrate simultaneous safeguards, monitoring and safe recovery under Owner control. |
| M8 | v0.8.0 | All 22 tools, proposals and review, cross-agent recovery, sustained sessions, consecutive work, handoff, final instructions and error handling. | Demonstrate the L3 workflow with a compatible real client. Pursue L4 separately. |
| M9 | v0.9.0 | Full functional, concurrency, security, migration, performance, compatibility, recovery, deployment, CI, demo and documentation checks. | Review evidence for all mandatory gates and applicable findings, then qualify a release candidate. |

## Real work and release gates

Use M1–M2 for Owner-managed work. Validate data protection and recovery before entrusting real data. Real repository writes begin only after M5, the [GitHub checklist](validation/github-access-checklist.md), verified backup and restore, and applicable safety checks. Use Owner-enabled items for ordinary documentation, tests, UI fixes and bounded application changes. Keep the [dogfooding restrictions](design-review.md#foundry-dogfooding) in force. A draft, an abandoned attempt or a synthetic test alone cannot count as completed work. Record item ID, reviewed PR, check results, Owner completion and lessons without credentials.

After M9, start with v1.0.0-rc.1 and repeat qualification after material changes. Release v1.0.0 only after all approved first-release commitments, [infrastructure gates](validation/infrastructure-matrix.md), applicable mandatory tests and at least one [qualified L3 client](mcp-client-compatibility.md) are verified. L4 is an ambition. Keep Owner control of review, merge and deployment. Keep the public demo isolated from private data.

Version the application independently of ranking v1.0, the unpublished MCP contract 1.0.0 and the protocol revision demonstrated by the client spike. Never infer client or hosting support from design approval.

## After v1.0

Keep graph visualization, neglected work, complete field history, custom instructions, capability-aware selection, export, backup automation, advanced notifications and analytics, demo evolution, automated GitHub integrations and other organizational enhancements in the [future backlog](roadmap.md#phase-4--future-enhancements-backlog-not-mvp). Manual backup, operational monitoring and agent-created GitHub drafts remain first-release requirements.

## Execution

Follow the [implementation plan](implementation-plan.md). The [design freeze](design-review.md#design-freeze) governs changes. If a feasibility result blocks a capability, record the affected decision and revisit it with the Owner before substituting a provider, changing scope or weakening an assumption.
