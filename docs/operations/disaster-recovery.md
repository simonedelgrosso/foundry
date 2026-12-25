# Disaster recovery

Use for possible data loss or state rewind. Ordinary restarts, compatible deployments, intact database recovery and isolated rehearsals do not require production-wide invalidation.

## Objectives to verify in drills

| Incident | Target RPO (data loss) | Target RTO (time to service) |
| --- | --- | --- |
| Application error without data loss | Zero | 30 minutes |
| Reversible failed release | Zero | 1 hour |
| Failed migration with writes suspended | Zero since preventive backup | 2 hours |
| Database loss | 24 hours | 4 hours |
| Complete host loss | 24 hours | 24 hours |
| Post-incident provider migration | 24 hours | 48 hours |

Record incident time, last usable backup point, actual loss interval and verified reopening time. Manual daily backup compliance determines whether the 24-hour objective is met.

## Contain before restoring

1. Activate a protected infrastructure-level Recovery block independent of the database before restore. Keep it through reconciliation even if the backup says Operational. Verify denial of ordinary MCP traffic, new agent OAuth credentials and all agent operations. Permit only minimal availability signals and safe protected administrative diagnostics, reads, key checks, revocation and reconciliation.
2. Identify the affected instance, preserve evidence and available newer data, assess potential loss and obtain explicit Owner consent before overwrite. Select a trusted [backup and recovery material](backup-and-restore.md). Verify environment, compatible SQL and application versions, keys, schema and integrity under isolation.
3. Invalidate previous Owner sessions and require fresh authentication. If current password continuity cannot be proven, require administrative account recovery before reopening. Invalidate all earlier OAuth grants and outstanding credentials. Require fresh consent.
4. End restored active AgentSessions and interrupt restored active assignments with DisasterRecovery. Apply involuntary recovery rules while access stays blocked. Review enabled identities, scopes, project access, limits, suspensions, revocations and Emergency Stop independently of restored settings.
5. Missing idempotency records never prove an action failed. Do not automatically replay lost operations. Conservatively restrict uncertain counters until applicable windows lapse or administrative reconciliation completes.
6. Compare remote branches, commits, drafts, merged PRs, submissions and Owner edits since the backup. Never change GitHub automatically. Review open items with drafts or commits before reassignment, in-progress branches for recoverable work, merged reviews for completion and closed PRs for Owner intent. Assess reconstructing missing items and deliveries with the Owner.
7. Record exceptions and verify access controls, readiness and [release checks](../deployment-strategy.md#maintenance-and-verification). Only the Owner explicitly reopens after reconciliation. Preserve independent restrictions. Require new OAuth consent and fresh agent sessions before eligible claims.
