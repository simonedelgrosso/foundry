
using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

using Foundry.Api.Dtos.Projects;
using Foundry.Domain.Enums;
using Foundry.Domain.Models;
using Foundry.Infrastructure.Persistence;
using Foundry.IntegrationTests.Fixtures;

namespace Foundry.IntegrationTests.Api;

public class ProjectsControllerTests
    : IClassFixture<SqlServerFixture>, IAsyncLifetime
{
    private readonly string _databaseName = $"FoundryTest_{Guid.NewGuid():N}";

    private readonly SqlServerFixture _sqlServerFixture;
    private readonly JsonSerializerOptions _jsonOptions;

    private FoundryWebApplicationFactory? _factory;
    private HttpClient? _client;

    public ProjectsControllerTests(SqlServerFixture sqlServerFixture)
    {
        _sqlServerFixture = sqlServerFixture;
        _jsonOptions = new JsonSerializerOptions(
            JsonSerializerDefaults.Web);
        _jsonOptions.Converters.Add(
            new JsonStringEnumConverter(allowIntegerValues: false));
    }

    public async Task InitializeAsync()
    {
        await using var dbContext =
            _sqlServerFixture.CreateDbContext(_databaseName);

        await dbContext.Database.MigrateAsync();

        _factory = new FoundryWebApplicationFactory(
            _sqlServerFixture.GetConnectionString(_databaseName));

        _client = _factory.CreateClient();
    }

    public async Task DisposeAsync()
    {
        _client?.Dispose();

        if (_factory is not null)
        {
            await _factory.DisposeAsync();
        }

        await using var dbContext =
            _sqlServerFixture.CreateDbContext(_databaseName);

        await dbContext.Database.EnsureDeletedAsync();
    }

    // Test host configuration

    [Fact]
    public void ApiHost_WhenInitialized_UsesTestDatabase()
    {
        // Arrange & Act
        using var scope = _factory!.Services.CreateScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<FoundryDbContext>();

        var connectionString =
            dbContext.Database.GetConnectionString();

        // Assert
        Assert.NotNull(connectionString);

        var expected = new SqlConnectionStringBuilder(
            _sqlServerFixture.GetConnectionString(_databaseName));

        var actual = new SqlConnectionStringBuilder(connectionString);

        Assert.Equal(expected.DataSource, actual.DataSource);
        Assert.Equal(expected.InitialCatalog, actual.InitialCatalog);
        Assert.Equal(expected.UserID, actual.UserID);
    }

    // POST - Successful requests

    [Fact]
    public async Task CreateProject_WhenRequestIsValid_ReturnsCreatedWithFollowableLocation()
    {
        // Arrange
        var request = new
        {
            Name = "Foundry",
            Description = "Personal project manager",
            Category = "Web"
        };

        // Act
        using var response = await _client!
            .PostAsJsonAsync("/api/projects", request);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var body = await response.Content
            .ReadFromJsonAsync<ProjectDto>(_jsonOptions);

        Assert.NotNull(body);
        Assert.True(body.Id > 0);
        Assert.Equal(request.Name, body.Name);
        Assert.Equal(request.Description, body.Description);
        Assert.Equal(ProjectCategory.Web, body.Category);
        Assert.False(body.IsArchived);

        var location = response.Headers.Location;
        Assert.NotNull(location);
        Assert.Equal($"/api/projects/{body.Id}", location.AbsolutePath);
        using var detailsResponse = await _client!.GetAsync(location);
        Assert.Equal(HttpStatusCode.OK, detailsResponse.StatusCode);
        Assert.Equal(body, await detailsResponse.Content.ReadFromJsonAsync<ProjectDto>(_jsonOptions));
    }

    [Fact]
    public async Task CreateProject_WhenRequestIsValid_PersistsProject()
    {
        // Arrange
        var request = new
        {
            Name = "Foundry",
            Description = "Personal project manager",
            Category = "Web"
        };

        // Act
        using var response = await _client!
            .PostAsJsonAsync("/api/projects", request);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var body = await response.Content
            .ReadFromJsonAsync<ProjectDto>(_jsonOptions);

        Assert.NotNull(body);
        Assert.True(body.Id > 0);

        await using var context =
            _sqlServerFixture.CreateDbContext(_databaseName);

        var actual = await context.FindAsync<Project>(body.Id);

        Assert.NotNull(actual);
        Assert.Equal(request.Name, actual.Name);
        Assert.Equal(request.Description, actual.Description);
        Assert.Equal(ProjectCategory.Web, actual.Category);
        Assert.False(actual.IsArchived);
    }

    [Fact]
    public async Task CreateProject_WhenNameHasMaximumLength_ReturnsCreated()
    {
        // Arrange
        var request = new
        {
            Name = new string('A', 255),
            Description = "Personal project manager",
            Category = "Web"
        };

        // Act
        using var response = await _client!
            .PostAsJsonAsync("/api/projects", request);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var body = await response.Content
            .ReadFromJsonAsync<ProjectDto>(_jsonOptions);

        Assert.NotNull(body);
        Assert.Equal(request.Name, body.Name);
    }

    // POST - Invalid requests

    public static TheoryData<string?, string?, object?>
        InvalidProjectRequests => new()
        {
            { null, "Valid description", "Web" },
            { "", "Valid description", "Web" },
            { "   ", "Valid description", "Web" },
            { new string('A', 256), "Valid description", "Web" },

            { "Foundry", null, "Web" },
            { "Foundry", "", "Web" },
            { "Foundry", "   ", "Web" },

            { "Foundry", "Valid description", null },
            { "Foundry", "Valid description", "Unknown" },
            { "Foundry", "Valid description", 1 }
        };

    [Theory]
    [MemberData(nameof(InvalidProjectRequests))]
    public async Task CreateProject_WhenRequestIsInvalid_ReturnsBadRequest(
        string? name,
        string? description,
        object? category)
    {
        // Arrange
        var request = new
        {
            Name = name,
            Description = description,
            Category = category
        };

        // Act
        using var response = await _client!
            .PostAsJsonAsync("/api/projects", request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var body = await response.Content
            .ReadFromJsonAsync<ValidationProblemDetails>();

        Assert.NotNull(body);
        Assert.Equal(400, body.Status);
        Assert.NotEmpty(body.Errors);

        await using var context =
            _sqlServerFixture.CreateDbContext(_databaseName);

        Assert.False(await context.Projects.AnyAsync());
    }

    [Theory]
    [InlineData("""
        {
            "description": "Valid description",
            "category": "Web"
        }
        """)]
    [InlineData("""
        {
            "name": "Foundry",
            "category": "Web"
        }
        """)]
    [InlineData("""
        {
            "name": "Foundry",
            "description": "Valid description"
        }
        """)]
    public async Task CreateProject_WhenRequiredFieldIsMissing_ReturnsBadRequest(
        string json)
    {
        // Arrange
        using var content = new StringContent(
            json,
            Encoding.UTF8,
            "application/json");

        // Act
        using var response = await _client!
            .PostAsync("/api/projects", content);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var body = await response.Content
            .ReadFromJsonAsync<ValidationProblemDetails>();

        Assert.NotNull(body);
        Assert.Equal(400, body.Status);
        Assert.NotEmpty(body.Errors);

        await using var context =
            _sqlServerFixture.CreateDbContext(_databaseName);

        Assert.False(await context.Projects.AnyAsync());
    }

    [Fact]
    public async Task CreateProject_WhenJsonIsMalformed_ReturnsBadRequest()
    {
        // Arrange
        using var content = new StringContent(
            """{"name": "Foundry", """,
            Encoding.UTF8,
            "application/json");

        // Act
        using var response = await _client!
            .PostAsync("/api/projects", content);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var body = await response.Content
            .ReadFromJsonAsync<ValidationProblemDetails>();

        Assert.NotNull(body);
        Assert.Equal(400, body.Status);
        Assert.NotEmpty(body.Errors);

        await using var context =
            _sqlServerFixture.CreateDbContext(_databaseName);

        Assert.False(await context.Projects.AnyAsync());
    }

    // GET - Successful requests

    [Fact]
    public async Task GetProjects_WhenNoFilterIsProvided_ReturnsAllProjects()
    {
        // Arrange
        var (activeProject, archivedProject) =
            await SeedProjectsAsync();

        // Act
        using var response = await _client!
            .GetAsync("/api/projects");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content
            .ReadFromJsonAsync<List<ProjectDto>>(_jsonOptions);

        Assert.NotNull(body);
        Assert.Equal(2, body.Count);

        var actualActive = Assert.Single(
            body, p => p.Id == activeProject.Id);

        var actualArchived = Assert.Single(
            body, p => p.Id == archivedProject.Id);

        Assert.Equal(activeProject.Name, actualActive.Name);
        Assert.Equal(activeProject.Description, actualActive.Description);
        Assert.Equal(activeProject.Category, actualActive.Category);
        Assert.False(actualActive.IsArchived);

        Assert.Equal(archivedProject.Name, actualArchived.Name);
        Assert.Equal(archivedProject.Description, actualArchived.Description);
        Assert.Equal(archivedProject.Category, actualArchived.Category);
        Assert.True(actualArchived.IsArchived);
    }

    [Theory]
    [InlineData("All", true, true)]
    [InlineData("Active", true, false)]
    [InlineData("Archived", false, true)]
    [InlineData("active", true, false)]
    [InlineData("ARCHIVED", false, true)]
    public async Task GetProjects_WhenFilterIsValid_ReturnsMatchingProjects(
        string status,
        bool includesActive,
        bool includesArchived)
    {
        // Arrange
        var (activeProject, archivedProject) =
            await SeedProjectsAsync();

        var expectedIds = new List<int>();

        if (includesActive)
        {
            expectedIds.Add(activeProject.Id);
        }

        if (includesArchived)
        {
            expectedIds.Add(archivedProject.Id);
        }

        // Act
        using var response = await _client!
            .GetAsync($"/api/projects?status={status}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content
            .ReadFromJsonAsync<List<ProjectDto>>(_jsonOptions);

        Assert.NotNull(body);
        Assert.Equal(expectedIds.Count, body.Count);

        Assert.Equal(
            expectedIds.OrderBy(id => id).ToArray(),
            body.Select(p => p.Id).OrderBy(id => id).ToArray());

        foreach (var project in body)
        {
            if (project.Id == activeProject.Id)
            {
                Assert.False(project.IsArchived);
            }
            else
            {
                Assert.True(project.IsArchived);
            }
        }
    }

    [Fact]
    public async Task GetProjects_WhenNoProjectsExist_ReturnsEmptyCollection()
    {
        // Arrange & Act
        using var response = await _client!
            .GetAsync("/api/projects");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content
            .ReadFromJsonAsync<List<ProjectDto>>(_jsonOptions);

        Assert.NotNull(body);
        Assert.Empty(body);
    }

    // GET - Invalid requests

    [Theory]
    [InlineData("Unknown")]
    [InlineData("0")]
    [InlineData("1")]
    [InlineData("2")]
    [InlineData("999")]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("Active,Archived")]
    public async Task GetProjects_WhenFilterIsInvalid_ReturnsBadRequest(
        string status)
    {
        // Arrange
        var encodedStatus = Uri.EscapeDataString(status);
        var url = $"/api/projects?status={encodedStatus}";

        // Act
        using var response = await _client!.GetAsync(url);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var body = await response.Content
            .ReadFromJsonAsync<ValidationProblemDetails>();

        Assert.NotNull(body);
        Assert.Equal(400, body.Status);
        Assert.NotEmpty(body.Errors);
        Assert.Contains("status", body.Errors.Keys);
    }

    // Test helpers

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task GetProjectById_WhenProjectExists_ReturnsMatchingProject(bool archived)
    {
        var (activeProject, archivedProject) = await SeedProjectsAsync();
        var project = archived ? archivedProject : activeProject;

        using var response = await _client!.GetAsync($"/api/projects/{project.Id}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<ProjectDto>(_jsonOptions);
        Assert.Equal(new ProjectDto(project.Id, project.Name, project.Description, project.Category, archived), body);
    }

    [Theory]
    [InlineData("not-an-id")]
    [InlineData("1.5")]
    [InlineData("2147483648")]
    [InlineData("0")]
    [InlineData("-1")]
    public async Task GetProjectById_WhenIdIsInvalid_ReturnsValidationProblemDetails(string id)
    {
        using var response = await _client!.GetAsync($"/api/projects/{id}");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var body = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.NotNull(body);
        Assert.Equal(400, body.Status);
        Assert.NotEmpty(body.Errors["id"]);
    }

    [Fact]
    public async Task GetProjectById_WhenProjectIsMissing_ReturnsProblemDetails()
    {
        using var response = await _client!.GetAsync($"/api/projects/{int.MaxValue}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var body = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.NotNull(body);
        Assert.Equal(404, body.Status);
        Assert.Equal("Project not found.", body.Title);
    }

    [Fact]
    public async Task UpdateProject_WhenActive_PersistsAllFieldsAndAcceptsAnIdenticalRetry()
    {
        var (project, _) = await SeedProjectsAsync();
        var url = $"/api/projects/{project.Id}";
        var request = new { name = "Updated name", description = "Updated description", category = "mobile" };
        var expected = new ProjectDto(project.Id, request.name, request.description, ProjectCategory.Mobile, false);
        var client = _client!;

        using var first = await client.PutAsJsonAsync(url, request);
        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(expected, await first.Content.ReadFromJsonAsync<ProjectDto>(_jsonOptions));
        Assert.Equal(expected, await client.GetFromJsonAsync<ProjectDto>(url, _jsonOptions));

        using var retry = await client.PutAsJsonAsync(url, request);
        Assert.Equal(HttpStatusCode.OK, retry.StatusCode);
        Assert.Equal(expected, await retry.Content.ReadFromJsonAsync<ProjectDto>(_jsonOptions));
    }

    [Theory]
    [InlineData("{}", "name")]
    [InlineData("""{"name":"Updated name","description":" ","category":"Mobile"}""", "description")]
    [InlineData("""{"name":"Updated name","description":"Updated description"}""", "category")]
    [InlineData("""{"name":"Updated name","description":"Updated description","category":"Unknown"}""", "category")]
    [InlineData("""{"name":"Updated name","description":"Updated description","category":"Web, Mobile"}""", "category")]
    [InlineData("""{"name":"Updated name","description":"Updated description","category":"2"}""", "category")]
    [InlineData("""{"name":"Updated name","description":"Updated description","category":2}""", "category")]
    public async Task UpdateProject_WhenInputIsInvalid_PreservesAllFields(string json, string field)
    {
        var (project, _) = await SeedProjectsAsync();
        var url = $"/api/projects/{project.Id}";
        var client = _client!;

        using var content = new StringContent(json, Encoding.UTF8, "application/json");
        using var response = await client.PutAsync(url, content);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var body = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.NotNull(body);
        Assert.Equal(400, body.Status);
        Assert.Contains(body.Errors.Keys, key => key.Equals(field, StringComparison.OrdinalIgnoreCase)
            || key.Equals($"$.{field}", StringComparison.OrdinalIgnoreCase));
        Assert.Equal(new ProjectDto(project.Id, project.Name, project.Description, project.Category, false),
            await client.GetFromJsonAsync<ProjectDto>(url, _jsonOptions));
    }

    [Fact]
    public async Task UpdateProject_WhenArchived_ReturnsConflictAndPreservesAllFields()
    {
        var (_, project) = await SeedProjectsAsync();
        var url = $"/api/projects/{project.Id}";
        var client = _client!;

        using var response = await client.PutAsJsonAsync(
            url, new { name = "Updated name", description = "Updated description", category = "Mobile" });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var body = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.NotNull(body);
        Assert.Equal(409, body.Status);
        Assert.Equal("Cannot modify an archived project.", body.Title);
        Assert.Equal(new ProjectDto(project.Id, project.Name, project.Description, project.Category, true),
            await client.GetFromJsonAsync<ProjectDto>(url, _jsonOptions));
    }

    [Theory]
    [InlineData("not-an-id", HttpStatusCode.BadRequest)]
    [InlineData("0", HttpStatusCode.BadRequest)]
    [InlineData("2147483648", HttpStatusCode.BadRequest)]
    [InlineData("2147483647", HttpStatusCode.NotFound)]
    public async Task UpdateProject_WhenIdIsInvalidOrMissing_ReturnsProblemDetails(string id, HttpStatusCode status)
    {
        using var response = await _client!.PutAsJsonAsync(
            $"/api/projects/{id}", new { name = "Updated name", description = "Updated description", category = "Mobile" });

        Assert.Equal(status, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        if (status == HttpStatusCode.BadRequest)
        {
            var body = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
            Assert.Equal(400, body?.Status);
            Assert.True(body!.Errors.ContainsKey("id"));
        }
        else
        {
            var body = await response.Content.ReadFromJsonAsync<ProblemDetails>();
            Assert.Equal(404, body?.Status);
            Assert.Equal("Project not found.", body!.Title);
        }
    }

    [Fact]
    public async Task ArchiveAndRestore_MoveProjectBetweenFiltersAndPreserveItsDetails()
    {
        var (project, _) = await SeedProjectsAsync();
        var url = $"/api/projects/{project.Id}";
        var client = _client!;
        var original = new ProjectDto(project.Id, project.Name, project.Description, project.Category, false);
        var edit = new { name = project.Name, description = project.Description, category = "Web" };

        using var archive = await client.PostAsync($"{url}/archive", null);
        Assert.Equal(HttpStatusCode.NoContent, archive.StatusCode);
        Assert.Empty(await archive.Content.ReadAsByteArrayAsync());
        var archived = original with { IsArchived = true };
        Assert.Equal(archived, await client.GetFromJsonAsync<ProjectDto>(url, _jsonOptions));
        Assert.Contains(archived, (await client.GetFromJsonAsync<ProjectDto[]>(
            "/api/projects?status=Archived", _jsonOptions))!);
        Assert.DoesNotContain((await client.GetFromJsonAsync<ProjectDto[]>(
            "/api/projects?status=Active", _jsonOptions))!, p => p.Id == project.Id);
        using var rejectedEdit = await client.PutAsJsonAsync(url, edit);
        Assert.Equal(HttpStatusCode.Conflict, rejectedEdit.StatusCode);

        using var restore = await client.PostAsync($"{url}/restore", null);
        Assert.Equal(HttpStatusCode.NoContent, restore.StatusCode);
        Assert.Empty(await restore.Content.ReadAsByteArrayAsync());
        Assert.Equal(original, await client.GetFromJsonAsync<ProjectDto>(url, _jsonOptions));
        Assert.Contains(original, (await client.GetFromJsonAsync<ProjectDto[]>(
            "/api/projects?status=Active", _jsonOptions))!);
        Assert.DoesNotContain((await client.GetFromJsonAsync<ProjectDto[]>(
            "/api/projects?status=Archived", _jsonOptions))!, p => p.Id == project.Id);
        using var acceptedEdit = await client.PutAsJsonAsync(url, edit);
        Assert.Equal(HttpStatusCode.OK, acceptedEdit.StatusCode);
    }

    [Theory]
    [InlineData("archive", "Cannot archive an archived project.")]
    [InlineData("restore", "Cannot restore an active project.")]
    public async Task ArchiveState_ConcurrentDuplicates_OnlyOneSucceeds(string action, string conflictTitle)
    {
        var (active, archived) = await SeedProjectsAsync();
        var project = action == "archive" ? active : archived;
        var url = $"/api/projects/{project.Id}";
        var client = _client!;

        var responses = await Task.WhenAll(client.PostAsync($"{url}/{action}", null),
            client.PostAsync($"{url}/{action}", null));
        using var first = responses[0];
        using var second = responses[1];
        Assert.Single(responses, response => response.StatusCode == HttpStatusCode.NoContent);
        var rejected = Assert.Single(responses, response => response.StatusCode == HttpStatusCode.Conflict);
        Assert.Equal("application/problem+json", rejected.Content.Headers.ContentType?.MediaType);
        var problem = await rejected.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.Equal(409, problem?.Status);
        Assert.Equal(conflictTitle, problem?.Title);

        Assert.Equal(new ProjectDto(project.Id, project.Name, project.Description, project.Category, !project.IsArchived),
            await client.GetFromJsonAsync<ProjectDto>(url, _jsonOptions));
    }

    [Theory]
    [InlineData("archive", "0", HttpStatusCode.BadRequest)]
    [InlineData("archive", "invalid", HttpStatusCode.BadRequest)]
    [InlineData("archive", "2147483647", HttpStatusCode.NotFound)]
    [InlineData("restore", "-1", HttpStatusCode.BadRequest)]
    [InlineData("restore", "2147483648", HttpStatusCode.BadRequest)]
    [InlineData("restore", "2147483647", HttpStatusCode.NotFound)]
    public async Task ArchiveState_InvalidOrMissingId_ReturnsProblemDetails(string action, string id, HttpStatusCode status)
    {
        using var response = await _client!.PostAsync($"/api/projects/{id}/{action}", null);

        Assert.Equal(status, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        if (status == HttpStatusCode.BadRequest)
        {
            var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
            Assert.Equal(400, problem?.Status);
            Assert.Contains("id", problem!.Errors.Keys);
        }
        else
        {
            var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
            Assert.Equal(404, problem?.Status);
            Assert.Equal("Project not found.", problem?.Title);
        }
    }

    [Fact]
    public async Task DeleteProject_ConcurrentRequests_RemoveOnlyTheTargetProject()
    {
        var (active, archived) = await SeedProjectsAsync();
        var client = _client!;
        var url = $"/api/projects/{archived.Id}";

        var responses = await Task.WhenAll(client.DeleteAsync(url), client.DeleteAsync(url));
        using var first = responses[0];
        using var second = responses[1];

        var deleted = Assert.Single(responses, response => response.StatusCode == HttpStatusCode.NoContent);
        Assert.Empty(await deleted.Content.ReadAsByteArrayAsync());
        var missing = Assert.Single(responses, response => response.StatusCode == HttpStatusCode.NotFound);
        Assert.Equal("application/problem+json", missing.Content.Headers.ContentType?.MediaType);
        var problem = await missing.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.Equal(404, problem?.Status);
        Assert.Equal("Project not found.", problem?.Title);

        using var detail = await client.GetAsync(url);
        Assert.Equal(HttpStatusCode.NotFound, detail.StatusCode);
        var remaining = Assert.Single((await client.GetFromJsonAsync<ProjectDto[]>(
            "/api/projects?status=All", _jsonOptions))!);
        Assert.Equal(new ProjectDto(active.Id, active.Name, active.Description, active.Category, false), remaining);
        Assert.Empty((await client.GetFromJsonAsync<ProjectDto[]>("/api/projects?status=Archived", _jsonOptions))!);
    }

    [Fact]
    public async Task DeleteAndRestore_ConcurrentRequests_OnlyOneSucceeds()
    {
        var (_, project) = await SeedProjectsAsync();
        var client = _client!;
        var url = $"/api/projects/{project.Id}";

        var responses = await Task.WhenAll(client.DeleteAsync(url), client.PostAsync($"{url}/restore", null));
        using var deletion = responses[0];
        using var restoration = responses[1];

        if (deletion.StatusCode == HttpStatusCode.NoContent)
        {
            Assert.Equal(HttpStatusCode.NotFound, restoration.StatusCode);
            using var detail = await client.GetAsync(url);
            Assert.Equal(HttpStatusCode.NotFound, detail.StatusCode);
        }
        else
        {
            Assert.Equal(HttpStatusCode.Conflict, deletion.StatusCode);
            Assert.Equal(HttpStatusCode.NoContent, restoration.StatusCode);
            Assert.Equal(new ProjectDto(project.Id, project.Name, project.Description, project.Category, false),
                await client.GetFromJsonAsync<ProjectDto>(url, _jsonOptions));
        }
    }

    [Fact]
    public async Task DeleteProject_WhenProjectHasBeenRestored_ReturnsConflictAndPreservesFields()
    {
        var (_, project) = await SeedProjectsAsync();
        var client = _client!;
        var url = $"/api/projects/{project.Id}";
        using var restore = await client.PostAsync($"{url}/restore", null);
        Assert.Equal(HttpStatusCode.NoContent, restore.StatusCode);

        using var response = await client.DeleteAsync(url);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.Equal(409, problem?.Status);
        Assert.Equal("Cannot delete an active project.", problem?.Title);
        Assert.Equal(new ProjectDto(project.Id, project.Name, project.Description, project.Category, false),
            await client.GetFromJsonAsync<ProjectDto>(url, _jsonOptions));
    }

    [Theory]
    [InlineData("invalid")]
    [InlineData("0")]
    [InlineData("2147483648")]
    public async Task DeleteProject_WhenIdIsInvalid_ReturnsValidationProblemDetails(string id)
    {
        using var response = await _client!.DeleteAsync($"/api/projects/{id}");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.Equal(400, problem?.Status);
        Assert.NotEmpty(problem!.Errors["id"]);
    }

    private async Task<(Project Active, Project Archived)> SeedProjectsAsync()
    {
        await using var context =
            _sqlServerFixture.CreateDbContext(_databaseName);

        var activeProject = new Project(
            "Foundry",
            "Personal project manager",
            ProjectCategory.Web);

        var archivedProject = new Project(
            "Legacy Project",
            "An archived desktop application",
            ProjectCategory.Desktop);

        archivedProject.Archive();

        await context.Projects.AddRangeAsync(
            activeProject,
            archivedProject);

        await context.SaveChangesAsync();

        return (activeProject, archivedProject);
    }
}
