using Foundry.Application.Abstractions.Persistence;
using Foundry.Application.Exceptions;

namespace Foundry.Application.Projects.DeleteProject;

public sealed class DeleteProjectUseCase(IProjectRepository repository)
{
    public async Task<DeleteProjectResult> ExecuteAsync(int id, CancellationToken cancellationToken = default)
    {
        if (id < 1)
        {
            throw new ApplicationValidationException("Project ID must be greater than zero.", nameof(id));
        }

        if (await repository.TryDeleteArchivedAsync(id, cancellationToken))
        {
            return DeleteProjectResult.Deleted;
        }

        return await repository.GetByIdAsync(id, cancellationToken) is null
            ? DeleteProjectResult.NotFound
            : DeleteProjectResult.Conflict;
    }
}
