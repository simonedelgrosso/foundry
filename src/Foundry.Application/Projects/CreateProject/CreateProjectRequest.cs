using Foundry.Domain.Enums;

namespace Foundry.Application.Projects.CreateProject
{
    public record CreateProjectRequest(
        string Name,
        string Description,
        ProjectCategory Category);
}