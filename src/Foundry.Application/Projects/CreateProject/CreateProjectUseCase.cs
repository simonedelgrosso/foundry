using Foundry.Domain.Models;
using Foundry.Application.Abstractions.Persistence;

namespace Foundry.Application.Projects.CreateProject
{
    public sealed class CreateProjectUseCase
    {
        private readonly IProjectRepository _projectRepository;

        public CreateProjectUseCase(IProjectRepository projectRepository)
        {
            ArgumentNullException.ThrowIfNull(projectRepository);

            _projectRepository = projectRepository;
        }

        public async Task<CreateProjectResponse> ExecuteAsync(CreateProjectRequest request, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request);

            var project = new Project(request.Name, request.Description, request.Category);

            await _projectRepository.AddAsync(project, cancellationToken);
            return new CreateProjectResponse(
                project.Id,
                project.Name,
                project.Description,
                project.Category,
                project.IsArchived);
        }
    }
}
