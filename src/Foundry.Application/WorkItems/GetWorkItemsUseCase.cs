using Foundry.Application.Abstractions.Persistence;
using Foundry.Application.Exceptions;
using Foundry.Domain.Enums;

namespace Foundry.Application.WorkItems;

public sealed class GetWorkItemsUseCase(IWorkItemRepository repository)
{
    public async Task<IReadOnlyList<WorkItemDto>?> ExecuteAsync(int projectId, WorkItemStatus? status,
        WorkItemPriority? priority, CancellationToken cancellationToken = default)
    {
        WorkItemIds.Validate(projectId, nameof(projectId));

        if (status.HasValue && !Enum.IsDefined(status.Value))
        {
            throw new ApplicationValidationException("Invalid work item status.", nameof(status));
        }

        if (priority.HasValue && !Enum.IsDefined(priority.Value))
        {
            throw new ApplicationValidationException("Invalid work item priority.", nameof(priority));
        }

        var items = await repository.ListAsync(projectId, status, priority, cancellationToken);
        return items?.Select(WorkItemDto.From).ToList();
    }
}
