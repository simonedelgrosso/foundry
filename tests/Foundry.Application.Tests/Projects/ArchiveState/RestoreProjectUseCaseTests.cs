using Foundry.Application.Abstractions.Persistence;
using Foundry.Application.Projects.ArchiveState;
using Foundry.Domain.Enums;
using Foundry.Domain.Models;
using Moq;

namespace Foundry.Application.Tests.Projects.ArchiveState;

public class RestoreProjectUseCaseTests
{
    private const int Id = 42;
    private readonly Mock<IProjectRepository> _repository = new(MockBehavior.Strict);

    [Fact]
    public async Task ExecuteAsync_WhenArchived_SavesActiveState()
    {
        using var cancellation = new CancellationTokenSource();
        var project = CreateArchivedProject();
        _repository.Setup(repo => repo.GetByIdAsync(Id, cancellation.Token)).ReturnsAsync(project);
        _repository.Setup(repo => repo.TrySaveArchiveStateAsync(
            It.Is<Project>(p => p == project && !p.IsArchived), cancellation.Token)).ReturnsAsync(true);

        var result = await new RestoreProjectUseCase(_repository.Object).ExecuteAsync(Id, cancellation.Token);

        Assert.Equal(ArchiveStateResult.Changed, result);
        _repository.Verify(repo => repo.TrySaveArchiveStateAsync(project, cancellation.Token), Times.Once);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task ExecuteAsync_WhenConditionalWriteFails_DistinguishesConflictFromMissing(bool stillExists)
    {
        var project = CreateArchivedProject();
        var current = stillExists ? new Project("Foundry", "Personal project manager", ProjectCategory.Web) : null;
        _repository.SetupSequence(repo => repo.GetByIdAsync(Id, CancellationToken.None))
            .ReturnsAsync(project)
            .ReturnsAsync(current);
        _repository.Setup(repo => repo.TrySaveArchiveStateAsync(project, CancellationToken.None)).ReturnsAsync(false);

        var result = await new RestoreProjectUseCase(_repository.Object).ExecuteAsync(Id);

        Assert.Equal(stillExists ? ArchiveStateResult.Conflict : ArchiveStateResult.NotFound, result);
        _repository.Verify(repo => repo.GetByIdAsync(Id, CancellationToken.None), Times.Exactly(2));
    }

    private static Project CreateArchivedProject()
    {
        var project = new Project("Foundry", "Personal project manager", ProjectCategory.Web);
        project.Archive();
        return project;
    }
}
