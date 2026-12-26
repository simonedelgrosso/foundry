using System.Net.Http.Headers;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace Foundry.Api.Mcp;

internal sealed class TransportProbeAuthenticationHandler(
    IOptionsMonitor<AuthenticationSchemeOptions> options,
    ILoggerFactory logger,
    UrlEncoder encoder,
    TransportProbeCredential credential,
    TimeProvider clock)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    public const string SchemeName = "McpTransportProbe";

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Request.IsHttps
            || !AuthenticationHeaderValue.TryParse(Request.Headers.Authorization, out var header)
            || !string.Equals(header.Scheme, "Bearer", StringComparison.OrdinalIgnoreCase)
            || header.Parameter is not { Length: 47 } token
            || !token.StartsWith("m02_", StringComparison.Ordinal))
        {
            return Task.FromResult(AuthenticateResult.NoResult());
        }

        var tokenHash = SHA256.HashData(Encoding.UTF8.GetBytes(token));
        if (clock.GetUtcNow() >= credential.ExpiresAt
            || !CryptographicOperations.FixedTimeEquals(tokenHash, credential.TokenHash))
        {
            return Task.FromResult(AuthenticateResult.Fail("The probe credential is invalid or expired."));
        }

        var identity = new ClaimsIdentity([new(ClaimTypes.NameIdentifier, "mcp-transport-probe")], SchemeName);
        return Task.FromResult(AuthenticateResult.Success(
            new AuthenticationTicket(new ClaimsPrincipal(identity), SchemeName)));
    }

    protected override Task HandleChallengeAsync(AuthenticationProperties properties)
    {
        Response.Headers.WWWAuthenticate = "Bearer";
        Response.Headers.CacheControl = "no-store";
        return base.HandleChallengeAsync(properties);
    }
}
