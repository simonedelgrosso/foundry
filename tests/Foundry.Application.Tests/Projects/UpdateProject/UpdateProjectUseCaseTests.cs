using Foundry.Application.Abstractions.Persistence;
using Foundry.Application.Projects.Dtos;
using Foundry.Application.Projects.UpdateProject;
using Foundry.Domain.Enums;
using Foundry.Domain.Exceptions;
using Foundry.Domain.Models;
using Moq;

namespace Foundry.Application.Tests.Projects.UpdateProject;

public class UpdateProjectUseCaseTests
{
    private const int Id = 42;
    private static readonly UpdateProjectRequest Request = new("New name", "New description", ProjectCategory.Mobile);
    private readonly Mock<IProjectRepository> _repository = new(MockBehavior.Strict);

    [Fact]
    public async Task ExecuteAsync_WhenActive_PersistsTheUpdatedProjectAndReturnsItsDetails()
    {
        using var cancellation = new CancellationTokenSource();
        var project = ExistingProject();
        _repository.Setup(repo => repo.GetByIdAsync(Id, cancellation.Token)).ReturnsAsync(project);
        _repository.Setup(repo => repo.TryUpdateActiveAsync(project, cancellation.Token)).ReturnsAsync(true);

        var result = await new UpdateProjectUseCase(_repository.Object).ExecuteAsync(Id, Request, cancellation.Token);

        var updated = Assert.IsType<UpdateProjectResult.Updated>(result);
        Assert.Equal(new ProjectDto(Id, Request.Name, Request.Description, Request.Category, false), updated.Project);
        _repository.Verify(repo => repo.TryUpdateActiveAsync(
            It.Is<Project>(p => p.Name == Request.Name && p.Description == Request.Description && p.Category == Request.Category),
            cancellation.Token), Times.Once);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ExecuteAsync_WhenMissingOrArchived_SkipsTheWrite(bool archived)
    {
        var project = archived ? ExistingProject() : null;
        project?.Archive();
        _repository.Setup(repo => repo.GetByIdAsync(Id, CancellationToken.None)).ReturnsAsync(project);

        var result = await new UpdateProjectUseCase(_repository.Object).ExecuteAsync(Id, Request);

        if (archived)
        {
            Assert.IsType<UpdateProjectResult.Archived>(result);
        }
        else
        {
            Assert.IsType<UpdateProjectResult.NotFound>(result);
        }

        _repository.Verify(repo => repo.TryUpdateActiveAsync(It.IsAny<Project>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ExecuteAsync_WhenDomainValidationFails_SkipsTheWrite()
    {
        var project = ExistingProject();
        _repository.Setup(repo => repo.GetByIdAsync(Id, CancellationToken.None)).ReturnsAsync(project);

        await Assert.ThrowsAsync<DomainValidationException>(
            "category", () => new UpdateProjectUseCase(_repository.Object)
                .ExecuteAsync(Id, Request with { Category = (ProjectCategory)99 }));

        _repository.Verify(repo => repo.TryUpdateActiveAsync(It.IsAny<Project>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ExecuteAsync_WhenConditionalWriteFails_DistinguishesMissingFromArchived(bool archived)
    {
        var project = ExistingProject();
        var current = archived ? ExistingProject() : null;
        current?.Archive();
        _repository.SetupSequence(repo => repo.GetByIdAsync(Id, CancellationToken.None))
            .ReturnsAsync(project)
            .ReturnsAsync(current);
        _repository.Setup(repo => repo.TryUpdateActiveAsync(project, CancellationToken.None)).ReturnsAsync(false);

        var result = await new UpdateProjectUseCase(_repository.Object).ExecuteAsync(Id, Request);

        if (archived)
        {
            Assert.IsType<UpdateProjectResult.Archived>(result);
        }
        else
        {
            Assert.IsType<UpdateProjectResult.NotFound>(result);
        }
    }

    private static Project ExistingProject()
    {
        var project = new Project("Original name", "Original description", ProjectCategory.Web);
        typeof(Project).GetProperty(nameof(Project.Id))!.SetValue(project, Id);
        return project;
    }
}
