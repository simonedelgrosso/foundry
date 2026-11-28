using Foundry.Application.Abstractions.Persistence;
using Foundry.Application.Exceptions;
using Foundry.Application.Projects.Dtos;
using Foundry.Application.Projects.Filters;

namespace Foundry.Application.Projects.GetProjects
{
    public class GetProjectsUseCase
    {
        private readonly IProjectRepository _projectRepository;

        public GetProjectsUseCase(IProjectRepository projectRepository)
        {
            ArgumentNullException.ThrowIfNull(projectRepository);

            _projectRepository = projectRepository;
        }

        public async Task<IReadOnlyList<ProjectDto>> ExecuteAsync(ProjectStatusFilter statusFilter, CancellationToken cancellationToken = default)
        {
            if (!Enum.IsDefined(statusFilter))
            {
                throw new ApplicationValidationException("Invalid project status filter.", nameof(statusFilter));
            }

            var projects = await _projectRepository.GetProjectsAsync(statusFilter,cancellationToken);

            return projects.Select(p => new ProjectDto(
                p.Id,
                p.Name,
                p.Description,
                p.Category,
                p.IsArchived
            )).ToList();
        }
    }
}
