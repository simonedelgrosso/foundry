using Foundry.Domain.Enums;

namespace Foundry.Api.Dtos.Projects
{
    public record ProjectDto(
        int Id,
        string Name,
        string Description,
        ProjectCategory Category,
        bool IsArchived);
}

