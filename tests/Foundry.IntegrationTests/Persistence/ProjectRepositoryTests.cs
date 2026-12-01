using Microsoft.EntityFrameworkCore;

using Foundry.Domain.Models;
using Foundry.Domain.Enums;
using Foundry.Infrastructure.Persistence.Repositories;
using Foundry.IntegrationTests.Fixtures;
using Foundry.Application.Projects.Filters;

namespace Foundry.IntegrationTests.Persistence
{
    public class ProjectRepositoryTests : IClassFixture<SqlServerFixture>, IAsyncLifetime
    {
        private readonly string _databaseName = $"FoundryTest_{Guid.NewGuid():N}";
        private readonly SqlServerFixture _sqlServerFixture;

        public ProjectRepositoryTests(SqlServerFixture sqlServerFixture)
        {
            _sqlServerFixture = sqlServerFixture;
        }

        public async Task InitializeAsync()
        {
            await using var dbContext = _sqlServerFixture.CreateDbContext(_databaseName);
            await dbContext.Database.MigrateAsync();
        }

        public async Task DisposeAsync()
        {
            await using var dbContext = _sqlServerFixture.CreateDbContext(_databaseName);
            await dbContext.Database.EnsureDeletedAsync();
        }

        [Fact]
        public async Task TryUpdateActiveAsync_WhenArchivedAfterRead_PreservesTheStoredProject()
        {
            await using var editContext = _sqlServerFixture.CreateDbContext(_databaseName);
            var repository = new ProjectRepository(editContext);
            var project = new Project("Original name", "Original description", ProjectCategory.Web);
            await repository.AddAsync(project);
            var pendingEdit = (await repository.GetByIdAsync(project.Id))!;
            pendingEdit.UpdateDetails("New name", "New description", ProjectCategory.Mobile);

            await using (var archiveContext = _sqlServerFixture.CreateDbContext(_databaseName))
            {
                var archived = await archiveContext.Projects.SingleAsync(p => p.Id == project.Id);
                archived.Archive();
                await archiveContext.SaveChangesAsync();
            }

            Assert.False(await repository.TryUpdateActiveAsync(pendingEdit));
            var persisted = (await repository.GetByIdAsync(project.Id))!;
            Assert.Equal(("Original name", "Original description", ProjectCategory.Web, true),
                (persisted.Name, persisted.Description, persisted.Category, persisted.IsArchived));
        }

        [Fact]
        public async Task TrySaveArchiveStateAsync_WhenStateChangesAfterRead_RejectsTheStaleWrite()
        {
            await using var firstContext = _sqlServerFixture.CreateDbContext(_databaseName);
            await using var secondContext = _sqlServerFixture.CreateDbContext(_databaseName);
            var firstRepository = new ProjectRepository(firstContext);
            var secondRepository = new ProjectRepository(secondContext);
            var project = new Project("Original name", "Original description", ProjectCategory.Web);
            await firstRepository.AddAsync(project);
            var pendingArchive = (await secondRepository.GetByIdAsync(project.Id))!;
            pendingArchive.Archive();

            project.UpdateDetails("New name", "New description", ProjectCategory.Mobile);
            Assert.True(await firstRepository.TryUpdateActiveAsync(project));
            project.Archive();
            Assert.True(await secondRepository.TrySaveArchiveStateAsync(pendingArchive));

            Assert.False(await firstRepository.TrySaveArchiveStateAsync(project));
            var persisted = (await secondRepository.GetByIdAsync(project.Id))!;
            Assert.Equal(("New name", "New description", ProjectCategory.Mobile, true),
                (persisted.Name, persisted.Description, persisted.Category, persisted.IsArchived));
        }

        [Fact]
        public async Task CanConnectAsync_WhenContainerIsRunning_ReturnsTrue()
        {
            // Arrange
            await using var dbContext = _sqlServerFixture.CreateDbContext(_databaseName);

            // Act
            var canConnect = await dbContext.Database.CanConnectAsync();

            // Assert
            Assert.True(canConnect);
        }

