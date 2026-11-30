using Foundry.Domain.Enums;

namespace Foundry.Application.Projects.UpdateProject;

public sealed record UpdateProjectRequest(string Name, string Description, ProjectCategory Category);
