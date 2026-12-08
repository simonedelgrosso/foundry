using Foundry.Domain.Models;
using Foundry.Application.Projects.Filters;

namespace Foundry.Application.Abstractions.Persistence
{
    public interface IProjectRepository
    {
        Task<IReadOnlyList<Project>> GetProjectsAsync(ProjectStatusFilter statusFilter, CancellationToken cancellationToken = default);
        Task<Project?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task AddAsync(Project project, CancellationToken cancellationToken = default);
        Task<bool> TryUpdateActiveAsync(Project project, CancellationToken cancellationToken = default);
        Task<bool> TrySaveArchiveStateAsync(Project project, CancellationToken cancellationToken = default);
        Task<bool> TryDeleteArchivedAsync(int id, CancellationToken cancellationToken = default);
    }
}
