using System.Data;
using Foundry.Application.Abstractions.Persistence;
using Foundry.Application.WorkItems;
using Foundry.Domain.Enums;
using Foundry.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace Foundry.Infrastructure.Persistence.Repositories;

public sealed class WorkItemRepository(FoundryDbContext dbContext) : IWorkItemRepository
{
    public async Task<IReadOnlyList<WorkItem>?> ListAsync(int projectId, WorkItemStatus? status,
        WorkItemPriority? priority, CancellationToken cancellationToken)
    {
        var items = dbContext.WorkItems.AsNoTracking().Where(item => item.ProjectId == projectId);
        if (status.HasValue)
        {
            items = items.Where(item => item.Status == status.Value);
        }

        if (priority.HasValue)
        {
            items = items.Where(item => item.Priority == priority.Value);
        }

        var project = await dbContext.Projects.AsNoTracking()
            .Where(project => project.Id == projectId)
            .Select(project => new
            {
                project.Id,
                Items = items.Where(item => item.ProjectId == project.Id).OrderBy(item => item.Id).ToList()
            })
            .SingleOrDefaultAsync(cancellationToken);

        return project?.Items;
    }

    public Task<WorkItem?> FindAsync(int projectId, int id, CancellationToken cancellationToken) =>
        ForProjectAndId(projectId, id).AsNoTracking().SingleOrDefaultAsync(cancellationToken);

    public Task<WorkItemWriteStatus> AddAsync(WorkItem item, CancellationToken cancellationToken) =>
        WriteAsync(item.ProjectId, null, async () =>
        {
            dbContext.WorkItems.Add(item);
            await dbContext.SaveChangesAsync(cancellationToken);
            return 1;
        }, cancellationToken);

    public Task<WorkItemWriteStatus> UpdateAsync(WorkItem item, CancellationToken cancellationToken) =>
        WriteAsync(item.ProjectId, item.Id, () => ForProjectAndId(item.ProjectId, item.Id).ExecuteUpdateAsync(setters => setters
            .SetProperty(current => current.Type, item.Type)
            .SetProperty(current => current.Title, item.Title)
            .SetProperty(current => current.Description, item.Description)
            .SetProperty(current => current.CompletionCriteria, item.CompletionCriteria)
            .SetProperty(current => current.Status, item.Status)
            .SetProperty(current => current.Priority, item.Priority), cancellationToken), cancellationToken);

    public Task<WorkItemWriteStatus> DeleteAsync(int projectId, int id, CancellationToken cancellationToken) =>
        WriteAsync(projectId, id, () => ForProjectAndId(projectId, id).ExecuteDeleteAsync(cancellationToken),
            cancellationToken);

    private IQueryable<WorkItem> ForProjectAndId(int projectId, int id) =>
        dbContext.WorkItems.Where(item => item.ProjectId == projectId && item.Id == id);

    private async Task<WorkItemWriteStatus> WriteAsync(int projectId, int? id, Func<Task<int>> write,
        CancellationToken cancellationToken)
    {
        // Keep the shared lock on the project until the child write commits. Archive, restore,
        // and project deletion need an exclusive lock on the same row.
        await using var transaction = await dbContext.Database.BeginTransactionAsync(
            IsolationLevel.RepeatableRead, cancellationToken);
        var archived = await dbContext.Projects
            .Where(project => project.Id == projectId)
            .Select(project => (bool?)project.IsArchived)
            .SingleOrDefaultAsync(cancellationToken);

        if (archived is null)
        {
            return WorkItemWriteStatus.ProjectNotFound;
        }

        if (archived.Value)
        {
            if (id.HasValue && !await ForProjectAndId(projectId, id.Value).AnyAsync(cancellationToken))
            {
                return WorkItemWriteStatus.ItemNotFound;
            }

            return WorkItemWriteStatus.ProjectArchived;
        }

        var affected = await write();
        await transaction.CommitAsync(cancellationToken);
        return affected == 1 ? WorkItemWriteStatus.Saved : WorkItemWriteStatus.ItemNotFound;
    }
}
