using Foundry.Application.Abstractions.Persistence;
using Foundry.Application.Exceptions;
using Foundry.Application.Projects.Dtos;

namespace Foundry.Application.Projects.UpdateProject;

public sealed class UpdateProjectUseCase(IProjectRepository repository)
{
    public async Task<UpdateProjectResult> ExecuteAsync(
        int id,
        UpdateProjectRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        if (id < 1)
        {
            throw new ApplicationValidationException("Project ID must be greater than zero.", nameof(id));
        }

        var project = await repository.GetByIdAsync(id, cancellationToken);
        if (project is null)
        {
            return new UpdateProjectResult.NotFound();
        }

        if (project.IsArchived)
        {
            return new UpdateProjectResult.Archived();
        }

        project.UpdateDetails(request.Name, request.Description, request.Category);
        if (!await repository.TryUpdateActiveAsync(project, cancellationToken))
        {
            var current = await repository.GetByIdAsync(id, cancellationToken);
            // The project may already have been restored since the conditional update was rejected.
            return current is null ? new UpdateProjectResult.NotFound() : new UpdateProjectResult.Archived();
        }

        return new UpdateProjectResult.Updated(
            new ProjectDto(project.Id, project.Name, project.Description, project.Category, project.IsArchived));
    }
}
