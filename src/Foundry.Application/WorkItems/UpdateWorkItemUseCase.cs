using Foundry.Application.Abstractions.Persistence;

namespace Foundry.Application.WorkItems;

public sealed class UpdateWorkItemUseCase(IWorkItemRepository repository)
{
    public async Task<SaveWorkItemResult> ExecuteAsync(int projectId, int id, UpdateWorkItemRequest request,
        CancellationToken cancellationToken = default)
    {
        WorkItemIds.Validate(projectId, nameof(projectId));
        WorkItemIds.Validate(id, nameof(id));
        ArgumentNullException.ThrowIfNull(request);

        var item = await repository.FindAsync(projectId, id, cancellationToken);
        if (item is null)
        {
            return new SaveWorkItemResult(WorkItemWriteStatus.ItemNotFound, null);
        }

        item.UpdateDetails(request.Type, request.Title, request.Description,
            request.CompletionCriteria, request.Status, request.Priority);
        var status = await repository.UpdateAsync(item, cancellationToken);
        return new SaveWorkItemResult(status, status == WorkItemWriteStatus.Saved
            ? WorkItemDto.From(item)
            : null);
    }
}
