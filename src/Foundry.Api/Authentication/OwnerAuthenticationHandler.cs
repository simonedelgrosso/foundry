using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace Foundry.Api.Authentication;

public sealed class OwnerAuthenticationHandler(
    IOptionsMonitor<AuthenticationSchemeOptions> options,
    ILoggerFactory logger,
    UrlEncoder encoder)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    public const string SchemeName = "OwnerBearer";

    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!AuthenticationHeaderValue.TryParse(Request.Headers.Authorization, out var header)
            || !string.Equals(header.Scheme, "Bearer", StringComparison.OrdinalIgnoreCase)
            || header.Parameter is not { Length: 43 } token)
            return AuthenticateResult.NoResult();

        var authentication = Context.RequestServices.GetRequiredService<OwnerAuthentication>();
        var userId = await authentication.FindUserIdAsync(token, Context.RequestAborted);
        if (userId is null)
            return AuthenticateResult.Fail("The session is invalid or expired.");

        var identity = new ClaimsIdentity(
            [new(ClaimTypes.NameIdentifier, userId), new(OwnerAuthentication.SessionClaim, OwnerAuthentication.Hash(token))],
            SchemeName);
        return AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(identity), SchemeName));
    }

    protected override Task HandleChallengeAsync(AuthenticationProperties properties)
    {
        Response.Headers.WWWAuthenticate = "Bearer";
        return base.HandleChallengeAsync(properties);
    }
}
