using Foundry.Application.Abstractions.Persistence;
using Foundry.Application.Exceptions;
using Foundry.Application.Projects.Dtos;

namespace Foundry.Application.Projects.GetProjectById
{
    public class GetProjectByIdUseCase
    {
        private readonly IProjectRepository _projectRepository;

        public GetProjectByIdUseCase(IProjectRepository projectRepository)
        {
            ArgumentNullException.ThrowIfNull(projectRepository);

            _projectRepository = projectRepository;
        }

        public async Task<ProjectDto?> ExecuteAsync(int id, CancellationToken cancellationToken = default)
        {
            if (id < 1)
            {
                throw new ApplicationValidationException("Project ID must be greater than zero.", nameof(id));
            }

            var project = await _projectRepository.GetByIdAsync(id, cancellationToken);

            return project is null
                ? null
                : new ProjectDto(project.Id, project.Name, project.Description, project.Category, project.IsArchived);
        }
    }
}
