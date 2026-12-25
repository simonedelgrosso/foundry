# Provider migration

Approved plan under [ADR-010](../decisions/010-hosting-strategy-and-infrastructure-constraints.md). No migration has been performed or authorized.

## Reassessment

Investigate frequent memory above 220 MB, incompatible cold starts, systematic timeouts or inability to sustain three agents. Plan growth above 75% database usage, evaluate alternatives above 85% and urgently review repeated Storage Protection. Block unsafe operation after state loss, reject unsafe key custody and review missed recovery objectives. Apply the existing capacity controls at their defined thresholds.

Review changes to free limits, new or unpredictable costs, significant renewal increases, additional services, equivalent lower-cost options and [repetitive maintenance thresholds](infrastructure-costs.md). Review never triggers automatic spending or migration.

| Level | Scope | Qualification |
| --- | --- | --- |
| E1 | Same-provider upgrade | Verify backup, hostname, configuration, database, certificates, sessions, OAuth, MCP and downtime |
| E2 | Replace backend host | Retain SQL only if secure external connectivity and provider terms allow |
| E3 | Move backend and database | Rehearse full transfer using a compatible SQL engine |
| E4 | Replace database technology, authorization or deployment architecture | Separate design review and relevant ADRs before implementation |

## Cutover procedure

1. **Prepare.** Check costs, terms, runtime, domains, TLS, SQL versions, resources, export and restore. Obtain Owner authorization.
2. **Provision.** Isolate target hosting, database, secrets, certificates, expected environment and instance, approved artifact and administrative access.
3. **Validate.** Use synthetic data for HTTPS, REST, MCP, OAuth, persistence, deployment, resources, keys and backup checks.
4. **Drain.** Stop fresh acquisitions, finish or release work, inspect pending submissions, close sessions and enter maintenance. Freeze all writes.
5. **Back up.** Obtain a [verified final copy](backup-and-restore.md), manifest, recovery material, versions and protected authorization, assignment and configuration inventory.
6. **Transfer.** Restore under administrative isolation. Verify database identity, counts, relations, migrations, keys, history and workspace state.
7. **Reconfigure.** Update origin, Angular settings, CORS, issuer, resource identifier, metadata, clients and deployment credentials.
8. **Verify.** Run affected [gates](../validation/infrastructure-matrix.md), application checks and recovery tests. Keep target access restricted.
9. **Cut over.** Verify that the previous installation cannot accept writes. Generate a new ActivationId for the target, record ActivatedAt in UTC and match the expected value in protected external configuration. Only the Owner authorizes reopening. Check public routing and client access.
10. **Decommission.** After observation, verify independent backups, revoke obsolete credentials, remove obsolete configuration and document results. Require explicit Owner approval for final shutdown, cancellation and deletion under provider procedures.

At most one installation may accept operational writes. Extend Environment, InstanceId and InitializedAt with ActivationId and ActivatedAt. Fail closed on activation mismatch. A copied database and matching configuration cannot establish mutual exclusion across hosts. Verify old-host shutdown or write isolation, credentials and routing independently before opening the target.

Preserve valid grants only after verified same-origin continuity with intact data and compatible keys. On OAuth or MCP origin change invalidate affected old access, reconfigure clients, obtain fresh consent, start new sessions and reassess eligibility. Preserve logical agent identities, projects, history, checkpoints, submissions and verified Owner preferences. Apply [disaster recovery](disaster-recovery.md) whenever state may have regressed.

## Rollback

Where feasible keep the old installation disabled for seven days. Otherwise retain at least the artifact, frozen backup, manifests and recovery material. Before new writes, verify target isolation and source consistency before switching back. After new writes, transfer or reconcile intervening changes first. Never reopen a stale copy automatically. Escalate possible loss or compromise to incident recovery.
