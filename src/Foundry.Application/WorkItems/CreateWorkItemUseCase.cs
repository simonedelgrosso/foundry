using Foundry.Application.Abstractions.Persistence;
using Foundry.Domain.Enums;
using Foundry.Domain.Models;

namespace Foundry.Application.WorkItems;

public sealed class CreateWorkItemUseCase(IWorkItemRepository repository)
{
    public async Task<SaveWorkItemResult> ExecuteAsync(int projectId, CreateWorkItemRequest request,
        CancellationToken cancellationToken = default)
    {
        WorkItemIds.Validate(projectId, nameof(projectId));
        ArgumentNullException.ThrowIfNull(request);

        var item = new WorkItem(projectId, request.Type, request.Title, request.Description,
            request.CompletionCriteria, request.Priority ?? WorkItemPriority.Medium);
        var status = await repository.AddAsync(item, cancellationToken);
        return new SaveWorkItemResult(status, status == WorkItemWriteStatus.Saved
            ? WorkItemDto.From(item)
            : null);
    }
}
