using Foundry.Domain.Enums;

namespace Foundry.Application.Projects.CreateProject
{
    public record CreateProjectResponse(
        int Id,
        string Name,
        string Description,
        ProjectCategory Category,
        bool IsArchived);
}
