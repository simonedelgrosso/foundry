using System.Diagnostics.CodeAnalysis;
using Foundry.Domain.Enums;
using Foundry.Domain.Exceptions;

namespace Foundry.Domain.Models;

public sealed class WorkItem
{
    public const int MaxTitleLength = 255;

    public int Id { get; private set; }
    public int ProjectId { get; private set; }
    public WorkItemType Type { get; private set; }
    public string Title { get; private set; }
    public string? Description { get; private set; }
    public string? CompletionCriteria { get; private set; }
    public WorkItemStatus Status { get; private set; }
    public WorkItemPriority Priority { get; private set; }

    private WorkItem(int projectId, WorkItemType type, string title, string? description,
        string? completionCriteria, WorkItemStatus status, WorkItemPriority priority)
    {
        if (projectId < 1)
        {
            throw new DomainValidationException("Project ID must be greater than zero.", nameof(projectId));
        }

        ProjectId = projectId;
        UpdateDetails(type, title, description, completionCriteria, status, priority);
    }

    public WorkItem(int projectId, WorkItemType type, string title, string? description = null,
        string? completionCriteria = null, WorkItemPriority priority = WorkItemPriority.Medium)
        : this(projectId, type, title, description, completionCriteria, WorkItemStatus.Open, priority)
    {
    }

    [MemberNotNull(nameof(Title))]
    public void UpdateDetails(WorkItemType type, string title, string? description,
        string? completionCriteria, WorkItemStatus status, WorkItemPriority priority)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new DomainValidationException("Title is required.", nameof(title));
        }

        if (title.Length > MaxTitleLength)
        {
            throw new DomainValidationException($"Title cannot exceed {MaxTitleLength} characters.", nameof(title));
        }

        ValidateEnum(type, nameof(type));
        ValidateEnum(status, nameof(status));
        ValidateEnum(priority, nameof(priority));

        Type = type;
        Title = title.Trim();
        Description = string.IsNullOrWhiteSpace(description) ? null : description;
        CompletionCriteria = string.IsNullOrWhiteSpace(completionCriteria) ? null : completionCriteria;
        Status = status;
        Priority = priority;
    }

    private static void ValidateEnum<T>(T value, string parameterName) where T : struct, Enum
    {
        if (!Enum.IsDefined(value))
        {
            throw new DomainValidationException($"Invalid work item {parameterName}.", parameterName);
        }
    }
}
