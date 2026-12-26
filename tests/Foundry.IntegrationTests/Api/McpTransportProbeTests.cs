using System.Net;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Configuration;
using ModelContextProtocol.Client;

namespace Foundry.IntegrationTests.Api;

public sealed class McpTransportProbeTests
{
    private readonly string _token = "m02_" + WebEncoders.Base64UrlEncode(RandomNumberGenerator.GetBytes(32));

    [Fact]
    public async Task DisabledProbeHasNoRoute()
    {
        using var factory = CreateFactory(enabled: false, useTestOwner: true);
        using var client = CreateClient(factory);

        using var response = await PostAsync(client, "tools/list");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Theory]
    [InlineData("server/discover")]
    [InlineData("initialize")]
    [InlineData("tools/list")]
    [InlineData("tools/call")]
    public async Task AnonymousRequestsAreChallengedBeforeProtocolHandling(string method)
    {
        using var factory = CreateFactory();
        using var client = CreateClient(factory);

        using var response = await PostAsync(client, method);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal("Bearer", Assert.Single(response.Headers.WwwAuthenticate).Scheme);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task InvalidOrExpiredProbeCredentialIsChallenged(bool expired)
    {
        using var factory = CreateFactory(expired: expired);
        using var client = CreateClient(factory);
        client.DefaultRequestHeaders.Authorization = new("Bearer", expired ? _token : _token[..^1] + "~");

        using var response = await PostAsync(client, "tools/list");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task ProbeRequiresItsOwnSchemeEvenWithAnAuthenticatedOwner()
    {
        using var factory = CreateFactory(useTestOwner: true);
        using var client = CreateClient(factory);

        using var response = await PostAsync(client, "tools/list");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task ProbeCredentialCannotReadPrivateRestData()
    {
        using var factory = CreateFactory();
        using var client = CreateClient(factory);
        client.DefaultRequestHeaders.Authorization = new("Bearer", _token);

        using var response = await client.GetAsync("/api/projects");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task AuthenticatedClientListsAndInvokesOnlyTheFixedProbe()
    {
        using var factory = CreateFactory();
        using var client = CreateClient(factory);
        client.DefaultRequestHeaders.Authorization = new("Bearer", _token);
        await using var transport = new HttpClientTransport(new()
        {
            Endpoint = new Uri(client.BaseAddress!, "/mcp"),
            TransportMode = HttpTransportMode.StreamableHttp
        }, client);
        await using var mcpClient = await McpClient.CreateAsync(transport);

        var tool = Assert.Single(await mcpClient.ListToolsAsync());
        Assert.Equal("get_transport_probe", tool.Name);
        Assert.Empty(tool.JsonSchema.GetProperty("properties").EnumerateObject());
        var result = await mcpClient.CallToolAsync(tool.Name);

        Assert.False(result.IsError ?? false);
        var value = result.StructuredContent.GetValueOrDefault();
        Assert.Single(value.EnumerateObject());
        Assert.Equal("ok", value.GetProperty("status").GetString());

        var invalidCall = await mcpClient.CallToolAsync(tool.Name,
            new Dictionary<string, object?> { ["unexpected"] = "value" });
        Assert.True(invalidCall.IsError);
    }

    private WebApplicationFactory<Program> CreateFactory(
        bool enabled = true, bool expired = false, bool useTestOwner = false)
    {
        var expiresAt = DateTimeOffset.UtcNow.AddMinutes(expired ? -5 : 5);
        return new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Development");
            builder.ConfigureAppConfiguration((_, configuration) => configuration.AddInMemoryCollection(
                new Dictionary<string, string?>
                {
                    ["McpTransportProbe:Enabled"] = enabled.ToString(),
                    ["McpTransportProbe:TokenSha256"] =
                        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(_token))),
                    ["McpTransportProbe:ExpiresAt"] = expiresAt.ToString("O")
                }));
            if (useTestOwner)
                builder.ConfigureTestServices(TestOwnerAuthentication.Register);
        });
    }

    private static HttpClient CreateClient(WebApplicationFactory<Program> factory) =>
        factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
            AllowAutoRedirect = false
        });

    private static async Task<HttpResponseMessage> PostAsync(HttpClient client, string method)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, "/mcp")
        {
            Content = new StringContent(
                $$$"""{"jsonrpc":"2.0","id":1,"method":"{{{method}}}","params":{}}""",
                Encoding.UTF8, "application/json")
        };
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("text/event-stream"));
        return await client.SendAsync(request);
    }
}
