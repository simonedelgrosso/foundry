using Foundry.Domain.Enums;

namespace Foundry.Application.Projects.Dtos
{
    public record ProjectDto(
        int Id,
        string Name,
        string Description,
        ProjectCategory Category,
        bool IsArchived
    );
}
