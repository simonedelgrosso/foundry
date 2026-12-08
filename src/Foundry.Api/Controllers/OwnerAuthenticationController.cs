using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Foundry.Api.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Foundry.Api.Controllers;

[ApiController]
[Route("api/auth")]
[ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
public sealed class OwnerAuthenticationController(OwnerAuthentication authentication) : ControllerBase
{
    [AllowAnonymous]
    [EnableRateLimiting("owner-login")]
    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login(
        LoginRequest request, CancellationToken cancellationToken)
    {
        var token = await authentication.LoginAsync(request.Username, request.Password, cancellationToken);
        return token is null
            ? Problem(statusCode: StatusCodes.Status401Unauthorized, title: "Unable to sign in.")
            : Ok(new LoginResponse(token));
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout(CancellationToken cancellationToken)
    {
        var tokenHash = User.FindFirstValue(OwnerAuthentication.SessionClaim);
        if (tokenHash is null)
            return Unauthorized();

        await authentication.LogoutAsync(tokenHash, cancellationToken);
        return NoContent();
    }

    public sealed record LoginRequest(
        [Required, StringLength(OwnerAuthentication.UsernameMaxLength)] string Username,
        [Required, StringLength(128)] string Password);
    public sealed record LoginResponse(string AccessToken);
}
