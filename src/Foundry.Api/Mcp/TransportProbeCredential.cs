namespace Foundry.Api.Mcp;

internal sealed record TransportProbeCredential(byte[] TokenHash, DateTimeOffset ExpiresAt)
{
    public static TransportProbeCredential Load(IConfiguration configuration, IHostEnvironment environment)
    {
        var section = configuration.GetSection("McpTransportProbe");
        if (!environment.IsDevelopment() && !environment.IsEnvironment("Validation"))
            throw new InvalidOperationException("The MCP transport probe requires Development or Validation.");

        var hash = section["TokenSha256"];
        var expiresAt = section.GetValue<DateTimeOffset?>("ExpiresAt");
        if (hash is not { Length: 64 } || !hash.All(Uri.IsHexDigit) || expiresAt is null)
            throw new InvalidOperationException("The MCP transport probe requires a credential hash and expiry.");

        return new TransportProbeCredential(Convert.FromHexString(hash), expiresAt.Value);
    }
}
