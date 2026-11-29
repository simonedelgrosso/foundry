using Foundry.Application.Abstractions.Persistence;
using Foundry.Application.Exceptions;
using Foundry.Application.Projects.Dtos;
using Foundry.Application.Projects.GetProjectById;
using Foundry.Domain.Enums;
using Foundry.Domain.Models;
using Moq;

namespace Foundry.Application.Tests.Projects.GetProjectById;

public class GetProjectByIdUseCaseTests
{
    [Fact]
    public async Task ExecuteAsync_ExistingProject_MapsFieldsAndForwardsCancellationToken()
    {
        const int id = 42;
        using var cancellation = new CancellationTokenSource();
        var project = new Project("Foundry", "Personal project manager", ProjectCategory.Web);
        typeof(Project).GetProperty(nameof(Project.Id))!.SetValue(project, id);
        project.Archive();

        var repository = new Mock<IProjectRepository>(MockBehavior.Strict);
        repository.Setup(repo => repo.GetByIdAsync(id, cancellation.Token)).ReturnsAsync(project);
        var useCase = new GetProjectByIdUseCase(repository.Object);

        var result = await useCase.ExecuteAsync(id, cancellation.Token);

        Assert.Equal(new ProjectDto(id, "Foundry", "Personal project manager", ProjectCategory.Web, true), result);
        repository.Verify(repo => repo.GetByIdAsync(id, cancellation.Token), Times.Once);
    }

    [Fact]
    public async Task ExecuteAsync_MissingProject_ReturnsNull()
    {
        var repository = new Mock<IProjectRepository>(MockBehavior.Strict);
        repository.Setup(repo => repo.GetByIdAsync(42, CancellationToken.None)).ReturnsAsync((Project?)null);
        var useCase = new GetProjectByIdUseCase(repository.Object);

        var result = await useCase.ExecuteAsync(42);

        Assert.Null(result);
        repository.Verify(repo => repo.GetByIdAsync(42, CancellationToken.None), Times.Once);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task ExecuteAsync_InvalidId_RejectsBeforeQueryingRepository(int id)
    {
        var repository = new Mock<IProjectRepository>(MockBehavior.Strict);
        var useCase = new GetProjectByIdUseCase(repository.Object);

        await Assert.ThrowsAsync<ApplicationValidationException>("id", () => useCase.ExecuteAsync(id));

        repository.VerifyNoOtherCalls();
    }
}
