using Foundry.Application.Abstractions.Persistence;
using Foundry.Application.Projects.Filters;
using Foundry.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace Foundry.Infrastructure.Persistence.Repositories
{
    public class ProjectRepository : IProjectRepository
    {
        private readonly FoundryDbContext _dbContext;

        public ProjectRepository(FoundryDbContext dbContext)
        {
            _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        }

        public async Task AddAsync(Project project, CancellationToken cancellationToken = default)
        {
            _dbContext.Projects.Add(project);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        public async Task<IReadOnlyList<Project>> GetProjectsAsync(ProjectStatusFilter statusFilter, CancellationToken cancellationToken = default)
        {
            IQueryable<Project> query = _dbContext.Projects.AsNoTracking();

            switch (statusFilter)
            {
                case ProjectStatusFilter.All:
                    break;
                case ProjectStatusFilter.Archived:
                    query = query.Where(p => p.IsArchived);
                    break;
                case ProjectStatusFilter.Active:
                    query = query.Where(p => !p.IsArchived);
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(statusFilter), statusFilter, "Invalid project status filter.");
            }

            return await query.ToListAsync(cancellationToken);
        }

        public Task<Project?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return _dbContext.Projects.AsNoTracking()
                .SingleOrDefaultAsync(project => project.Id == id, cancellationToken);
        }

        public async Task<bool> TryUpdateActiveAsync(Project project, CancellationToken cancellationToken = default)
        {
            var affectedRows = await _dbContext.Projects
                .Where(current => current.Id == project.Id && !current.IsArchived)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(current => current.Name, project.Name)
                    .SetProperty(current => current.Description, project.Description)
                    .SetProperty(current => current.Category, project.Category),
                    cancellationToken);

            return affectedRows == 1;
        }

        public async Task<bool> TrySaveArchiveStateAsync(Project project, CancellationToken cancellationToken = default)
        {
            var affectedRows = await _dbContext.Projects
                .Where(current => current.Id == project.Id && current.IsArchived != project.IsArchived)
                .ExecuteUpdateAsync(setters => setters.SetProperty(current => current.IsArchived, project.IsArchived),
                    cancellationToken);

            return affectedRows == 1;
        }

        public async Task<bool> TryDeleteArchivedAsync(int id, CancellationToken cancellationToken = default)
        {
            var affectedRows = await _dbContext.Projects
                .Where(project => project.Id == id && project.IsArchived)
                .ExecuteDeleteAsync(cancellationToken);

            return affectedRows == 1;
        }
    }
}
