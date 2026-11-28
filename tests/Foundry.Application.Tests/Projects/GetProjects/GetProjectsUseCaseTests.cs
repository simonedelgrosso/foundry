using Moq;

using Foundry.Domain.Models;
using Foundry.Domain.Enums;
using Foundry.Application.Projects.GetProjects;
using Foundry.Application.Abstractions.Persistence;
using Foundry.Application.Projects.Filters;
using Foundry.Application.Exceptions;

namespace Foundry.Application.Tests.Projects.GetProjects
{
    public class GetProjectsUseCaseTests
    {
        [Fact]
        public async Task ExecuteAsync_ValidFilter_ShouldReturnMappedProjects()
        {
            // Arrange
            var mockProjectRepository = new Mock<IProjectRepository>();

            var firstProject = new Project(
                "Project 1",
                "Description 1",
                ProjectCategory.Web);

            var secondProject = new Project(
                "Project 2",
                "Description 2",
                ProjectCategory.Mobile);

            typeof(Project)
                .GetProperty(nameof(Project.Id))!
                .SetValue(firstProject, 1);

            typeof(Project)
                .GetProperty(nameof(Project.Id))!
                .SetValue(secondProject, 2);

            secondProject.Archive();

            var projects = new List<Project>
            {
                firstProject,
                secondProject
            };

            mockProjectRepository
                .Setup(repo => repo.GetProjectsAsync(
                    ProjectStatusFilter.All,
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(projects);

            var useCase = new GetProjectsUseCase(mockProjectRepository.Object);

            // Act
            var result = await useCase.ExecuteAsync(ProjectStatusFilter.All);

            // Assert
            Assert.Collection(result,
                project =>
                {
                    Assert.Equal(1, project.Id);
                    Assert.Equal("Project 1", project.Name);
                    Assert.Equal("Description 1", project.Description);
                    Assert.Equal(ProjectCategory.Web, project.Category);
                    Assert.False(project.IsArchived);
                },
                project =>
                {
                    Assert.Equal(2, project.Id);
                    Assert.Equal("Project 2", project.Name);
                    Assert.Equal("Description 2", project.Description);
                    Assert.Equal(ProjectCategory.Mobile, project.Category);
                    Assert.True(project.IsArchived);
                });
        }

        [Fact]
        public async Task ExecuteAsync_InvalidFilter_ShouldThrowApplicationValidationException()
        {
            // Arrange
            var mockProjectRepository = new Mock<IProjectRepository>();
            var useCase = new GetProjectsUseCase(mockProjectRepository.Object);

            // Act & Assert
            await Assert.ThrowsAsync<ApplicationValidationException>(
                "statusFilter",
                () => useCase.ExecuteAsync((ProjectStatusFilter)999));

            mockProjectRepository.Verify(
                repo => repo.GetProjectsAsync(
                    It.IsAny<ProjectStatusFilter>(),
                    It.IsAny<CancellationToken>()),
                Times.Never);
        }

        [Fact]
        public void Constructor_NullRepository_ShouldThrowArgumentNullException()
        {
            // Act & Assert
            Assert.Throws<ArgumentNullException>(
                "projectRepository",
                () => new GetProjectsUseCase(null!));
        }

        [Fact]
        public async Task ExecuteAsync_RepositoryThrows_ShouldPropagateException()
        {
            // Arrange
            var exception = new InvalidOperationException("Database error.");

            var mockProjectRepository = new Mock<IProjectRepository>();

            mockProjectRepository
                .Setup(repo => repo.GetProjectsAsync(
                    ProjectStatusFilter.Active,
                    It.IsAny<CancellationToken>()))
                .ThrowsAsync(exception);

            var useCase = new GetProjectsUseCase(mockProjectRepository.Object);

            // Act & Assert
            var actualException = await Assert.ThrowsAsync<InvalidOperationException>(
                () => useCase.ExecuteAsync(ProjectStatusFilter.Active));

            Assert.Same(exception, actualException);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldForwardCancellationToken()
        {
            // Arrange
            using var cancellationTokenSource = new CancellationTokenSource();
            var cancellationToken = cancellationTokenSource.Token;

            var mockProjectRepository = new Mock<IProjectRepository>();

            mockProjectRepository
                .Setup(repo => repo.GetProjectsAsync(
                    It.IsAny<ProjectStatusFilter>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Project>());

            var useCase = new GetProjectsUseCase(mockProjectRepository.Object);

            // Act
            await useCase.ExecuteAsync(
                ProjectStatusFilter.Active,
                cancellationToken);

            // Assert
            mockProjectRepository.Verify(
                repo => repo.GetProjectsAsync(
                    ProjectStatusFilter.Active,
                    cancellationToken),
                Times.Once);

            mockProjectRepository.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ExecuteAsync_NoProjects_ShouldReturnEmptyCollection()
        {
            // Arrange
            var mockProjectRepository = new Mock<IProjectRepository>();

            mockProjectRepository
                .Setup(repo => repo.GetProjectsAsync(
                    ProjectStatusFilter.Active,
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Project>());

            var useCase = new GetProjectsUseCase(mockProjectRepository.Object);

            // Act
            var result = await useCase.ExecuteAsync(ProjectStatusFilter.Active);

            // Assert
            Assert.Empty(result);
        }

        [Theory]
        [InlineData(ProjectStatusFilter.All)]
        [InlineData(ProjectStatusFilter.Active)]
        [InlineData(ProjectStatusFilter.Archived)]
        public async Task ExecuteAsync_ValidFilter_ShouldForwardFilterToRepository(
            ProjectStatusFilter statusFilter)
        {
            // Arrange
            var mockProjectRepository = new Mock<IProjectRepository>();

            mockProjectRepository
                .Setup(repo => repo.GetProjectsAsync(
                    It.IsAny<ProjectStatusFilter>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Project>());

            var useCase = new GetProjectsUseCase(mockProjectRepository.Object);

            // Act
            await useCase.ExecuteAsync(statusFilter);

            // Assert
            mockProjectRepository.Verify(
                repo => repo.GetProjectsAsync(
                    statusFilter,
                    It.IsAny<CancellationToken>()),
                Times.Once);

            mockProjectRepository.VerifyNoOtherCalls();
        }
    }
}