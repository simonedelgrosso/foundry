using Foundry.Domain.Models;
using Foundry.Domain.Enums;
using Foundry.Domain.Exceptions;

namespace Foundry.Domain.Tests.Models
{
    public class ProjectTests
    {
        public static TheoryData<string?> InvalidNames => new()
        {
            null,
            "",
            "   ",
            new string('A', 256)
        };

        #region creation tests

        [Fact]
        public void Constructor_WithValidArguments_ShouldCreateProject()
        {
            // Arrange
            string name = "Foundry";
            string description = "Personal project manager";
            ProjectCategory category = ProjectCategory.Web;

            // Act
            var project = new Project(name, description, category);

            // Assert
            Assert.Equal(name, project.Name);
            Assert.Equal(description, project.Description);
            Assert.Equal(category, project.Category);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void Constructor_WithInvalidName_ShouldThrowDomainValidationException(string? name)
        {
            // Arrange
            string description = "Personal project manager";
            ProjectCategory category = ProjectCategory.Web;

            // Act & Assert
            Assert.Throws<DomainValidationException>("name", () =>
                new Project(name!, description, category));
        }

        [Fact]
        public void Constructor_WithNameLengthEqual255_ShouldSetName()
        {
            // Arrange
            string name = new('A', 255);
            string description = "Personal project manager";
            ProjectCategory category = ProjectCategory.Web;

            // Act
            var project = new Project(name, description, category);

            // Assert
            Assert.Equal(name, project.Name);
        }

        [Fact]
        public void Constructor_WithNameLengthGreaterThan255_ShouldThrowDomainValidationException()
        {
            // Arrange
            string name = new('A', 256);
            string description = "Personal project manager";
            ProjectCategory category = ProjectCategory.Web;

            // Act & Assert
            Assert.Throws<DomainValidationException>("name", () =>
                new Project(name, description, category));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void Constructor_WithInvalidDescription_ShouldThrowDomainValidationException(string? description)
        {
            // Arrange
            string name = "Foundry";
            ProjectCategory category = ProjectCategory.Web;

            // Act & Assert
            Assert.Throws<DomainValidationException>("description", () =>
                new Project(name, description!, category));
        }

        [Fact]
        public void Constructor_WithInvalidCategory_ShouldThrowDomainValidationException()
        {
            // Arrange
            string name = "Foundry";
            string description = "Personal project manager";
            ProjectCategory invalidCategory = (ProjectCategory)9999;

            // Act & Assert
            Assert.Throws<DomainValidationException>("category", () =>
                new Project(name, description, invalidCategory));
        }

        [Fact]
        public void Constructor_WithValidArguments_ShouldCreateActiveProject()
        {
            // Arrange
            string name = "Foundry";
            string description = "Personal project manager";
            ProjectCategory category = ProjectCategory.Web;

            // Act
            var project = new Project(name, description, category);

            // Assert
            Assert.False(project.IsArchived);
        }

        #endregion

        #region modification tests

        [Fact]
        public void SetName_WithValidName_ShouldUpdateName()
        {
            // Arrange
            var project = new Project("Old Name", "Description", ProjectCategory.Web);
            string newName = "New Name";

            // Act
            project.SetName(newName);

            // Assert
            Assert.Equal(newName, project.Name);
        }

        [Fact]
        public void SetDescription_WithValidDescription_ShouldUpdateDescription()
        {
            // Arrange
            var project = new Project("Name", "Old Description", ProjectCategory.Web);
            string newDescription = "New Description";

            // Act
            project.SetDescription(newDescription);

            // Assert
            Assert.Equal(newDescription, project.Description);
        }

        [Fact]
        public void SetCategory_WithValidCategory_ShouldUpdateCategory()
        {
            // Arrange
            var project = new Project("Name", "Description", ProjectCategory.Web);
            ProjectCategory newCategory = ProjectCategory.Mobile;

            // Act
            project.SetCategory(newCategory);

            // Assert
            Assert.Equal(newCategory, project.Category);
        }

        [Theory]
        [MemberData(nameof(InvalidNames))]
        public void SetName_WithInvalidName_ShouldThrowDomainValidationException(string? invalidName)
        {
            // Arrange
            var project = new Project("Name", "Description", ProjectCategory.Web);

            // Act & Assert
            Assert.Throws<DomainValidationException>("name", () => project.SetName(invalidName!));
            Assert.Equal("Name", project.Name); // Ensure name remains unchanged
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void SetDescription_WithInvalidDescription_ShouldThrowDomainValidationException(string? invalidDescription)
        {
            // Arrange
            var project = new Project("Name", "Description", ProjectCategory.Web);

            // Act & Assert
            Assert.Throws<DomainValidationException>("description", () => project.SetDescription(invalidDescription!));
            Assert.Equal("Description", project.Description); // Ensure description remains unchanged
        }

        [Fact]
        public void SetCategory_WithInvalidCategory_ShouldThrowDomainValidationException()
        {
            // Arrange
            var project = new Project("Name", "Description", ProjectCategory.Web);
            ProjectCategory invalidCategory = (ProjectCategory)9999;

            // Act & Assert
            Assert.Throws<DomainValidationException>("category", () => project.SetCategory(invalidCategory));
            Assert.Equal(ProjectCategory.Web, project.Category); // Ensure category remains unchanged
        }

        #endregion

        #region lifecycle tests

        [Fact]
        public void Archive_ShouldSetIsArchivedToTrue()
        {
            // Arrange
            var project = new Project("Name", "Description", ProjectCategory.Web);

            // Act
            project.Archive();

            // Assert
            Assert.True(project.IsArchived);
        }

        [Fact]
        public void Archive_WhenAlreadyArchived_ShouldThrowInvalidOperationException()
        {
            // Arrange
            var project = new Project("Name", "Description", ProjectCategory.Web);

            // Act
            project.Archive();

            // Assert
            Assert.Throws<InvalidOperationException>(() => project.Archive());
        }

        [Fact]
        public void Restore_ShouldSetIsArchivedToFalse()
        {
            // Arrange
            var project = new Project("Name", "Description", ProjectCategory.Web);
            project.Archive();

            // Act
            project.Restore();

            // Assert
            Assert.False(project.IsArchived);
        }

        [Fact]
        public void Restore_WhenNotArchived_ShouldThrowInvalidOperationException()
        {
            // Arrange
            var project = new Project("Name", "Description", ProjectCategory.Web);

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() => project.Restore());
        }

        [Fact]
        public void SetName_WhenArchived_ShouldThrowInvalidOperationException()
        {
            // Arrange
            var project = new Project("Name", "Description", ProjectCategory.Web);

            // Act
            project.Archive();

            // Assert
            Assert.Throws<InvalidOperationException>(() => project.SetName("New Name"));
            Assert.Equal("Name", project.Name); // Ensure name remains unchanged
        }

        [Fact]
        public void SetDescription_WhenArchived_ShouldThrowInvalidOperationException()
        {
            // Arrange
            var project = new Project("Name", "Description", ProjectCategory.Web);

            // Act
            project.Archive();

            // Assert
            Assert.Throws<InvalidOperationException>(() => project.SetDescription("New Description"));
            Assert.Equal("Description", project.Description); // Ensure description remains unchanged
        }

        [Fact]
        public void SetCategory_WhenArchived_ShouldThrowInvalidOperationException()
        {
            // Arrange
            var project = new Project("Name", "Description", ProjectCategory.Web);

            // Act
            project.Archive();

            // Assert
            Assert.Throws<InvalidOperationException>(() => project.SetCategory(ProjectCategory.Mobile));
            Assert.Equal(ProjectCategory.Web, project.Category); // Ensure category remains unchanged
        }

        [Fact]
        public void SetName_WhenRestored_ShouldSucceed()
        {
            // Arrange
            var project = new Project("Name", "Description", ProjectCategory.Web);

            // Act
            project.Archive();
            project.Restore();
            project.SetName("New Name");

            // Assert
            Assert.Equal("New Name", project.Name);
        }

        [Fact]
        public void SetDescription_WhenRestored_ShouldSucceed()
        {
            // Arrange
            var project = new Project("Name", "Description", ProjectCategory.Web);

            // Act
            project.Archive();
            project.Restore();
            project.SetDescription("New Description");

            // Assert
            Assert.Equal("New Description", project.Description);
        }

        [Fact]
        public void SetCategory_WhenRestored_ShouldSucceed()
        {
            // Arrange
            var project = new Project("Name", "Description", ProjectCategory.Web);

            // Act
            project.Archive();
            project.Restore();
            project.SetCategory(ProjectCategory.Mobile);

            // Assert
            Assert.Equal(ProjectCategory.Mobile, project.Category);
        }

        #endregion
    }
}