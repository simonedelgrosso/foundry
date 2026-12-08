using Foundry.Domain.Enums;
using Foundry.Domain.Exceptions;
using Foundry.Domain.Models;

namespace Foundry.Domain.Tests.Models;

public sealed class WorkItemTests
{
    [Theory]
    [InlineData(WorkItemType.Task)]
    [InlineData(WorkItemType.Bug)]
    public void NewWorkItem_StartsOpenWithMediumPriorityAndOptionalText(WorkItemType type)
    {
        var item = new WorkItem(7, type, "  Investigate filter  ");

        Assert.Equal(7, item.ProjectId);
        Assert.Equal(type, item.Type);
        Assert.Equal("Investigate filter", item.Title);
        Assert.Equal(WorkItemStatus.Open, item.Status);
        Assert.Equal(WorkItemPriority.Medium, item.Priority);
        Assert.Null(item.Description);
        Assert.Null(item.CompletionCriteria);
    }

    [Fact]
    public void UpdateDetails_CanChangeTypeAndReopenWhilePreservingDescription()
    {
        var item = new WorkItem(7, WorkItemType.Task, "Investigate filter", "Open the project.",
            "The filter stays selected.", WorkItemPriority.High);

        item.UpdateDetails(WorkItemType.Bug, item.Title, item.Description, item.CompletionCriteria,
            WorkItemStatus.Done, WorkItemPriority.Low);
        item.UpdateDetails(item.Type, item.Title, item.Description, " ", WorkItemStatus.Open, item.Priority);

        Assert.Equal(WorkItemType.Bug, item.Type);
        Assert.Equal("Open the project.", item.Description);
        Assert.Null(item.CompletionCriteria);
        Assert.Equal(WorkItemStatus.Open, item.Status);
        Assert.Equal(WorkItemPriority.Low, item.Priority);
    }

    [Fact]
    public void UpdateDetails_InvalidPriorityLeavesAllFieldsIntact()
    {
        var item = new WorkItem(7, WorkItemType.Task, "Original", "Description", "Criteria");

        var error = Assert.Throws<DomainValidationException>(() =>
            item.UpdateDetails(WorkItemType.Bug, "Changed", "New description", null,
                WorkItemStatus.Done, (WorkItemPriority)42));

        Assert.Equal("priority", error.ParamName);
        Assert.Equal(WorkItemType.Task, item.Type);
        Assert.Equal("Original", item.Title);
        Assert.Equal("Description", item.Description);
        Assert.Equal("Criteria", item.CompletionCriteria);
        Assert.Equal(WorkItemStatus.Open, item.Status);
        Assert.Equal(WorkItemPriority.Medium, item.Priority);
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void NewWorkItem_RejectsBlankTitle(string title)
    {
        Assert.Equal("title", Assert.Throws<DomainValidationException>(() =>
            new WorkItem(7, WorkItemType.Task, title)).ParamName);
    }

    [Fact]
    public void NewWorkItem_RejectsTitleOverTheLimit()
    {
        Assert.Throws<DomainValidationException>(() =>
            new WorkItem(7, WorkItemType.Task, new string('a', WorkItem.MaxTitleLength + 1)));
    }
}
