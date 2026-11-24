using Foundry.Domain.Models;

namespace Foundry.Application.Abstractions.Persistence
{
    public interface IProjectRepository
    {
        Task AddAsync(Project project, CancellationToken cancellationToken = default);
    }
}
