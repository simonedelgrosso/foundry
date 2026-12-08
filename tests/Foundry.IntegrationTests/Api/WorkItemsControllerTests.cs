using System.Net;
using System.Net.Http.Json;
using System.Text;
using Foundry.Domain.Enums;
using Foundry.Domain.Models;
using Foundry.IntegrationTests.Fixtures;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Foundry.IntegrationTests.Api;

public sealed class WorkItemsControllerTests(SqlServerFixture fixture) : IClassFixture<SqlServerFixture>, IAsyncLifetime
{
    private readonly string _database = $"FoundryWorkItems_{Guid.NewGuid():N}";
    private FoundryWebApplicationFactory? _factory;
    private HttpClient _client = null!;
    private int _projectId;
    private int _otherProjectId;
    private string Collection => $"/api/projects/{_projectId}/work-items";

    public async Task InitializeAsync()
    {
        await using var db = fixture.CreateDbContext(_database);
        await db.Database.MigrateAsync();
        var project = new Project("Client", "Tracks client changes.", ProjectCategory.Web);
        var other = new Project("Backend", "Tracks backend changes.", ProjectCategory.Other);
        db.Projects.AddRange(project, other);
        await db.SaveChangesAsync();
        _projectId = project.Id;
        _otherProjectId = other.Id;
        _factory = new FoundryWebApplicationFactory(fixture.GetConnectionString(_database));
        _client = _factory.CreateClient();
    }

    public async Task DisposeAsync()
    {
        _client?.Dispose();
        if (_factory is not null)
        {
            await _factory.DisposeAsync();
        }

        await using var db = fixture.CreateDbContext(_database);
        await db.Database.EnsureDeletedAsync();
    }

    [Fact]
    public async Task CreateAndEdit_PersistDefaultsOptionalTextAndCombinedFilters()
    {
        Assert.Empty((await _client.GetFromJsonAsync<WorkItemResponse[]>(Collection))!);
        var item = await CreateAsync("Investigate filter");
        Assert.Equal(_projectId, item.ProjectId);
        Assert.Equal("Task", item.Type);
        Assert.Equal("Open", item.Status);
        Assert.Equal("Medium", item.Priority);
        Assert.Null(item.Description);
        Assert.Null(item.CompletionCriteria);

        var unrelated = await CreateAsync("Update copy", "High");
        using var updated = await _client.PutAsJsonAsync($"{Collection}/{item.Id}",
            UpdateRequest("Filter resets", "Bug", "Done", "High"));
        Assert.Equal(HttpStatusCode.OK, updated.StatusCode);
        var saved = await _client.GetFromJsonAsync<WorkItemResponse>($"{Collection}/{item.Id}");
        Assert.Equal(new WorkItemResponse(item.Id, _projectId, "Bug", "Filter resets",
            "Open the project.", "The filter stays selected.", "Done", "High"), saved);

        var filtered = await _client.GetFromJsonAsync<WorkItemResponse[]>($"{Collection}?status=done&priority=high");
        Assert.Equal(saved, Assert.Single(filtered!));
        var high = await _client.GetFromJsonAsync<WorkItemResponse[]>($"{Collection}?priority=High");
        Assert.Contains(high!, row => row.Id == unrelated.Id);
    }

