using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Foundry.Api.Authentication;
using Foundry.Api.Dtos.Projects;
using Foundry.Domain.Enums;
using Foundry.Domain.Models;
using Foundry.IntegrationTests.Fixtures;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Foundry.IntegrationTests.Api;

public sealed class OwnerAuthenticationTests(SqlServerFixture fixture)
    : IClassFixture<SqlServerFixture>, IAsyncLifetime
{
    private const string Username = "Nightjar-27";
    private const string Password = "test only owner passphrase";
    private const string NewPassword = "new test owner passphrase";
    private const string AllowedOrigin = "https://foundry-owner.github.io";
    private readonly string _database = $"FoundryAuth_{Guid.NewGuid():N}";
    private readonly TestClock _clock = new();
    private WebApplicationFactory<Program> _factory = null!;
    private HttpClient _client = null!;

    public async Task InitializeAsync()
    {
        await using var db = fixture.CreateDbContext(_database);
        await db.Database.MigrateAsync();
        db.Projects.Add(new Project("Sample project", "Test description", ProjectCategory.Web));
        await db.SaveChangesAsync();

        StartHost();

        using var scope = _factory.Services.CreateScope();
        var authentication = scope.ServiceProvider.GetRequiredService<OwnerAuthentication>();
        Assert.True((await authentication.SetPasswordAsync(Password, Username)).Succeeded);
    }

    private void StartHost()
    {
        _factory = new FoundryWebApplicationFactory(fixture.GetConnectionString(_database), useTestOwner: false)
            .WithWebHostBuilder(builder =>
            {
                builder.UseEnvironment("Production");
                builder.ConfigureAppConfiguration((_, configuration) => configuration.AddInMemoryCollection(
                    new Dictionary<string, string?> { ["Client:Origin"] = AllowedOrigin }));
                builder.ConfigureTestServices(services => services.Replace(ServiceDescriptor.Singleton<TimeProvider>(_clock)));
            });
        _client = _factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
            AllowAutoRedirect = false,
        });
    }

    public async Task DisposeAsync()
    {
        _client?.Dispose();
        if (_factory is not null)
            await _factory.DisposeAsync();

        await using var db = fixture.CreateDbContext(_database);
        await db.Database.EnsureDeletedAsync();
    }

    [Fact]
    public async Task ProductionDoesNotAcceptLoginOverHttp()
    {
        using var insecure = _factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("http://localhost"),
            AllowAutoRedirect = false,
        });
        using var response = await insecure.PostAsJsonAsync("/api/auth/login",
            new { username = Username, password = Password });
        Assert.Contains(response.StatusCode, new[] { HttpStatusCode.BadRequest, HttpStatusCode.TemporaryRedirect });
    }

    [Fact]
    public async Task LoginRequiresTheConfiguredUsernameAndPassword()
    {
        using var missing = await _client.PostAsJsonAsync("/api/auth/login", new { password = Password });
        Assert.Equal(HttpStatusCode.BadRequest, missing.StatusCode);

        using var wrong = await _client.PostAsJsonAsync("/api/auth/login",
            new { username = "owner", password = Password });
        Assert.Equal(HttpStatusCode.Unauthorized, wrong.StatusCode);

        Assert.NotEmpty(await LoginAsync(username: Username.ToLowerInvariant()));
    }

    [Fact]
    public async Task AnonymousRequestsCannotReadOrChangeData()
    {
        using var list = await _client.GetAsync("/api/projects");
        using var workItems = await _client.GetAsync("/api/projects/1/work-items");
        using var archive = await _client.PostAsync("/api/projects/1/archive", null);
        using var delete = await _client.DeleteAsync("/api/projects/1/work-items/1");

        Assert.Equal(HttpStatusCode.Unauthorized, list.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, workItems.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, archive.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, delete.StatusCode);
        Assert.Contains(list.Headers.WwwAuthenticate, header => header.Scheme == "Bearer");

        await using var db = fixture.CreateDbContext(_database);
        Assert.False((await db.Projects.SingleAsync()).IsArchived);
    }

    [Fact]
    public async Task RecreatingHostPreservesProjectAndOwnerSession()
    {
        var jsonOptions = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        jsonOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false));
        var project = new { name = "Restart test project", description = "Synthetic data", category = "Web" };
        var token = await LoginAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        using var created = await _client.PostAsJsonAsync("/api/projects", project);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var expected = await created.Content.ReadFromJsonAsync<ProjectDto>(jsonOptions);
        Assert.NotNull(expected);
        Assert.True(expected.Id > 0);
        Assert.Equal(project.name, expected.Name);
        Assert.Equal(project.description, expected.Description);
        Assert.Equal(ProjectCategory.Web, expected.Category);
        Assert.False(expected.IsArchived);

        _client.Dispose();
        await _factory.DisposeAsync();
        StartHost();

        var path = $"/api/projects/{expected.Id}";
        using var anonymous = await _client.GetAsync(path);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymous.StatusCode);

        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        using var persisted = await _client.GetAsync(path);
        Assert.Equal(HttpStatusCode.OK, persisted.StatusCode);
        Assert.Equal(expected, await persisted.Content.ReadFromJsonAsync<ProjectDto>(jsonOptions));
    }

    [Fact]
    public async Task LoginAndLogoutRevokeOnlyTheCurrentSessionAndDoNotEnableRegistration()
    {
        var first = await LoginAsync();
        var second = await LoginAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", first);
        using var authorized = await _client.GetAsync("/api/projects");
        Assert.Equal(HttpStatusCode.OK, authorized.StatusCode);
        Assert.True(authorized.Headers.CacheControl?.NoStore);

        using var register = await _client.PostAsJsonAsync("/api/auth/register",
            new { username = "different-user", password = Password });
        Assert.Equal(HttpStatusCode.NotFound, register.StatusCode);

        using var logout = await _client.PostAsync("/api/auth/logout", null);
        Assert.Equal(HttpStatusCode.NoContent, logout.StatusCode);
        using var revoked = await _client.GetAsync("/api/projects");
        Assert.Equal(HttpStatusCode.Unauthorized, revoked.StatusCode);
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", second);
        using var stillValid = await _client.GetAsync("/api/projects");
        Assert.Equal(HttpStatusCode.OK, stillValid.StatusCode);
    }

    [Fact]
    public async Task PasswordResetRevokesExistingSessionsAndAllowsANewLogin()
    {
        var token = await LoginAsync();
        using var scope = _factory.Services.CreateScope();
        var authentication = scope.ServiceProvider.GetRequiredService<OwnerAuthentication>();
        Assert.True((await authentication.SetPasswordAsync(NewPassword)).Succeeded);

        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        using var revoked = await _client.GetAsync("/api/projects");
        Assert.Equal(HttpStatusCode.Unauthorized, revoked.StatusCode);
        _client.DefaultRequestHeaders.Authorization = null;
        using var oldPassword = await _client.PostAsJsonAsync("/api/auth/login",
            new { username = Username, password = Password });
        Assert.Equal(HttpStatusCode.Unauthorized, oldPassword.StatusCode);
        Assert.NotEmpty(await LoginAsync(NewPassword));
    }

    [Fact]
    public async Task RenamingReusesTheOwnerRecordAndRevokesItsSessions()
    {
        await using var db = fixture.CreateDbContext(_database);
        var ownerId = await db.Users.Select(user => user.Id).SingleAsync();
        var token = await LoginAsync();
        const string renamed = "Signal-Workshop";

        using var scope = _factory.Services.CreateScope();
        var authentication = scope.ServiceProvider.GetRequiredService<OwnerAuthentication>();
        Assert.True((await authentication.SetPasswordAsync(NewPassword, renamed)).Succeeded);

        var owner = await db.Users.AsNoTracking().SingleAsync();
        Assert.Equal(ownerId, owner.Id);
        Assert.Equal(renamed, owner.UserName);

        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        using var revoked = await _client.GetAsync("/api/projects");
        Assert.Equal(HttpStatusCode.Unauthorized, revoked.StatusCode);
        _client.DefaultRequestHeaders.Authorization = null;
        using var oldUsername = await _client.PostAsJsonAsync("/api/auth/login",
            new { username = Username, password = NewPassword });
        Assert.Equal(HttpStatusCode.Unauthorized, oldUsername.StatusCode);
        Assert.NotEmpty(await LoginAsync(NewPassword, renamed));
    }

    [Fact]
    public async Task ExpiredSessionCannotBeUsed()
    {
        var token = await LoginAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        _clock.Now = _clock.Now.AddHours(1);
        using var expired = await _client.GetAsync("/api/projects");
        Assert.Equal(HttpStatusCode.Unauthorized, expired.StatusCode);
    }

    [Fact]
    public async Task FailedAttemptsLockTheOwnerAccount()
    {
        for (var attempt = 0; attempt < 5; attempt++)
        {
            using var invalid = await _client.PostAsJsonAsync("/api/auth/login",
                new { username = Username, password = "wrong" });
            Assert.Equal(HttpStatusCode.Unauthorized, invalid.StatusCode);
        }

        using var locked = await _client.PostAsJsonAsync("/api/auth/login",
            new { username = Username, password = Password });
        Assert.Equal(HttpStatusCode.Unauthorized, locked.StatusCode);

        using var scope = _factory.Services.CreateScope();
        var authentication = scope.ServiceProvider.GetRequiredService<OwnerAuthentication>();
        Assert.True((await authentication.SetPasswordAsync(NewPassword)).Succeeded);
        Assert.NotEmpty(await LoginAsync(NewPassword));
    }

    [Theory]
    [InlineData(AllowedOrigin, true)]
    [InlineData("https://other.github.io", false)]
    public async Task PreflightAllowsOnlyTheConfiguredOrigin(string origin, bool allowed)
    {
        using var request = new HttpRequestMessage(HttpMethod.Options, "/api/projects");
        request.Headers.Add("Origin", origin);
        request.Headers.Add("Access-Control-Request-Method", "GET");
        request.Headers.Add("Access-Control-Request-Headers", "authorization");

        using var response = await _client.SendAsync(request);
        Assert.Equal(allowed, response.Headers.Contains("Access-Control-Allow-Origin"));
        Assert.False(response.Headers.Contains("Access-Control-Allow-Credentials"));
    }

    private async Task<string> LoginAsync(string password = Password, string username = Username)
    {
        using var response = await _client.PostAsJsonAsync("/api/auth/login", new { username, password });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.True(response.Headers.CacheControl?.NoStore);
        return (await response.Content.ReadFromJsonAsync<LoginResponse>())!.AccessToken;
    }

    private sealed record LoginResponse(string AccessToken);

    private sealed class TestClock : TimeProvider
    {
        public DateTimeOffset Now { get; set; } = DateTimeOffset.UtcNow;
        public override DateTimeOffset GetUtcNow() => Now;
    }
}
