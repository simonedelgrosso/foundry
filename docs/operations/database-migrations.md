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

## Initialize the validation database identity

The M0.1 marker identifies an installation before its application schema is migrated. The table is provisioned explicitly by the Owner and sits outside the EF Core model and migration chain. Initialize it only on a dedicated, empty validation database.

1. In the database's SQL console, run the read-only check below. Verify the SQL database name and confirm there are no user tables. Leave remote SQL access disabled when using the provider console. [MonsterASP.NET Run T-SQL](https://help.monsterasp.net/databases/mssql/run-tsql)

   ```sql
   SELECT DB_NAME() AS DatabaseName,
          (SELECT COUNT(*) FROM sys.tables WHERE is_ms_shipped = 0) AS UserTableCount;
   ```

2. In a copy of the [initialization script](sql/initialize-validation-database-identity.sql), replace the `NULL` in the `@ExpectedDatabaseName` declaration with the SQL string literal for the name returned by the check. Run the full script once in the same database. It rejects a missing or different database name and any existing user table. The result shows the environment and two generated IDs. Keep this output in the validation environment records.
3. Configure the validation website with `ASPNETCORE_ENVIRONMENT=Validation`. An existing `DOTNET_ENVIRONMENT` must also be `Validation` because it takes precedence for this host. Set `DatabaseIdentity__InstanceId` and `DatabaseIdentity__ActivationId` to the values returned by the script. Supply the dedicated internal connection through `ConnectionStrings__FoundryDatabase` in the provider configuration when deploying Foundry. The runtime login needs read access to the marker. Keep bootstrap and migration permissions separate from the runtime login where supported. [ASP.NET Core environment precedence](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/environments#environment-variables-that-determine-the-runtime-environment)
4. Before applying application migrations, read the marker again and compare both IDs with the website's expected values. Check that the selected database and its migration history match the intended target. A new database should contain only the marker and have no applied EF migrations. Stop on any mismatch. Review and apply the EF migration script separately, then deploy the API and test startup with the intended configuration.

`Validation` startup verifies the environment and both IDs on the same connection configured for application operations. It rejects missing or mismatched values and SQL read failures before serving requests or running the Owner password command. Identity settings outside the `Validation` environment also block startup. The check is read-only. This procedure covers initial validation and does not implement production cutover or marker rotation.

## Execute and verify

1. Identify release, environment marker, instance ID, actual migration history, expected chain and target. Stop on mismatch. Prefer a reviewed source-to-target SQL script. Idempotent scripts for multiple supported starting points still require checks.
2. Review risk, space, resources and recovery plan. Separate runtime, migration and backup permissions where supported. Document and assess provider limitations.
3. Drain and enter maintenance as required. Pause writes for a zero-loss recovery point. Create and retrieve a [fresh backup](backup-and-restore.md) before every production migration. Confirm integrity and obtain Owner authorization.
4. Execute the reviewed script once. On failure keep access restricted, inspect applied steps and partial effects before choosing a corrective migration or [recovery](disaster-recovery.md). Never automatically run Down or overwrite recent data.
5. Verify target schema and data invariants. Activate the compatible release and run post-deployment checks. Record outcome and reopen only when safe.
