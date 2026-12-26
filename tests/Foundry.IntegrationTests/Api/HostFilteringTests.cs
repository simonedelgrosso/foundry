using System.Net;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

namespace Foundry.IntegrationTests.Api;

public sealed class HostFilteringTests
{
    [Theory]
    [InlineData("localhost:7294", HttpStatusCode.Unauthorized)]
    [InlineData("127.0.0.1", HttpStatusCode.Unauthorized)]
    [InlineData("[::1]", HttpStatusCode.Unauthorized)]
    [InlineData("unexpected.example", HttpStatusCode.BadRequest)]
    public async Task DefaultConfigurationAllowsOnlyLoopbackHosts(string host, HttpStatusCode expected)
    {
        using var factory = new WebApplicationFactory<Program>();

        await AssertHostResponseAsync(factory, host, expected);
    }

    [Theory]
    [InlineData("foundry-validation.example", HttpStatusCode.Unauthorized)]
    [InlineData("localhost", HttpStatusCode.BadRequest)]
    [InlineData("unexpected.example", HttpStatusCode.BadRequest)]
    public async Task HostedConfigurationUsesTheExplicitHost(string host, HttpStatusCode expected)
    {
        using var factory = new WebApplicationFactory<Program>();
        using var hostedFactory = factory.WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Production");
            builder.ConfigureAppConfiguration((_, configuration) => configuration.AddInMemoryCollection(
                new Dictionary<string, string?> { ["AllowedHosts"] = "foundry-validation.example" }));
        });

        await AssertHostResponseAsync(hostedFactory, host, expected);
    }

    private static async Task AssertHostResponseAsync(
        WebApplicationFactory<Program> factory, string host, HttpStatusCode expected)
    {
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
            AllowAutoRedirect = false,
        });
        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/projects");
        request.Headers.Host = host;

        using var response = await client.SendAsync(request);
        Assert.Equal(expected, response.StatusCode);
    }
}
