using Moq;

using Foundry.Domain.Models;
using Foundry.Domain.Enums;
using Foundry.Domain.Exceptions;
using Foundry.Application.Abstractions.Persistence;
using Foundry.Application.Projects.CreateProject;

namespace Foundry.Application.Tests.Projects.CreateProject
{
    public class CreateProjectUseCaseTests
    {
        [Fact]
        public async Task ExecuteAsync_ValidRequest_ReturnsCreatedProject()
        {
            // Arrange
            var repositoryMock = new Mock<IProjectRepository>();
            repositoryMock
                .Setup(x => x.AddAsync(
                    It.IsAny<Project>(),
                    It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            var useCase = new CreateProjectUseCase(repositoryMock.Object);
            var request = new CreateProjectRequest(
                "Foundry",
                "Personal project manager",
                ProjectCategory.Web);

            // Act
            var response = await useCase.ExecuteAsync(request);

            // Assert
            Assert.Equal(request.Name, response.Name);
            Assert.Equal(request.Description, response.Description);
            Assert.Equal(request.Category, response.Category);
            Assert.False(response.IsArchived);
        }

        [Fact]
        public async Task ExecuteAsync_ValidRequest_ShouldPersistProject()
        {
            // Arrange
            var repositoryMock = new Mock<IProjectRepository>();
            repositoryMock
                .Setup(x => x.AddAsync(
                    It.IsAny<Project>(),
                    It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            var useCase = new CreateProjectUseCase(repositoryMock.Object);
            var request = new CreateProjectRequest(
                "Foundry",
                "Personal project manager",
                ProjectCategory.Web);

            // Act
            await useCase.ExecuteAsync(request);

            // Assert
            repositoryMock.Verify(x => x.AddAsync(
                It.Is<Project>(p =>
                    p.Name == request.Name &&
                    p.Description == request.Description &&
                    p.Category == request.Category &&
                    !p.IsArchived),
                It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task ExecuteAsync_InvalidRequest_ShouldThrowAndNotPersistProject()
        {
            // Arrange
            var repositoryMock = new Mock<IProjectRepository>();
            var useCase = new CreateProjectUseCase(repositoryMock.Object);
            var request = new CreateProjectRequest(null!, "Personal project manager", ProjectCategory.Web);

            // Act & Assert
            await Assert.ThrowsAsync<DomainValidationException>("name", () => useCase.ExecuteAsync(request));

            repositoryMock.Verify(x => x.AddAsync(
                It.IsAny<Project>(),
                It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task ExecuteAsync_NullRequest_ShouldThrowArgumentNullException()
        {
            // Arrange
            var repositoryMock = new Mock<IProjectRepository>();
            var useCase = new CreateProjectUseCase(repositoryMock.Object);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentNullException>("request", () => useCase.ExecuteAsync(null!));

            repositoryMock.Verify(x => x.AddAsync(
                It.IsAny<Project>(),
                It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public void Constructor_NullRepository_ShouldThrowArgumentNullException()
        {
            // Act & Assert
            Assert.Throws<ArgumentNullException>(
                "projectRepository",
                () => new CreateProjectUseCase(null!));
        }

        [Fact]
        public async Task ExecuteAsync_RepositoryThrows_ShouldPropagateException()
        {
            // Arrange
            var exception = new InvalidOperationException("Persistence failed");
            var repositoryMock = new Mock<IProjectRepository>();
            repositoryMock
                .Setup(x => x.AddAsync(
                    It.IsAny<Project>(),
                    It.IsAny<CancellationToken>()))
                .ThrowsAsync(exception);

            var useCase = new CreateProjectUseCase(repositoryMock.Object);
            var request = new CreateProjectRequest(
                "Foundry",
                "Personal project manager",
                ProjectCategory.Web);

            // Act & Assert
            var actualException = await Assert.ThrowsAsync<InvalidOperationException>(() => useCase.ExecuteAsync(request));
            Assert.Same(exception, actualException);
        }

        [Fact]
        public async Task ExecuteAsync_ValidRequest_ShouldForwardCancellationToken()
        {
            // Arrange
            var repositoryMock = new Mock<IProjectRepository>();
            repositoryMock
                .Setup(x => x.AddAsync(
                    It.IsAny<Project>(),
                    It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            var useCase = new CreateProjectUseCase(repositoryMock.Object);
            var request = new CreateProjectRequest(
                "Foundry",
                "Personal project manager",
                ProjectCategory.Web);

            using var cancellationTokenSource = new CancellationTokenSource();
            var cancellationToken = cancellationTokenSource.Token;

            // Act
            await useCase.ExecuteAsync(request, cancellationToken);

            // Assert
            repositoryMock.Verify(x => x.AddAsync(
                It.IsAny<Project>(),
                cancellationToken), Times.Once);
        }

        [Fact]
        public async Task ExecuteAsync_ValidRequest_ShouldReturnGeneratedId()
        {
            // Arrange
            var repositoryMock = new Mock<IProjectRepository>();
            repositoryMock
                .Setup(x => x.AddAsync(
                    It.IsAny<Project>(),
                    It.IsAny<CancellationToken>()))
                .Callback<Project, CancellationToken>((project, token) =>
                {
                    typeof(Project)
                        .GetProperty(nameof(Project.Id))!
                        .SetValue(project, 42);
                })
                .Returns(Task.CompletedTask);

            var useCase = new CreateProjectUseCase(repositoryMock.Object);
            var request = new CreateProjectRequest(
                "Foundry",
                "Personal project manager",
                ProjectCategory.Web);

            // Act
            var response = await useCase.ExecuteAsync(request);

            // Assert
            Assert.Equal(42, response.Id);
        }
    }
}
