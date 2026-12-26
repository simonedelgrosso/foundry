# Implementation plan

Phase 12 planning baseline · No spike has run. The [release plan](release-plan.md) defines scope. These are proposed pull request boundaries. Split large changes as needed while preserving the exit checks. Start from the agreed integration base containing the design. Keep branches short-lived. Do not mix the documentation branch with executable experiments.

## M0.1 — Hosting and SQL feasibility

Suggested branch `spike/hosting-sql-feasibility`. Determine whether the candidate can run the existing .NET 10 API with isolated SQL Server over HTTPS and preserve configuration across restart. Keep the public demo, production data and personal repositories outside the experiment.

1. **Local baseline.** Inspect Git state, [ADR-010](decisions/010-hosting-strategy-and-infrastructure-constraints.md), [hosting boundaries](hosting-validation.md), Foundry.Api startup, project references and test isolation. Record SDK, Docker availability and configuration key names only. Restore, build and test Foundry.slnx using the root instructions. Identify failures separately from provider results.
2. **Local proof.** Use disposable SQL Server Testcontainers and WebApplicationFactory. Exercise an existing authenticated project round trip, recreate the application host against the same isolated database and confirm the same synthetic ID and fields. Verify anonymous private reads fail. Reuse existing tests where sufficient. Add a narrow test for any missing assertion. No new public diagnostic route, schema migration or MCP dependency.
3. **Provider preflight.** Check current provider terms, .NET support, SQL quota and isolation, external settings, HTTPS, restart, backup access and costs against I1 and I8. Record dated sources and distinguish documentation from observations. Stop before any unapproved cost or remote deployment.
4. **Remote proof when authorized.** First pass the [pre-hosting checks](hosting-validation.md#pre-hosting-checks). Use an isolated validation application, separate secrets and database, verify its environment marker and follow [deployment controls](deployment-strategy.md). Run applicable HV-01 through HV-08 checks. Verify HTTPS, authenticated persistence, denied private access, redacted errors and post-recycle continuity. Keep full HV-06R and OAuth key tests pending until their dependencies exist. Never infer provider success from local tests.
5. **Evidence and decision.** Save a sanitized [run report](validation/runs/README.md), link the [infrastructure matrix](validation/infrastructure-matrix.md) and update the handoff. Proceed on observed compatibility for this slice. For missing access or evidence record Inconclusive. For a reproducible mandatory failure identify the affected ADR and discuss alternatives before integration. No provider-wide qualification from this experiment.

## Early pull request CI

The [initial PR workflow](../.github/workflows/ci.yml) runs three independent jobs on standard Ubuntu 24.04 runners for pull requests targeting `main`. The backend job restores with transitive NuGet audit, builds in Release, runs the three test projects against their existing unit and isolated SQL Server fixtures, and aggregates fresh Cobertura coverage. The frontend job uses the pinned Node and npm versions, runs the Angular tests without watch, and checks the production build's `/foundry/` base path. The secret scan checks the PR commit range with pinned Gitleaks and redacted output.

The workflow records both the PR head and the tested merge commit and uses read-only repository permissions. [Pages publication](../.github/workflows/pages.yml) remains a separate workflow. Local verification is recorded in the [development log](development-log.md#2026-12-26--early-pull-request-ci). Verify the first passing and failing GitHub Actions runs before requiring the checks on `main`.

## Remaining feasibility increments

| Slice and suggested branch | Smallest useful change | Exit evidence |
| --- | --- | --- |
| M0.2 · spike/mcp-transport | Probe isolated Streamable HTTP with a control client and Axo in interactive and scheduled modes separately. | Record reachability and discovery per mode. Repeat protected calls after M0.3 if authentication blocks them. |
| M0.3 · spike/auth-compatibility | Apply the [Authentication Compatibility Gate](decisions/009-mcp-authentication-and-authorization.md#authentication-compatibility-gate) before full OpenIddict integration. | Record the selected pilot path, actual client consent or provisioning, denied access and revocation. |
| M0.4 · spike/session-binding | Use synthetic grants and two contexts to exercise transfers, stale versions, expiry and reconnect in a test harness. | Verify isolation and concurrency without shipping Tool 22. Record pending client checks separately. |
| M0.5 · spike/restart-continuity | Recycle with protected keys and a synthetic authorization and session. | Verify continuity, expiry and revocation before the pilot. |
| M0.6 · spike/first-agent-pilot | [First Agent Pilot](#m06--first-agent-pilot) | One supervised draft PR and matching submission, with negative checks and cleanup. |

## M0.6 — First Agent Pilot

**Temporary hosting.** If the target provider fails or is delayed, complete the M0.1 local baseline and isolated SQL proof, then run M0.2–M0.6 on an Owner-approved temporary HTTPS validation instance. Use provisional hosting or a controlled tunnel to an isolated local instance. Apply the same [pre-hosting checks](hosting-validation.md#pre-hosting-checks), expose only required routes, use separate test credentials and data, and remove access after the run. Verify M0.2–M0.5 on that endpoint. Record pilot and provider results separately. M0.1 must pass on the target host before stable exposure.

**Axo backend prerequisites.** Axo reported no .NET SDK or Docker. Before local backend work, use Microsoft's official `dotnet-install.sh` to install the .NET 10 SDK under `~/.dotnet`, add it to PATH and verify `dotnet --list-sdks` in the execution environment. With a local copy of the pilot revision, restore and build the backend and run Domain and Application unit tests. Docker availability remains unverified. CI must run the full backend suite, including isolated SQL Server Testcontainers integration tests, and report coverage for the PR head SHA. If setup or local checkout fails, report skipped checks and verify the corresponding CI results separately.

Run a disposable experiment before M1 with Axo, one authorized synthetic project, one session and one short ordinary item. Seed the project ID, repository, base branch, acceptance criteria and an eligible item. Use isolated storage and early PR CI. Never use personal data, the Foundry repository or production credentials. Obtain explicit authorization for external writes. Use the [GitHub checklist](validation/github-access-checklist.md) and [client probes](mcp-client-compatibility.md#pilot-connectivity). A working interactive path permits supervised testing only. Qualify background execution separately.

Expose just eight [tools](mcp-tools.md) with read and work access. Preserve input validation, authorization, idempotency, requirements checks, lease expiry and assignment versions. Record any simulated fields as synthetic. This experiment cannot certify production contracts.

1. Call 01 get_agent_identity and 02 start_agent_session. Check identity and scope. List with 07 list_work_items and inspect the item with 08 get_work_item.
2. Call 13 claim_work_item. Retain the assignment ID, version and deadline. Verify same-session retries preserve the original claim and deadline. Work within one lease without transfer or renewal.
3. Prefer the GitHub connector. Read the base files and SHA, create a feature or fix branch, publish a small change, inspect its diff and run available checks. Verify the lease and unchanged requirements before publishing. Open a real draft PR and verify repository, base, head SHA and draft status. Record local and CI checks separately.
4. Call 19 submit_work_item with the observed versions and matching delivery evidence. Verify InReview, one submission on exact replay and an idle session. Close with 04 end_agent_session. Leave review and merge to the Owner.
5. On a separate reset fixture exercise 17 release_assignment and verify Open, freed capacity and an idle session (Active). On uncertainty reconcile external state before retrying. If authority or version is unclear, stop for Owner recovery. Never duplicate a PR or invent success.

Record sanitized results under [validation](validation/runs/README.md), including execution mode, authentication, connector permissions, observed errors, draft URL and SHA, submission and cleanup. Require a reviewed evidence record before passing M0.6. A blocked run stays blocked. Revoke test access and retire fixtures after evidence capture.

Defer ranking, dependency processing, revisions, proposals, advanced anomaly detection and resumption. M5 still demonstrates full delivery. Implement Tool 22 in M6 before sustained dogfooding and rehearse restore before using the real repository.

## Product increments after feasibility

Each arrow separates independently reviewable changes. Use short feature branches, adding domain tests, persistence and HTTP checks, and UI verification wherever behavior crosses those boundaries.

| Milestone | Suggested sequence | Verification focus |
| --- | --- | --- |
| M1 | Fields and migration → lifecycle and Owner assignments → dependency edits and histories → Owner workflows | Fresh and populated fixtures, atomic writes, rejected edits, archive and demo isolation |
| M2 | Clocks → pure graph scoring → authorized ranking queries → personal view and Agent Eligible | Reference vectors, seeded properties, SQL and mode parity |
| M3 | Endpoint settings migration → consent and access administration → sessions → discovery and read tools | Gate B, revocation, project isolation, snapshots and schema CI |
| M4 | Claim and limits → lease and checkpoints → release and recovery → Owner controls | Concurrent claims, replay, expiry, interruption and Emergency Stop |
| M5 | Submission → review and revision → supervised external delivery | Requirements drift, safe retry, evidence of reviewed draft and completion |
| M6 | Implement Tool 22 and verify Gate B → repository and restore preflight → three bounded items → retrospective | Three reviewed deliveries, stable instance protected |
| M7 | Remaining limits → intervention controls → operational dashboard | Failures, anomaly history, recovery and pressure tests |
| M8 | Proposals → handoff and sustained work → complete tool and instruction checks | All 22 contracts, client evidence and L3 workflow |
| M9 | Upgrade and rollback drills → security and load qualification → release candidate | Mandatory gates, demo regression, release evidence and Owner decision |

At each boundary review the actual diff, record commands and outcomes including skipped checks, update the roadmap, development log and context, and use the repository PR template. Planning conveys no permission to publish, merge, deploy, spend or change non-test databases.
