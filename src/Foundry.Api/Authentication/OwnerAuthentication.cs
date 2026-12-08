using System.Security.Cryptography;
using System.Text;
using Foundry.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;

namespace Foundry.Api.Authentication;

public sealed class OwnerAuthentication(
    UserManager<IdentityUser> users,
    SignInManager<IdentityUser> signIn,
    OwnerSessionStore sessions,
    TimeProvider time)
{
    private const string OwnerAccountId = "foundry-owner";
    internal const int UsernameMaxLength = 256;
    internal const string SessionClaim = "foundry:session";

    public async Task<IdentityResult> SetPasswordAsync(string password, string? username = null)
    {
        var owner = await users.Users.SingleOrDefaultAsync();
        var name = username?.Trim() ?? owner?.UserName;
        if (string.IsNullOrEmpty(name) || name.Length > UsernameMaxLength)
        {
            return IdentityResult.Failed(new IdentityError
            {
                Code = "InvalidOwnerUsername",
                Description = $"Enter a username with 1 to {UsernameMaxLength} characters.",
            });
        }

        if (owner is null)
        {
            return await users.CreateAsync(new IdentityUser(name)
            {
                Id = OwnerAccountId,
                LockoutEnabled = true,
            }, password);
        }

        var token = await users.GeneratePasswordResetTokenAsync(owner);
        owner.UserName = name;
        owner.AccessFailedCount = 0;
        owner.LockoutEnd = null;
        return await users.ResetPasswordAsync(owner, token, password);
    }

    public async Task<string?> LoginAsync(string username, string password, CancellationToken cancellationToken)
    {
        var owner = await users.Users.SingleOrDefaultAsync(cancellationToken);
        if (owner is null)
            return null;

        var result = await signIn.CheckPasswordSignInAsync(owner, password, lockoutOnFailure: true);
        if (!result.Succeeded ||
            !string.Equals(users.NormalizeName(username.Trim()), owner.NormalizedUserName, StringComparison.Ordinal))
            return null;

        var token = WebEncoders.Base64UrlEncode(RandomNumberGenerator.GetBytes(32));
        var now = time.GetUtcNow();
        await sessions.AddAsync(Hash(token), owner.Id, await users.GetSecurityStampAsync(owner),
            now.AddHours(1), now, cancellationToken);
        return token;
    }

    public Task<string?> FindUserIdAsync(string token, CancellationToken cancellationToken) =>
        sessions.FindUserIdAsync(Hash(token), time.GetUtcNow(), cancellationToken);

    public Task LogoutAsync(string tokenHash, CancellationToken cancellationToken) =>
        sessions.RevokeAsync(tokenHash, cancellationToken);

    internal static string Hash(string token) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
}
