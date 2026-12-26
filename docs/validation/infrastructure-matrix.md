# Infrastructure qualification

Keep provider evidence separate from [client levels](compatibility-matrix.md). Reuse the [285 scenarios](scenario-catalog.md) and direct evidence such as cost reviews and cutover drills. The groups below guide selection. Link exact scenario IDs, configuration, date, limitations and sanitized run evidence when evaluating each gate.

| Gate | Mandatory evidence | Relevant groups | MonsterASP.NET Free |
| --- | --- | --- | --- |
| I1 Hosting | Runtime, deployment, SQL, external configuration, persistence, restart, essential diagnostics | HV, DV | Inconclusive (M0.1 hosted deployment, authenticated SQL and IIS recycle observed) |
| I2 Network | Actual remote HTTPS, REST, CORS, MCP, JSON, discovery, OAuth PKCE, headers and size limits. SSE if required | HV, TR, AU | Inconclusive (HTTPS, REST and the [M0.2 Streamable HTTP probe](runs/2026-12-26-monsterasp-m02-002.md) were observed. OAuth PKCE and wider network checks remain open.) |
| I3 Security | Protected secrets and ring, separation, isolation, revocation, redaction, rotation, recovery and safe startup failure | KM, AU, SB, OM | NotEvaluated |
| I4 Persistence | Fresh install and upgrade, migrations, integrity, concurrency, leases, history, idempotency, marker, restart and controls | DR, RR, TC, HV | Inconclusive (initial migrations, marker and project and session persistence after IIS recycle observed) |
| I5 Capacity | [Hosting budgets](../hosting-validation.md#capacity-and-performance-targets), database growth, three agents targeted, five preferred, reliable deadlines under load | HV, OM, RR | NotEvaluated |
| I6 Delivery and recovery | Demonstrate release, upgrade, active assignments, maintenance, rollback, downloaded backup, isolated SQL and application restore, reconciliation and measured RPO/RTO | DV, DR, KM | NotEvaluated |
| I7 Operations | Diagnostics, correlation, alerts, storage, certificates, backup health, audit, runbooks and partial outages | OM, HV, DR | NotEvaluated |
| I8 Sustainability | Verified initial, recurring and renewal costs, terms, limits, independent copies, transfer feasibility, recovery materials, approved costs and exit plan | HV, DR, cost register and migration evidence | Inconclusive for validation. Published terms exclude production. |

Overall fitness for synthetic validation is **Inconclusive**. Release decision is **Pending**. The [M0.1 preflight](runs/2026-12-26-local-m01-001.md) records the local observations and provider documentation. The [pre-hosting run](runs/2026-12-26-local-m01-002.md) records Identity remediation, host filter verification and the history scan. The [first hosted run](runs/2026-12-26-monsterasp-m01-001.md) records partial evidence and open checks. Apply [risk and repetition rules](README.md). Require applicable P0 and necessary P1 passes, explicit acceptance of documented P2 limitations and evidence for all mandatory gates. P3 is optional. Suitable means all essentials pass, SuitableWithLimitations adds accepted constraints, Unsuitable requires confirmed mandatory incompatibility and Inconclusive covers missing evidence. No aggregate score.

## Milestones and waves

- Wave 0 checks plan, price, HTTPS, storage and credential custody. Wave 1 demonstrates deployment, .NET, SQL, MCP and OAuth for IM1 Hosting Feasibility.
- Wave 2 verifies grant-bound sessions, key persistence, restart and isolation for IM2 Secure MCP Hosting.
- Wave 3 verifies resource usage, concurrency and migrations. Wave 4 adds compatible delivery, monitoring and backups for IM3 Operational Readiness.
- Wave 5 verifies continuity, recovery, maintenance and portability for IM4 Production Readiness. Include I8 evidence before release.

## Release checklist

- [ ] Verify release scope, application acceptance tests and at least one L3 client with end-to-end draft PR delivery.
- [ ] Pass mandatory infrastructure gates without unresolved applicable P0 failures. Verify Owner and OAuth authentication, isolation, revocation, grant-bound sessions and recovery.
- [ ] Verify migrations, integrity, independent backup, actual restore, key persistence, rotation and recovery.
- [ ] Demonstrate deployment and rollback, diagnostics, alerts and documented maintenance.
- [ ] Verify [costs](../operations/infrastructure-costs.md), [dependencies](../operations/infrastructure-dependencies.md) and essential [exit procedures](../operations/provider-migration.md). Obtain required cost approvals.
- [ ] Align README, roadmap, ADRs and runbooks.
- [ ] Record Go and obtain separate explicit Owner authorization before first production release.

Pending means incomplete evidence, NoGo means essential requirements failed and ConditionalGo permits only work compatible with outstanding limitations. None authorizes release. Revalidate affected areas on later releases.
