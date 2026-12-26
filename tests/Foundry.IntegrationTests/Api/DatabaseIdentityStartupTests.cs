using System.Net;
using Foundry.IntegrationTests.Fixtures;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Configuration;

namespace Foundry.IntegrationTests.Api;

public sealed class DatabaseIdentityStartupTests(SqlServerFixture fixture)
    : IClassFixture<SqlServerFixture>, IAsyncLifetime
{
    private readonly string _database = $"FoundryValidation_{Guid.NewGuid():N}";

    public async Task InitializeAsync()
    {
        await using var database = fixture.CreateDbContext(_database);
        await database.GetService<IRelationalDatabaseCreator>().CreateAsync();
    }

    public async Task DisposeAsync()
    {
        await using var database = fixture.CreateDbContext(_database);
        await database.Database.EnsureDeletedAsync();
    }

    [Fact]
    public async Task MatchingMarkerAllowsTheApiToStart()
    {
        var (instance, activation) = await InitializeMarkerAsync(_database);
        using var factory = CreateValidationFactory(instance.ToString(), activation.ToString());
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
            AllowAutoRedirect = false,
        });

        using var response = await client.GetAsync("/api/projects");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [InlineData(null, "214adf46-71e5-4e16-bc12-e60609f0dfcf")]
    [InlineData("214adf46-71e5-4e16-bc12-e60609f0dfcf", "00000000-0000-0000-0000-000000000000")]
    public void MissingOrEmptyExpectedIdentityBlocksStartup(string? instance, string activation)
    {
        using var factory = CreateValidationFactory(instance, activation);

        var error = Assert.Throws<InvalidOperationException>(() => factory.CreateClient());

        Assert.Contains("Validation requires non-empty DatabaseIdentity", error.Message);
    }

    [Fact]
    public void IdentitySettingsInAnotherEnvironmentBlockStartup()
    {
        using var factory = CreateValidationFactory(
            Guid.NewGuid().ToString(), Guid.NewGuid().ToString(), environment: "Production");

        var error = Assert.Throws<InvalidOperationException>(() => factory.CreateClient());

        Assert.Equal("Database identity settings require the Validation environment.", error.Message);
    }

    [Fact]
    public void MissingMarkerTableBlocksStartup()
    {
        using var factory = CreateValidationFactory(Guid.NewGuid().ToString(), Guid.NewGuid().ToString());

        var error = Assert.Throws<InvalidOperationException>(() => factory.CreateClient());

        Assert.Equal("The validation database identity could not be read.", error.Message);
    }

    [Fact]
    public async Task MissingMarkerRowBlocksStartup()
    {
        var (instance, activation) = await InitializeMarkerAsync(_database);
        await using var database = fixture.CreateDbContext(_database);
        await database.Database.ExecuteSqlRawAsync("DELETE FROM dbo.FoundryDatabaseIdentity WHERE Id = 1;");
        using var factory = CreateValidationFactory(instance.ToString(), activation.ToString());

        var error = Assert.Throws<InvalidOperationException>(() => factory.CreateClient());

        Assert.Equal("The validation database identity row is missing.", error.Message);
    }

    [Theory]
    [InlineData("UPDATE dbo.FoundryDatabaseIdentity SET [Environment] = N'Production' WHERE Id = 1;")]
    [InlineData("UPDATE dbo.FoundryDatabaseIdentity SET InstanceId = NEWID() WHERE Id = 1;")]
    [InlineData("UPDATE dbo.FoundryDatabaseIdentity SET ActivationId = NEWID() WHERE Id = 1;")]
    public async Task MismatchedMarkerBlocksStartup(string changeMarkerSql)
    {
        var (instance, activation) = await InitializeMarkerAsync(_database);
        await using var database = fixture.CreateDbContext(_database);
        await database.Database.ExecuteSqlRawAsync(changeMarkerSql);
        using var factory = CreateValidationFactory(instance.ToString(), activation.ToString());

        var error = Assert.Throws<InvalidOperationException>(() => factory.CreateClient());

        Assert.Equal("The database identity does not match the validation configuration.", error.Message);
    }

    [Fact]
    public async Task BootstrapRejectsADifferentDatabaseName()
    {
        var error = await Assert.ThrowsAsync<SqlException>(() => InitializeMarkerAsync("OtherValidationDatabase"));

        Assert.Equal(50001, error.Number);
    }

    [Fact]
    public async Task BootstrapRejectsAnExistingMarkerWithoutReplacingIt()
    {
        var (instance, activation) = await InitializeMarkerAsync(_database);

        var error = await Assert.ThrowsAsync<SqlException>(() => InitializeMarkerAsync(_database));

        Assert.Equal(50002, error.Number);
        using var factory = CreateValidationFactory(instance.ToString(), activation.ToString());
        using var client = factory.CreateClient();
    }

    private WebApplicationFactory<Program> CreateValidationFactory(
        string? instance, string activation, string environment = "Validation")
    {
        var factory = new FoundryWebApplicationFactory(fixture.GetConnectionString(_database), useTestOwner: false);
        return factory.WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment(environment);
            builder.ConfigureAppConfiguration((_, configuration) => configuration.AddInMemoryCollection(
                new Dictionary<string, string?>
                {
                    ["DatabaseIdentity:InstanceId"] = instance,
                    ["DatabaseIdentity:ActivationId"] = activation,
                }));
        });
    }

    private async Task<(Guid Instance, Guid Activation)> InitializeMarkerAsync(string expectedDatabase)
    {
        var scriptPath = Path.Combine(AppContext.BaseDirectory, "initialize-validation-database-identity.sql");
        var script = await File.ReadAllTextAsync(scriptPath);
        await using var connection = new SqlConnection(fixture.GetConnectionString(_database));
        await using var command = connection.CreateCommand();
        command.CommandText = script.Replace(
            "DECLARE @ExpectedDatabaseName sysname = NULL;",
            $"DECLARE @ExpectedDatabaseName sysname = N'{expectedDatabase}';",
            StringComparison.Ordinal);
        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();

        Assert.True(await reader.ReadAsync());
        return (reader.GetGuid(1), reader.GetGuid(3));
    }
}
