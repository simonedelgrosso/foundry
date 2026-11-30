using System.ComponentModel.DataAnnotations;

namespace Foundry.Api.Dtos.Projects.UpdateProject;

public sealed record UpdateProjectRequestDto
{
    [Required]
    [MaxLength(255)]
    public string? Name { get; init; }

    [Required]
    public string? Description { get; init; }

    [Required]
    public string? Category { get; init; }
}
