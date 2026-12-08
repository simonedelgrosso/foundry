using Foundry.Application.Abstractions.Persistence;

namespace Foundry.Application.WorkItems;

public sealed class GetWorkItemUseCase(IWorkItemRepository repository)
{
    public async Task<WorkItemDto?> ExecuteAsync(int projectId, int id, CancellationToken cancellationToken = default)
    {
        WorkItemIds.Validate(projectId, nameof(projectId));
        WorkItemIds.Validate(id, nameof(id));

        var item = await repository.FindAsync(projectId, id, cancellationToken);
        return item is null ? null : WorkItemDto.From(item);
    }
}
