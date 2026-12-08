using Foundry.Domain.Enums;

namespace Foundry.Application.WorkItems;

public sealed record CreateWorkItemRequest(WorkItemType Type, string Title,
    string? Description, string? CompletionCriteria, WorkItemPriority? Priority);

public sealed record UpdateWorkItemRequest(WorkItemType Type, string Title,
    string? Description, string? CompletionCriteria, WorkItemStatus Status, WorkItemPriority Priority);

public sealed record SaveWorkItemResult(WorkItemWriteStatus Status, WorkItemDto? Item);
