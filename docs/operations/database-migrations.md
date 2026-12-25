# Database migrations

Use one EF Core migration chain. Apply explicitly by CLI or Package Manager Console in Development, automatically only on isolated test databases, and by reviewed generated SQL in Validation and Production. Never migrate at application startup. Consider migration bundles later. See [EF Core deployment options](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/applying).

## Author and review

Use descriptive PascalCase names and one coherent purpose. Version each model change with its migration and snapshot. Correct unpublished branch migrations as needed. Once deployed to shared persistent environments, append corrective migrations. Review generated SQL, flag potential loss and document exceptional manual steps. Exclude secrets and production test fixtures. Agents may propose migrations by PR. The Owner authorizes persistent execution.

| Risk | Example | Additional controls |
| --- | --- | --- |
| M0 Additive | Nullable column | Check locks, duration and compatibility before allowing active work |
| M1 Data transforming | Initialize aging | Verify transformations, prefer draining and assess maintenance |
| M2 Breaking | Incompatible enum | Drain, enter maintenance and plan compatibility or recovery |
| M3 Destructive | Drop populated column | M2 controls plus explicit approval naming data at risk |

Classify actual impact. Require specific destructive consent whenever applicable. For compatibility, expand alongside old structures, migrate and verify values, switch readers and writers, verify old dependencies are gone, then remove obsolete structures separately.

## Test on isolated SQL Server

Apply the complete chain to an empty database and upgrade a populated synthetic previous release. Run integration tests, detect pending model changes and verify indexes, required columns, IDs, timestamps, relationships, transformations and history. Test idempotency where claimed. Exercise partial failure and verify transaction boundaries, applied history, diagnostics and recovery. Run the prior application against the upgraded schema when rollback compatibility is claimed.

## Execute and verify

1. Identify release, environment marker, instance ID, actual migration history, expected chain and target. Stop on mismatch. Prefer a reviewed source-to-target SQL script. Idempotent scripts for multiple supported starting points still require checks.
2. Review risk, space, resources and recovery plan. Separate runtime, migration and backup permissions where supported. Document and assess provider limitations.
3. Drain and enter maintenance as required. Pause writes for a zero-loss recovery point. Create and retrieve a [fresh backup](backup-and-restore.md) before every production migration. Confirm integrity and obtain Owner authorization.
4. Execute the reviewed script once. On failure keep access restricted, inspect applied steps and partial effects before choosing a corrective migration or [recovery](disaster-recovery.md). Never automatically run Down or overwrite recent data.
5. Verify target schema and data invariants. Activate the compatible release and run post-deployment checks. Record outcome and reopen only when safe.
