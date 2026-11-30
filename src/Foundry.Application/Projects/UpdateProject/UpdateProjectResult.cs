using Foundry.Application.Projects.Dtos;

namespace Foundry.Application.Projects.UpdateProject;

public abstract record UpdateProjectResult
{
    private UpdateProjectResult() { }

    public sealed record Updated(ProjectDto Project) : UpdateProjectResult;
    public sealed record NotFound : UpdateProjectResult;
    public sealed record Archived : UpdateProjectResult;
}
