# ADR-010 — Hosting Strategy and Infrastructure Constraints

- **Status:** Accepted
- **Date:** 2026-12-25
- **Scope:** Angular, Foundry.Api, SQL Server and deployment boundaries

## Context

The public browser demo is deployed. Private hosting and MCP feasibility remain unverified. Extend the split hosting model in [ADR-007](007-owner-authentication.md) to the [remote MCP endpoint](008-mcp-server-architecture-and-transport.md) and [delegated authorization](009-mcp-authentication-and-authorization.md). A personal workspace needs low maintenance and predictable costs.

## Decision

Before any external hosting, including validation, require [host restrictions and full-history secret scanning](../hosting-validation.md#pre-hosting-checks). Keep this gate separate from ongoing pull request checks.

Keep Angular and the independent in-memory demo on GitHub Pages. Target one Foundry.Api deployment and one SQL Server database on free MonsterASP.NET, subject to validation. Use default HTTPS hostnames. Configure the explicit API origin and CORS externally. Keep REST, owner authentication and MCP in the modular monolith, with OpenIddict in-process if confirmed. Agents access GitHub independently.

Require no separate worker, scheduler, broker, distributed cache, gateway, orchestration platform, object store, agent database, dedicated MCP or OAuth service, or paid monitoring initially. Reassess additions only against measured needs.

### Portability

Keep provider APIs, hostnames, absolute server paths, connection strings and infrastructure parameters out of application logic. Separate application and deployment configuration. Preserve ConnectionStrings:FoundryDatabase. Document backup, restore and transfer procedures before operational use. Plan issuer, resource, client configuration and authorization transitions explicitly if hosts change. Record significant infrastructure changes in ADRs.

Adopt PublicEndpoints:ClientOrigin and PublicEndpoints:ApiOrigin as the sole canonical public origins. Remove Client:Origin during the migration and update tests, examples and deployment settings together. Reject obsolete or conflicting settings in environments requiring public origins. Keep local development rules separate. See the [infrastructure review](../design-review.md#98-infrastructure-and-operations).

### Restart safety

Persist projects, work items, dependencies, status history, agents, sessions, grants, session-to-grant associations, assignments with original and current sessions, [assignment versions and transfer history](011-agent-owned-assignments.md), leases, checkpoints, submissions, revisions, aging intervals, cumulative occupancy, idempotency records, operational budgets, suspensions and Emergency Stop. Protect necessary cryptographic keys separately from ordinary application data. No essential state may depend solely on process memory.

Reconstruct derived rankings, statistics, caches, connections, discovery metadata and request contexts as appropriate. Preserve applicable snapshot and replay guarantees. Restarts must never extend deadlines, reset abuse controls, duplicate claims, lose work or restore revoked authority.

### Request-driven operation

Compute ranking, aging and dashboards on demand. Evaluate expiration lazily, validate credentials on protected requests and check dependencies, claims, throttling and anomalies on relevant operations. Preserve the effective expiry instant for aging and occupancy even if reconciliation occurs later. Respect read-side monitoring rules. Bound opportunistic cleanup or use explicit maintenance. Arrange time-driven tasks such as backups separately. Never depend on continuous uptime or artificial keep-alive traffic.

### Cost and exit criteria

Target zero incremental monthly cost. Prefer free or already included services, then justified one-time costs before recurring charges. Use no purchased domain initially. Discuss card requirements and obtain explicit Owner approval before any new cost or paid activation. Document free-tier limits. Preserve security and avoid disproportionate complexity for marginal savings.

Confirm the provider only after [validation](../validation/README.md). Document acceptable secondary limitations. Optimize and retest remediable memory issues. Reject insufficient persistence or inadequate key protection. Reassess availability incompatible with leases and evaluate another host for unresolved MCP incompatibility. No migration or paid upgrade is authorized by this decision.

## Qualification and exit (8.9.10)

Use [infrastructure gates I1–I8 and milestones IM1–IM4](../validation/infrastructure-matrix.md) independently of client qualification. Review [costs](../operations/infrastructure-costs.md) quarterly and maintain the [dependency inventory](../operations/infrastructure-dependencies.md). Test Free first and evaluate Premium Single first if needed. No provider is qualified yet.

Follow the [E1–E4 exit strategy](../operations/provider-migration.md). Maintain one writable installation. Compare an external activation identifier with ActivationId in the environment marker and record ActivatedAt. Explicitly isolate the old writer. Where feasible keep a disabled fallback for seven days and reconcile later writes before any rollback. Require a Go decision and separate Owner release authorization.

## Consequences and alternatives

Split hosting preserves demo availability and independent frontend delivery while requiring explicit cross-origin configuration. Unified private hosting could simplify browser origins but couples deployments. Alternative managed hosting remains an exit option. Self-hosting adds operational responsibility for availability, updates, networking and recovery.
