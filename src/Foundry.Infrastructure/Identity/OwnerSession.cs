namespace Foundry.Infrastructure.Identity;

internal sealed record OwnerSession(
    string TokenHash,
    string UserId,
    string SecurityStamp,
    DateTimeOffset ExpiresAt);
