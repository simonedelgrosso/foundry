using Foundry.Application.WorkItems;
using Foundry.Domain.Enums;
using Foundry.Domain.Models;

namespace Foundry.Application.Abstractions.Persistence;

public interface IWorkItemRepository
{
    Task<IReadOnlyList<WorkItem>?> ListAsync(int projectId, WorkItemStatus? status,
        WorkItemPriority? priority, CancellationToken cancellationToken);
    Task<WorkItem?> FindAsync(int projectId, int id, CancellationToken cancellationToken);
    Task<WorkItemWriteStatus> AddAsync(WorkItem item, CancellationToken cancellationToken);
    Task<WorkItemWriteStatus> UpdateAsync(WorkItem item, CancellationToken cancellationToken);
    Task<WorkItemWriteStatus> DeleteAsync(int projectId, int id, CancellationToken cancellationToken);
}
