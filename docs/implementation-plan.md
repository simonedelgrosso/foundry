# Implementation plan

Phase 12 planning baseline · No spike has run. The [release plan](release-plan.md) defines scope. These are proposed pull request boundaries. Split large changes as needed while preserving the exit checks. Start from the agreed integration base containing the design. Keep branches short-lived. Do not mix the documentation branch with executable experiments.

## M0.1 — Hosting and SQL feasibility

Suggested branch `spike/hosting-sql-feasibility`. Determine whether the candidate can run the existing .NET 10 API with isolated SQL Server over HTTPS and preserve configuration across restart. Keep the public demo, production data and personal repositories outside the experiment.

1. **Local baseline.** Inspect Git state, [ADR-010](decisions/010-hosting-strategy-and-infrastructure-constraints.md), [hosting boundaries](hosting-validation.md), Foundry.Api startup, project references and test isolation. Record SDK, Docker availability and configuration key names only. Restore, build and test Foundry.slnx using the root instructions. Identify failures separately from provider results.
2. **Local proof.** Use disposable SQL Server Testcontainers and WebApplicationFactory. Exercise an existing authenticated project round trip, recreate the application host against the same isolated database and confirm the same synthetic ID and fields. Verify anonymous private reads fail. Reuse existing tests where sufficient. Add a narrow test for any missing assertion. No new public diagnostic route, schema migration or MCP dependency.
3. **Provider preflight.** Check current provider terms, .NET support, SQL quota and isolation, external settings, HTTPS, restart, backup access and costs against I1 and I8. Record dated sources and distinguish documentation from observations. Stop before any unapproved cost or remote deployment.
4. **Remote proof when authorized.** Use an isolated validation application, separate secrets and database, verify its environment marker and follow [deployment controls](deployment-strategy.md). Run applicable HV-01 through HV-08 checks. Verify HTTPS, authenticated persistence, denied private access, redacted errors and post-recycle continuity. Keep full HV-06R and OAuth key tests pending until their dependencies exist. Never infer provider success from local tests.
5. **Evidence and decision.** Save a sanitized [run report](validation/runs/README.md), link the [infrastructure matrix](validation/infrastructure-matrix.md) and update the handoff. Proceed on observed compatibility for this slice. For missing access or evidence record Inconclusive. For a reproducible mandatory failure identify the affected ADR and discuss alternatives before integration. No provider-wide qualification from this experiment.

## Early pull request CI

After the M0.1 local baseline, add a separate .github/workflows/ci.yml on pull requests before agent delivery. Keep pages.yml for main publication. Verify runner availability and costs first. Use least privilege without deployment credentials. Run independent backend (.NET 10 restore, build, Domain and Application tests, isolated SQL Server Testcontainers integration tests and coverage report) and frontend (pinned Node/npm, npm ci, Angular tests without watch and production build) jobs. Validate pass and failure reporting against the PR head. Record skipped local checks explicitly and inspect actual CI results before claiming verification. This workflow is planned.

## Remaining feasibility increments

| Slice and suggested branch | Smallest useful change | Exit evidence |
| --- | --- | --- |
| M0.2 · spike/mcp-transport | Verify remote Streamable HTTP discovery and a synthetic read with a controlled client in isolation. | Capture negotiated revision, headers, limits and failure behavior. Keep the private workspace inaccessible. |
| M0.3 · spike/oauth-consent | Test OpenIddict, authorization code with PKCE, explicit agent consent, validation and revocation. | Real client connection, denied wrong audience, refresh and revocation. |
| M0.4 · spike/session-binding | Test OAuth-bound session IDs, two contexts, transfer, stale versions, expiry and reconnect. | Gate B evidence of agent isolation and correct resume. |
| M0.5 · spike/restart-continuity | Recycle with protected keys and a synthetic authorization and session. | Verify continuity and expiry, record limitations, decide whether to proceed with integration. |

Respect the [client gates](mcp-client-compatibility.md) and existing validation waves. Plan controlled tests first when a real client requires OAuth before discovery. Do not bypass authentication. Continue resource measurements as capabilities land, then real delivery in M5 and backup and recovery rehearsal before M6.

## Product increments after feasibility

Each arrow separates independently reviewable changes. Use short feature branches, adding domain tests, persistence and HTTP checks, and UI verification wherever behavior crosses those boundaries.

| Milestone | Suggested sequence | Verification focus |
| --- | --- | --- |
| M1 | Fields and migration → lifecycle and Owner assignments → dependency edits and histories → Owner workflows | Fresh and populated fixtures, atomic writes, rejected edits, archive and demo isolation |
| M2 | Clocks → pure graph scoring → authorized ranking queries → personal view and Agent Eligible | Reference vectors, seeded properties, SQL and mode parity |
| M3 | Endpoint settings migration → consent and access administration → sessions → discovery and read tools | Gate B, revocation, project isolation, snapshots and schema CI |
| M4 | Claim and limits → lease and checkpoints → release and recovery → Owner controls | Concurrent claims, replay, expiry, interruption and Emergency Stop |
| M5 | Submission → review and revision → supervised external delivery | Requirements drift, safe retry, evidence of reviewed draft and completion |
| M6 | Repository and restore preflight → three bounded items → retrospective | Three reviewed deliveries, stable instance protected |
| M7 | Remaining limits → intervention controls → operational dashboard | Failures, anomaly history, recovery and pressure tests |
| M8 | Proposals → handoff and sustained work → complete tool and instruction checks | All 22 contracts, client evidence and L3 workflow |
| M9 | Upgrade and rollback drills → security and load qualification → release candidate | Mandatory gates, demo regression, release evidence and Owner decision |

At each boundary review the actual diff, record commands and outcomes including skipped checks, update the roadmap, development log and context, and use the repository PR template. Planning conveys no permission to publish, merge, deploy, spend or change non-test databases.
