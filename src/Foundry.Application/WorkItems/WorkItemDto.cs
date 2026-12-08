using Foundry.Domain.Enums;
using Foundry.Domain.Models;

namespace Foundry.Application.WorkItems;

public sealed record WorkItemDto(int Id, int ProjectId, WorkItemType Type, string Title,
    string? Description, string? CompletionCriteria, WorkItemStatus Status, WorkItemPriority Priority)
{
    internal static WorkItemDto From(WorkItem item) => new(
        item.Id, item.ProjectId, item.Type, item.Title, item.Description, item.CompletionCriteria,
        item.Status, item.Priority);
}
