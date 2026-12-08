using System.ComponentModel.DataAnnotations;
using Foundry.Domain.Models;

namespace Foundry.Api.Dtos.WorkItems;

public sealed class CreateWorkItemRequestDto
{
    [Required]
    public string? Type { get; set; }

    [Required, StringLength(WorkItem.MaxTitleLength)]
    public string? Title { get; set; }

    public string? Description { get; set; }
    public string? CompletionCriteria { get; set; }
    public string? Priority { get; set; }
}

public sealed class UpdateWorkItemRequestDto
{
    [Required]
    public string? Type { get; set; }

    [Required, StringLength(WorkItem.MaxTitleLength)]
    public string? Title { get; set; }

    public string? Description { get; set; }
    public string? CompletionCriteria { get; set; }

    [Required]
    public string? Status { get; set; }

    [Required]
    public string? Priority { get; set; }
}
