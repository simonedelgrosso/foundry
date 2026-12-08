using Foundry.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Foundry.Infrastructure.Identity;

public sealed class OwnerSessionStore(FoundryDbContext database)
{
    public async Task AddAsync(
        string tokenHash,
        string userId,
        string securityStamp,
        DateTimeOffset expiresAt,
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        await database.OwnerSessions
            .Where(session => session.ExpiresAt <= now)
            .ExecuteDeleteAsync(cancellationToken);

        database.OwnerSessions.Add(new OwnerSession(tokenHash, userId, securityStamp, expiresAt));
        await database.SaveChangesAsync(cancellationToken);
    }

    public Task<string?> FindUserIdAsync(
        string tokenHash,
        DateTimeOffset now,
        CancellationToken cancellationToken) =>
        (from session in database.OwnerSessions
         join user in database.Users on session.UserId equals user.Id
         where session.TokenHash == tokenHash
            && session.ExpiresAt > now
            && session.SecurityStamp == user.SecurityStamp
         select session.UserId).SingleOrDefaultAsync(cancellationToken);

    public Task RevokeAsync(string tokenHash, CancellationToken cancellationToken) =>
        database.OwnerSessions.Where(session => session.TokenHash == tokenHash)
            .ExecuteDeleteAsync(cancellationToken);
}
