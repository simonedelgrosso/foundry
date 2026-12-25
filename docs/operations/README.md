# Foundry operations

Approved procedures for sections 8.9.8–8.9.10. Implementation, provider commands, paths and timed drills remain pending. Keep an offline copy available to the Owner. Never include secrets, personal data or production dumps in Git. These instructions do not authorize execution.

- [Database migrations](database-migrations.md) covers risk, preparation and controlled execution.
- [Backup and restore](backup-and-restore.md) covers custody, evidence and isolated verification.
- [Disaster recovery](disaster-recovery.md) covers production incidents and reopening.
- Follow the [deployment policy](../deployment-strategy.md) and [key recovery rules](../agent-workspace.md#recovery-and-incidents).

- [Monitoring and maintenance](monitoring.md) covers Owner visibility, logging, metrics and recurring checks (8.9.9).
- [Incident report template](incident-report-template.md) is for private completion.

- Review [costs](infrastructure-costs.md), [dependencies](infrastructure-dependencies.md) and the [provider migration procedure](provider-migration.md) against the [qualification matrix](../validation/infrastructure-matrix.md).

## Recovery scenarios

Use synthetic isolated exercises under the [validation procedure](../validation/README.md). Reuse HV, KM and DV evidence when conditions match. Record actual timings, prerequisites, limitations and sanitized results.

| ID | Verification |
| --- | --- |
| DR-01 | Install on an empty database |
| DR-02 | Upgrade from previous release |
| DR-03 | Detect model changes without migrations |
| DR-04 | Generate and review SQL |
| DR-05 | Check environment marker and instance ID |
| DR-06 | Preserve existing data |
| DR-07 | Verify data transformations |
| DR-08 | Check previous application compatibility |
| DR-09 | Recover from failed migration |
| DR-10 | Block unauthorized destructive operations |
| DR-11 | Create provider backup |
| DR-12 | Download backup |
| DR-13 | Verify file integrity |
| DR-14 | Protect external copies |
| DR-15 | Restore into isolated SQL Server |
| DR-16 | Verify relationships and invariants |
| DR-17 | Recover Data Protection material |
| DR-18 | Start compatible application after restore |
| DR-19 | Enforce external Recovery block before restore |
| DR-20 | Invalidate Owner sessions |
| DR-21 | Invalidate OAuth grants |
| DR-22 | Terminate restored agent sessions |
| DR-23 | Interrupt restored assignments |
| DR-24 | Reconcile permissions and restrictions |
| DR-25 | Reconcile branches and PRs |
| DR-26 | Prevent duplicate effects after rewind |
| DR-27 | Require explicit reopening |
| DR-28 | Detect missing and stale backups |
| DR-29 | Measure RPO and RTO |
| DR-30 | Simulate total hosting loss |
