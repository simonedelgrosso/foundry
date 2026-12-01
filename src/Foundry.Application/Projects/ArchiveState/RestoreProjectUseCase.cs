using Foundry.Application.Abstractions.Persistence;
using Foundry.Application.Exceptions;

namespace Foundry.Application.Projects.ArchiveState;

public sealed class RestoreProjectUseCase(IProjectRepository repository)
{
    public async Task<ArchiveStateResult> ExecuteAsync(int id, CancellationToken cancellationToken = default)
    {
        if (id < 1)
        {
            throw new ApplicationValidationException("Project ID must be greater than zero.", nameof(id));
        }

        var project = await repository.GetByIdAsync(id, cancellationToken);
        if (project is null)
        {
            return ArchiveStateResult.NotFound;
        }

        if (!project.IsArchived)
        {
            return ArchiveStateResult.Conflict;
        }

        project.Restore();
        if (await repository.TrySaveArchiveStateAsync(project, cancellationToken))
        {
            return ArchiveStateResult.Changed;
        }

        return await repository.GetByIdAsync(id, cancellationToken) is null
            ? ArchiveStateResult.NotFound
            : ArchiveStateResult.Conflict;
    }
}