        [Fact]
        public async Task AddAsync_WhenProjectIsValid_GeneratesId()
        {
            // Arrange
            await using var dbContext = _sqlServerFixture.CreateDbContext(_databaseName);
            var repository = new ProjectRepository(dbContext);
            var project = new Project("Foundry", "Personal project manager", ProjectCategory.Web);
            Assert.Equal(0, project.Id);

            // Act
            await repository.AddAsync(project);

            // Assert
            Assert.True(project.Id > 0);
        }

        [Fact]
        public async Task AddAsync_WhenProjectIsValid_PersistsProject()
        {
            // Arrange
            await using var writeContext = _sqlServerFixture.CreateDbContext(_databaseName);
            var repository = new ProjectRepository(writeContext);
            var project = new Project("Foundry", "Personal project manager", ProjectCategory.Web);

            // Act
            await repository.AddAsync(project);

            // Assert
            await using var readContext = _sqlServerFixture.CreateDbContext(_databaseName);
            var persistedProject = await readContext.Projects.FindAsync(project.Id);
            Assert.NotNull(persistedProject);
            Assert.Equal(project.Id, persistedProject.Id);
            Assert.Equal(project.Name, persistedProject.Name);
            Assert.Equal(project.Description, persistedProject.Description);
            Assert.Equal(project.Category, persistedProject.Category);
            Assert.False(persistedProject.IsArchived);
        }

        [Theory]
        [InlineData(ProjectStatusFilter.All, 3)]
        [InlineData(ProjectStatusFilter.Active, 2)]
        [InlineData(ProjectStatusFilter.Archived, 1)]
        public async Task GetProjectsAsync_WhenFilterIsValid_ReturnsMatchingProjects(ProjectStatusFilter statusFilter, int expectedCount)
        {
            // Arrange
            await using var writeContext = _sqlServerFixture.CreateDbContext(_databaseName);
            await using var readContext = _sqlServerFixture.CreateDbContext(_databaseName);

            var repository = new ProjectRepository(readContext);

            var project1 = new Project("Foundry", "Personal project manager", ProjectCategory.Web);
            var project2 = new Project("Altira", "Compass and altimeter", ProjectCategory.Mobile);
            var project3 = new Project("Legacy Project", "A legacy project", ProjectCategory.Desktop);

            project3.Archive();

            await writeContext.AddRangeAsync(project1, project2, project3);
            await writeContext.SaveChangesAsync();

            // Act
            var projects = await repository.GetProjectsAsync(statusFilter);

            // Assert
            Assert.Equal(expectedCount, projects.Count);
            switch (statusFilter)
            {
                case ProjectStatusFilter.All:
                    Assert.Contains(projects, p => p.Id == project1.Id && !p.IsArchived);
                    Assert.Contains(projects, p => p.Id == project2.Id && !p.IsArchived);
                    Assert.Contains(projects, p => p.Id == project3.Id && p.IsArchived);
                    break;

                case ProjectStatusFilter.Active:
                    Assert.Contains(projects, p => p.Id == project1.Id);
                    Assert.Contains(projects, p => p.Id == project2.Id);
                    Assert.All(projects, p => Assert.False(p.IsArchived));
                    break;

                case ProjectStatusFilter.Archived:
                    Assert.Contains(projects, p => p.Id == project3.Id);
                    Assert.All(projects, p => Assert.True(p.IsArchived));
                    break;

                default:
                    throw new ArgumentOutOfRangeException(nameof(statusFilter));
            }
        }

        [Fact]
        public async Task GetProjectsAsync_WhenNoProjectsExist_ReturnsEmptyCollection()
        {
            // Arrange
            await using var dbContext = _sqlServerFixture.CreateDbContext(_databaseName);
            var repository = new ProjectRepository(dbContext);

            // Act
            var projects = await repository.GetProjectsAsync(ProjectStatusFilter.All);

            // Assert
            Assert.Empty(projects);
        }

        [Fact]
        public async Task GetProjectsAsync_WhenFilterIsInvalid_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            await using var dbContext = _sqlServerFixture.CreateDbContext(_databaseName);
            var repository = new ProjectRepository(dbContext);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentOutOfRangeException>("statusFilter", () => repository.GetProjectsAsync((ProjectStatusFilter)999));
        }
    }
}
