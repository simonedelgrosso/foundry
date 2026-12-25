# Backup and restore

Start with Owner-assisted manual backups. Foundry records declarations, tracks age and reminds the Owner. No MCP backup or restore tools. Future automation requires a supported provider interface and approved credentials.

## Acquire and protect

1. Confirm source instance and record SQL Server version. Use the provider's [MSSQL backup procedure](https://help.monsterasp.net/databases/mssql/backup) to create and download a full .bak. Prove provider behavior during validation. Do not rely on provider safety copies alone.
2. Keep three copies including live data, across two systems with one independent off-site copy. Encrypt external archives and restrict access to the Owner. Keep one copy beyond application write access. Separate recovery credentials and necessary key material. Refresh key backups after significant rotations and retain while needed. No web roots, Git, public releases, CI artifacts or unauthorized external transfers.
3. Keep a protected, authenticated manifest independent of Foundry with backup ID, UTC creation, environment, application and SQL versions, migration ID, type, byte size, SHA-256 digest, encryption and restore verification status. Verify availability, plausible size, digest against trusted metadata, decryption and required keys every time. A digest alone does not establish authenticity.
4. Record evidence in the Owner dashboard. Retain daily copies for seven days, weekly for four weeks, monthly for six months, pre-migration and significant pre-destructive copies for 30 days and pre-host-transfer copies for 90 days. One copy may cover several schedules. Honor the longest applicable period.

## Owner monitoring

Plan BackupRecord with Id (Guid), BackupCreatedAt and RecordedAt (UTC DateTimeOffset), BackupType, ApplicationVersion, DatabaseMigration, optional SizeBytes (long), VerificationStatus, optional IntegrityVerifiedAt and RestoreVerifiedAt, IndependentCopyConfirmed, KeyMaterialConfirmed and optional sanitized Notes. No paths, passwords, keys, credential URLs or file contents. Recorded is an Owner declaration. IntegrityVerified and RestoreVerified require corresponding checks. Failed identifies a failed verification.

Show last recorded creation, independent copy and key confirmations, verification status, separate last verified restore and recovery objectives. Age is Healthy through 24 hours, Warning above 24 hours, Critical above 48 hours and Emergency above seven days. Unknown if absent. Surface failures separately. Alert the Owner and allow voluntary draining. Delay alone never stops agents. Block production migrations and destructive actions requiring a missing fresh backup.

## Verify recovery

Restore monthly to isolated compatible SQL Server. Check [provider restore limits](https://help.monsterasp.net/databases/mssql/restore), including the restriction against newer-source backups on an older target. Verify migrations, relationships, essential counts, timestamps and integrity using native checks where permitted.

Quarterly and after fundamental key changes, before a hosting move or after a significant incident, run a full isolated application recovery. Verify compatible startup, protected material, projects, items, dependencies, history, ranking, access restrictions, operational controls and assignment reconciliation. Record [recovery timings](disaster-recovery.md). Never use production copies as development or CI fixtures. Real-data drills require Owner authorization, administrative isolation, no external traffic or real agents, and controlled disposal.
