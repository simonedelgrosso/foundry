using System.ComponentModel.DataAnnotations;

using Foundry.Domain.Enums;

namespace Foundry.Api.Dtos.Projects.CreateProject
{
    public record CreateProjectRequestDto
    {
        [Required]
        [MaxLength(255)]
        public string? Name { get; init; }

        [Required]
        public string? Description { get; init; }

        [Required]
        public ProjectCategory? Category { get; init; }
    }
}
