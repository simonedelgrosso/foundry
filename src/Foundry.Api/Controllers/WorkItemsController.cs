using System.ComponentModel.DataAnnotations;
using Foundry.Api.Dtos.WorkItems;
using Foundry.Application.WorkItems;
using Foundry.Domain.Enums;
using Microsoft.AspNetCore.Mvc;
using WorkItemDto = Foundry.Api.Dtos.WorkItems.WorkItemDto;

namespace Foundry.Api.Controllers;

[ApiController]
[Route("api/projects/{projectId}/work-items")]
[ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
public sealed class WorkItemsController : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<WorkItemDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<WorkItemDto>>> List(
        [FromRoute, Range(1, int.MaxValue)] int projectId,
        [FromQuery] string? status,
        [FromQuery] string? priority,
        [FromServices] GetWorkItemsUseCase useCase,
        CancellationToken cancellationToken)
    {
        var statusFilter = ReadFilter<WorkItemStatus>(nameof(status), status);
        var priorityFilter = ReadFilter<WorkItemPriority>(nameof(priority), priority);

        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var items = await useCase.ExecuteAsync(projectId, statusFilter, priorityFilter, cancellationToken);
        if (items is null)
        {
            return Problem(statusCode: StatusCodes.Status404NotFound, title: "Project not found.");
        }

        return Ok(items.Select(WorkItemDto.From).ToList());
    }

    [HttpGet("{id}")]
    [ProducesResponseType<WorkItemDto>(StatusCodes.Status200OK)]
    public async Task<ActionResult<WorkItemDto>> GetById(
        [FromRoute, Range(1, int.MaxValue)] int projectId,
        [FromRoute, Range(1, int.MaxValue)] int id,
        [FromServices] GetWorkItemUseCase useCase,
        CancellationToken cancellationToken)
    {
        var item = await useCase.ExecuteAsync(projectId, id, cancellationToken);
        if (item is null)
        {
            return WriteError(WorkItemWriteStatus.ItemNotFound);
        }

        return Ok(WorkItemDto.From(item));
    }

    [HttpPost]
    [ProducesResponseType<WorkItemDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<WorkItemDto>> Create(
        [FromRoute, Range(1, int.MaxValue)] int projectId,
        [FromBody] CreateWorkItemRequestDto request,
        [FromServices] CreateWorkItemUseCase useCase,
        CancellationToken cancellationToken)
    {
        var type = ReadEnum<WorkItemType>("type", request.Type);
        var priority = request.Priority is null ? null : ReadEnum<WorkItemPriority>("priority", request.Priority);
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var result = await useCase.ExecuteAsync(projectId, new CreateWorkItemRequest(
            type!.Value, request.Title!, request.Description, request.CompletionCriteria,
            priority), cancellationToken);

        if (result.Item is not { } item)
        {
            return WriteError(result.Status);
        }

        return CreatedAtAction(nameof(GetById), new { projectId, id = item.Id }, WorkItemDto.From(item));
    }

    [HttpPut("{id}")]
    [ProducesResponseType<WorkItemDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<WorkItemDto>> Update(
        [FromRoute, Range(1, int.MaxValue)] int projectId,
        [FromRoute, Range(1, int.MaxValue)] int id,
        [FromBody] UpdateWorkItemRequestDto request,
        [FromServices] UpdateWorkItemUseCase useCase,
        CancellationToken cancellationToken)
    {
        var type = ReadEnum<WorkItemType>("type", request.Type);
        var status = ReadEnum<WorkItemStatus>("status", request.Status);
        var priority = ReadEnum<WorkItemPriority>("priority", request.Priority);
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var result = await useCase.ExecuteAsync(projectId, id, new UpdateWorkItemRequest(
            type!.Value, request.Title!, request.Description, request.CompletionCriteria,
            status!.Value, priority!.Value), cancellationToken);

        if (result.Item is not { } item)
        {
            return WriteError(result.Status);
        }

        return Ok(WorkItemDto.From(item));
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(
        [FromRoute, Range(1, int.MaxValue)] int projectId,
        [FromRoute, Range(1, int.MaxValue)] int id,
        [FromServices] DeleteWorkItemUseCase useCase,
        CancellationToken cancellationToken)
    {
        var result = await useCase.ExecuteAsync(projectId, id, cancellationToken);
        return result == WorkItemWriteStatus.Saved ? NoContent() : WriteError(result);
    }

    private T? ReadFilter<T>(string name, string? value) where T : struct, Enum
    {
        if (!Request.Query.TryGetValue(name, out var values))
        {
            return null;
        }

        if (values.Count == 1)
        {
            return ReadEnum<T>(name, value);
        }

        ModelState.AddModelError(name, $"Invalid work item {name} filter.");
        return null;
    }

    private T? ReadEnum<T>(string name, string? value) where T : struct, Enum
    {
        if (Enum.GetNames<T>().Contains(value, StringComparer.OrdinalIgnoreCase))
        {
            return Enum.Parse<T>(value!, ignoreCase: true);
        }

        ModelState.AddModelError(name, $"Invalid work item {name}.");
        return null;
    }

    private ObjectResult WriteError(WorkItemWriteStatus status) => status switch
    {
        WorkItemWriteStatus.ProjectNotFound => Problem(
            statusCode: StatusCodes.Status404NotFound, title: "Project not found."),
        WorkItemWriteStatus.ItemNotFound => Problem(
            statusCode: StatusCodes.Status404NotFound, title: "Work item not found."),
        WorkItemWriteStatus.ProjectArchived => Problem(
            statusCode: StatusCodes.Status409Conflict, title: "Cannot modify an archived project."),
        _ => throw new InvalidOperationException("Unexpected work item write result.")
    };
}
