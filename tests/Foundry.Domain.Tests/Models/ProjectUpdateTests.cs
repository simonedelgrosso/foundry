using Foundry.Domain.Enums;
using Foundry.Domain.Exceptions;
using Foundry.Domain.Models;

namespace Foundry.Domain.Tests.Models;

public class ProjectUpdateTests
{
    [Fact]
    public void UpdateDetails_WhenValid_ChangesAllFields()
    {
        var project = new Project("Original name", "Original description", ProjectCategory.Web);

        project.UpdateDetails("New name", "New description", ProjectCategory.Mobile);

        Assert.Equal(("New name", "New description", ProjectCategory.Mobile, false),
            (project.Name, project.Description, project.Category, project.IsArchived));
    }

    [Theory]
    [InlineData(" ", "New description", ProjectCategory.Mobile, "name")]
    [InlineData("New name", " ", ProjectCategory.Mobile, "description")]
    [InlineData("New name", "New description", (ProjectCategory)99, "category")]
    public void UpdateDetails_WhenAnyFieldIsInvalid_PreservesAllFields(
        string name, string description, ProjectCategory category, string invalidField)
    {
        var project = new Project("Original name", "Original description", ProjectCategory.Web);

        Assert.Throws<DomainValidationException>(invalidField, () => project.UpdateDetails(name, description, category));

        Assert.Equal(("Original name", "Original description", ProjectCategory.Web, false),
            (project.Name, project.Description, project.Category, project.IsArchived));
    }

    [Fact]
    public void UpdateDetails_WhenArchived_PreservesAllFields()
    {
        var project = new Project("Original name", "Original description", ProjectCategory.Web);
        project.Archive();

        Assert.Throws<InvalidOperationException>(
            () => project.UpdateDetails("New name", "New description", ProjectCategory.Mobile));

        Assert.Equal(("Original name", "Original description", ProjectCategory.Web, true),
            (project.Name, project.Description, project.Category, project.IsArchived));
    }
}
