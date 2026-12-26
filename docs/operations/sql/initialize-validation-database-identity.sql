SET NOCOUNT ON;
SET XACT_ABORT ON;

DECLARE @ExpectedDatabaseName sysname = NULL;

IF @ExpectedDatabaseName IS NULL OR DB_NAME() <> @ExpectedDatabaseName
    THROW 50001, 'Select the dedicated validation database and set its exact name in the script.', 1;

BEGIN TRANSACTION;

IF EXISTS (SELECT 1 FROM sys.tables WHERE is_ms_shipped = 0)
    THROW 50002, 'Database identity initialization requires an empty validation database.', 1;

CREATE TABLE dbo.FoundryDatabaseIdentity
(
    Id tinyint NOT NULL CONSTRAINT PK_FoundryDatabaseIdentity PRIMARY KEY,
    [Environment] nvarchar(32) NOT NULL,
    InstanceId uniqueidentifier NOT NULL,
    InitializedAt datetime2(7) NOT NULL,
    ActivationId uniqueidentifier NOT NULL,
    ActivatedAt datetime2(7) NOT NULL,
    CONSTRAINT CK_FoundryDatabaseIdentity_Singleton CHECK (Id = 1),
    CONSTRAINT CK_FoundryDatabaseIdentity_ActivationTime CHECK (ActivatedAt >= InitializedAt)
);

DECLARE @Now datetime2(7) = SYSUTCDATETIME();

INSERT INTO dbo.FoundryDatabaseIdentity
    (Id, [Environment], InstanceId, InitializedAt, ActivationId, ActivatedAt)
VALUES (1, N'Validation', NEWID(), @Now, NEWID(), @Now);

COMMIT TRANSACTION;

SELECT [Environment], InstanceId, InitializedAt, ActivationId, ActivatedAt
FROM dbo.FoundryDatabaseIdentity
WHERE Id = 1;
