using System.Data;
using System.Data.Common;
using Microsoft.EntityFrameworkCore;

namespace Foundry.Infrastructure.Persistence;

public static class DatabaseIdentity
{
    public static async Task VerifyAsync(
        FoundryDbContext database,
        string environment,
        Guid instanceId,
        Guid activationId,
        CancellationToken cancellationToken)
    {
        try
        {
            var connection = database.Database.GetDbConnection();
            await connection.OpenAsync(cancellationToken);
            try
            {
                await using var command = connection.CreateCommand();
                command.CommandText = """
                    SELECT [Environment], InstanceId, ActivationId
                    FROM dbo.FoundryDatabaseIdentity
                    WHERE Id = 1;
                    """;
                await using var marker = await command.ExecuteReaderAsync(CommandBehavior.SingleRow, cancellationToken);

                if (!await marker.ReadAsync(cancellationToken))
                    throw new InvalidOperationException("The validation database identity row is missing.");

                if (!string.Equals(marker.GetString(0), environment, StringComparison.OrdinalIgnoreCase)
                    || marker.GetGuid(1) != instanceId
                    || marker.GetGuid(2) != activationId)
                {
                    throw new InvalidOperationException(
                        "The database identity does not match the validation configuration.");
                }
            }
            finally
            {
                await connection.CloseAsync();
            }
        }
        catch (DbException)
        {
            throw new InvalidOperationException("The validation database identity could not be read.");
        }
        catch (ArgumentException)
        {
            throw new InvalidOperationException("The validation database connection configuration is invalid.");
        }
    }
}