    [Fact]
    public async Task ProjectScopingAndDelete_LeaveOtherProjectsAndItemsIntact()
    {
        var first = await CreateAsync("Duplicate");
        var second = await CreateAsync("Keep this");
        var wrongItemUrl = $"/api/projects/{_otherProjectId}/work-items/{first.Id}";
        using var wrongGet = await _client.GetAsync(wrongItemUrl);
        using var wrongPut = await _client.PutAsJsonAsync(wrongItemUrl, UpdateRequest("Wrong project"));
        using var wrongDelete = await _client.DeleteAsync(wrongItemUrl);
        Assert.Equal(HttpStatusCode.NotFound, wrongGet.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, wrongPut.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, wrongDelete.StatusCode);

        using var deleted = await _client.DeleteAsync($"{Collection}/{first.Id}");
        using var repeated = await _client.DeleteAsync($"{Collection}/{first.Id}");
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, repeated.StatusCode);
        Assert.Equal(second, Assert.Single((await _client.GetFromJsonAsync<WorkItemResponse[]>(Collection))!));
    }

    [Fact]
    public async Task ArchivedProject_IsReadableRejectsWritesAndCascadesWhenDeleted()
    {
        var item = await CreateAsync("Keep while archived");
        await ChangeArchiveStateAsync("archive");

        using var create = await _client.PostAsJsonAsync(Collection, new { type = "Bug", title = "New bug" });
        using var edit = await _client.PutAsJsonAsync($"{Collection}/{item.Id}", UpdateRequest("Edited"));
        using var delete = await _client.DeleteAsync($"{Collection}/{item.Id}");

        Assert.Equal(HttpStatusCode.Conflict, create.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, edit.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, delete.StatusCode);
        Assert.Equal(item, await _client.GetFromJsonAsync<WorkItemResponse>($"{Collection}/{item.Id}"));
        Assert.Equal(item, Assert.Single((await _client.GetFromJsonAsync<WorkItemResponse[]>(Collection))!));

        await ChangeArchiveStateAsync("restore");
        using var restoredEdit = await _client.PutAsJsonAsync($"{Collection}/{item.Id}", UpdateRequest("Restored"));
        Assert.Equal(HttpStatusCode.OK, restoredEdit.StatusCode);
        await ChangeArchiveStateAsync("archive");

        using var projectDelete = await _client.DeleteAsync($"/api/projects/{_projectId}");
        Assert.Equal(HttpStatusCode.NoContent, projectDelete.StatusCode);
        using var missing = await _client.GetAsync(Collection);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        await using var db = fixture.CreateDbContext(_database);
        Assert.False(await db.WorkItems.AnyAsync(row => row.ProjectId == _projectId));
        Assert.True(await db.Projects.AnyAsync(project => project.Id == _otherProjectId));
    }

    [Fact]
    public async Task InvalidInput_ReturnsProblemDetailsAndLeavesStoredValuesUntouched()
    {
        var item = await CreateAsync("Original");
        using var invalidBody = new StringContent(
            """{"type":"Bug","title":"Edited","status":"Done","priority":1}""", Encoding.UTF8, "application/json");
        using var invalidUpdate = await _client.PutAsync($"{Collection}/{item.Id}", invalidBody);
        using var combinedStatus = await _client.PutAsJsonAsync($"{Collection}/{item.Id}",
            UpdateRequest("Edited", status: "Open, InProgress"));
        using var invalidFilter = await _client.GetAsync($"{Collection}?priority=Low&status=3");
        using var invalidRoute = await _client.GetAsync($"{Collection}/0");
        using var invalidTitle = await _client.PostAsJsonAsync(Collection, new { type = "Task", title = " " });
        foreach (var response in new[] { invalidUpdate, combinedStatus, invalidFilter, invalidRoute, invalidTitle })
        {
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        }

        Assert.Equal(item, Assert.Single((await _client.GetFromJsonAsync<WorkItemResponse[]>(Collection))!));
    }

    [Theory]
    [InlineData("create")]
    [InlineData("update")]
    [InlineData("delete")]
    public async Task WriteWaitingForArchive_RejectsAfterArchiveCommits(string operation)
    {
        var item = await CreateAsync("Original");
        await using var connection = new SqlConnection(fixture.GetConnectionString(_database));
        await connection.OpenAsync();
        await using var archive = (SqlTransaction)await connection.BeginTransactionAsync();
        await using var command = connection.CreateCommand();
        command.Transaction = archive;
        command.CommandText = "UPDATE dbo.Projects SET IsArchived = 1 WHERE Id = @id";
        command.Parameters.AddWithValue("@id", _projectId);
        Assert.Equal(1, await command.ExecuteNonQueryAsync());

        var pendingWrite = operation switch
        {
            "create" => _client.PostAsJsonAsync(Collection, new { type = "Task", title = "Late item" }),
            "update" => _client.PutAsJsonAsync($"{Collection}/{item.Id}", UpdateRequest("Late change")),
            "delete" => _client.DeleteAsync($"{Collection}/{item.Id}"),
            _ => throw new ArgumentOutOfRangeException(nameof(operation))
        };

        // Observe the blocked SQL request so the test cannot pass just by starting the write after commit.
        await using var observer = new SqlConnection(fixture.GetConnectionString(_database));
        await observer.OpenAsync();
        await using var observe = observer.CreateCommand();
        observe.CommandText = """
            SELECT COUNT(*) FROM sys.dm_exec_requests
            WHERE blocking_session_id = @session AND database_id = DB_ID()
            """;
        observe.Parameters.AddWithValue("@session", connection.ServerProcessId);
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(15));
        while ((int)(await observe.ExecuteScalarAsync(timeout.Token))! == 0)
        {
            Assert.False(pendingWrite.IsCompleted);
            await Task.Delay(TimeSpan.FromMilliseconds(50), timeout.Token);
        }

        await archive.CommitAsync();
        using var response = await pendingWrite;
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal(item, Assert.Single((await _client.GetFromJsonAsync<WorkItemResponse[]>(Collection))!));
    }

    private async Task<WorkItemResponse> CreateAsync(string title, string? priority = null)
    {
        var request = new Dictionary<string, string> { ["type"] = "Task", ["title"] = title };
        if (priority is not null)
        {
            request["priority"] = priority;
        }

        using var response = await _client.PostAsJsonAsync(Collection, request);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var item = (await response.Content.ReadFromJsonAsync<WorkItemResponse>())!;
        Assert.EndsWith($"{Collection}/{item.Id}", response.Headers.Location?.OriginalString);
        Assert.Equal(item, await _client.GetFromJsonAsync<WorkItemResponse>(response.Headers.Location));
        return item;
    }

    private async Task ChangeArchiveStateAsync(string action)
    {
        using var response = await _client.PostAsync($"/api/projects/{_projectId}/{action}", null);
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    private static object UpdateRequest(string title, string type = "Task", string status = "Open", string priority = "Medium") =>
        new
        {
            type, title, status, priority,
            description = "Open the project.",
            completionCriteria = "The filter stays selected."
        };

    private sealed record WorkItemResponse(int Id, int ProjectId, string Type, string Title,
        string? Description, string? CompletionCriteria, string Status, string Priority);
}
