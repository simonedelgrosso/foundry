using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.TestHost;

namespace Foundry.IntegrationTests.Api;

public sealed class FoundryWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly string _connectionString;
    private readonly bool _useTestOwner;

    public FoundryWebApplicationFactory(string connectionString, bool useTestOwner = true)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

        _connectionString = connectionString;
        _useTestOwner = useTestOwner;
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration(configurationBuilder =>
        {
            configurationBuilder.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:FoundryDatabase"] = _connectionString
            });
        });
        if (_useTestOwner)
            builder.ConfigureTestServices(TestOwnerAuthentication.Register);
    }
}
