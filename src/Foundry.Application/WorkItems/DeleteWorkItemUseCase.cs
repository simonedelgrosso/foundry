using Foundry.Application.Abstractions.Persistence;
using Foundry.Application.Exceptions;

namespace Foundry.Application.WorkItems;

public sealed class DeleteWorkItemUseCase(IWorkItemRepository repository)
{
    public Task<WorkItemWriteStatus> ExecuteAsync(int projectId, int id, CancellationToken cancellationToken = default)
    {
        WorkItemIds.Validate(projectId, nameof(projectId));
        WorkItemIds.Validate(id, nameof(id));
        return repository.DeleteAsync(projectId, id, cancellationToken);
    }
}

internal static class WorkItemIds
{
    internal static void Validate(int id, string parameterName)
    {
        if (id < 1)
        {
            throw new ApplicationValidationException("ID must be greater than zero.", parameterName);
        }
    }
}
