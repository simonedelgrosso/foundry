using Foundry.Application.Abstractions.Persistence;
using Foundry.Application.Exceptions;
using Foundry.Application.Projects.DeleteProject;
using Foundry.Domain.Enums;
using Foundry.Domain.Models;
using Moq;

namespace Foundry.Application.Tests.Projects.DeleteProject;

public class DeleteProjectUseCaseTests
{
    private const int Id = 42;
    private readonly Mock<IProjectRepository> _repository = new(MockBehavior.Strict);

    [Fact]
    public async Task ExecuteAsync_WhenDeleted_DoesNotReadProject()
    {
        using var cancellation = new CancellationTokenSource();
        _repository.Setup(repo => repo.TryDeleteArchivedAsync(Id, cancellation.Token)).ReturnsAsync(true);

        var result = await new DeleteProjectUseCase(_repository.Object).ExecuteAsync(Id, cancellation.Token);

        Assert.Equal(DeleteProjectResult.Deleted, result);
        _repository.Verify(repo => repo.TryDeleteArchivedAsync(Id, cancellation.Token), Times.Once);
    }

    [Theory]
    [InlineData(true, DeleteProjectResult.Conflict)]
    [InlineData(false, DeleteProjectResult.NotFound)]
    public async Task ExecuteAsync_WhenNoRowIsDeleted_ClassifiesCurrentState(bool exists, DeleteProjectResult expected)
    {
        using var cancellation = new CancellationTokenSource();
        var project = exists ? new Project("Foundry", "Project manager", ProjectCategory.Web) : null;
        var sequence = new MockSequence();
        _repository.InSequence(sequence)
            .Setup(repo => repo.TryDeleteArchivedAsync(Id, cancellation.Token)).ReturnsAsync(false);
        _repository.InSequence(sequence)
            .Setup(repo => repo.GetByIdAsync(Id, cancellation.Token)).ReturnsAsync(project);

        var result = await new DeleteProjectUseCase(_repository.Object).ExecuteAsync(Id, cancellation.Token);

        Assert.Equal(expected, result);
    }

    [Fact]
    public async Task ExecuteAsync_WhenIdIsInvalid_RejectsBeforeAccessingRepository()
    {
        var error = await Assert.ThrowsAsync<ApplicationValidationException>(
            () => new DeleteProjectUseCase(_repository.Object).ExecuteAsync(0));

        Assert.Equal("id", error.ParamName);
        _repository.VerifyNoOtherCalls();
    }
}
