using Microsoft.AspNetCore.Mvc;

using System.ComponentModel.DataAnnotations;

using Foundry.Api.Dtos.Projects;
using Foundry.Api.Dtos.Projects.CreateProject;
using Foundry.Api.Dtos.Projects.UpdateProject;
using Foundry.Application.Projects.ArchiveState;
using Foundry.Application.Projects.DeleteProject;
using Foundry.Application.Projects.CreateProject;
using Foundry.Application.Projects.GetProjectById;
using Foundry.Application.Projects.GetProjects;
using Foundry.Application.Projects.Filters;
using Foundry.Application.Projects.UpdateProject;
using Foundry.Domain.Enums;

namespace Foundry.Api.Controllers
{
    [ApiController]
    [Route("api/projects")]
    public class ProjectsController : ControllerBase
    {
        private readonly CreateProjectUseCase _createProjectUseCase;
        private readonly GetProjectsUseCase _getProjectsUseCase;
        private readonly GetProjectByIdUseCase _getProjectByIdUseCase;

        public ProjectsController(
            CreateProjectUseCase createProjectUseCase,
            GetProjectsUseCase getProjectsUseCase,
            GetProjectByIdUseCase getProjectByIdUseCase)
        {
            _createProjectUseCase = createProjectUseCase;
            _getProjectsUseCase = getProjectsUseCase;
            _getProjectByIdUseCase = getProjectByIdUseCase;
        }

        [HttpPost]
        [ProducesResponseType<ProjectDto>(StatusCodes.Status201Created)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]

        public async Task<ActionResult<ProjectDto>> CreateProject(
            [FromBody] CreateProjectRequestDto request, 
            CancellationToken cancellationToken = default)
        {
            var useCaseRequest = new CreateProjectRequest(request.Name!, request.Description!, request.Category!.Value);
            var useCaseResponse = await _createProjectUseCase.ExecuteAsync(useCaseRequest, cancellationToken);

            var response = new ProjectDto(
                useCaseResponse.Id, 
                useCaseResponse.Name, 
                useCaseResponse.Description, 
                useCaseResponse.Category, 
                useCaseResponse.IsArchived);

            return CreatedAtAction(nameof(GetProjectById), new { id = response.Id }, response);
        }

        [HttpGet]
        [ProducesResponseType<IReadOnlyList<ProjectDto>>(StatusCodes.Status200OK)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IReadOnlyList<ProjectDto>>> GetProjects(
            [FromQuery] string? status = null,
            CancellationToken cancellationToken = default)
        {
            if (!Request.Query.ContainsKey(nameof(status)))
            {
                status = nameof(ProjectStatusFilter.All);
            }

            if (!Enum.GetNames<ProjectStatusFilter>().Contains(status, StringComparer.OrdinalIgnoreCase))
            {
                ModelState.AddModelError(
                    nameof(status),
                    "Invalid project status filter.");

                return ValidationProblem(ModelState);
            }

            var statusFilter = Enum.Parse<ProjectStatusFilter>(
                status!,
                ignoreCase: true);

            var useCaseResponse = await _getProjectsUseCase.ExecuteAsync(statusFilter, cancellationToken);

            var response = useCaseResponse
                .Select(p => new ProjectDto(
                    p.Id,
                    p.Name,
                    p.Description,
                    p.Category,
                    p.IsArchived))
                .ToList();

            return Ok(response);
        }

        [HttpGet("{id}")]
        [ProducesResponseType<ProjectDto>(StatusCodes.Status200OK)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ProjectDto>> GetProjectById(
            [FromRoute, Range(1, int.MaxValue)] int id,
            CancellationToken cancellationToken = default)
        {
            var project = await _getProjectByIdUseCase.ExecuteAsync(id, cancellationToken);

            if (project is null)
            {
                return Problem(statusCode: StatusCodes.Status404NotFound, title: "Project not found.");
            }

            return Ok(new ProjectDto(
                project.Id,
                project.Name,
                project.Description,
                project.Category,
                project.IsArchived));
        }

        [HttpPut("{id}")]
        [ProducesResponseType<ProjectDto>(StatusCodes.Status200OK)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ProjectDto>> UpdateProject(
            [FromRoute, Range(1, int.MaxValue)] int id,
            [FromBody] UpdateProjectRequestDto request,
            [FromServices] UpdateProjectUseCase useCase,
            CancellationToken cancellationToken = default)
        {
            if (!Enum.GetNames<ProjectCategory>().Contains(request.Category, StringComparer.OrdinalIgnoreCase))
            {
                ModelState.AddModelError("category", "Invalid project category.");
                return ValidationProblem(ModelState);
            }

            var category = Enum.Parse<ProjectCategory>(request.Category!, ignoreCase: true);
            var result = await useCase.ExecuteAsync(
                id, new UpdateProjectRequest(request.Name!, request.Description!, category), cancellationToken);

            return result switch
            {
                UpdateProjectResult.Updated(var project) => Ok(new ProjectDto(
                    project.Id, project.Name, project.Description, project.Category, project.IsArchived)),
                UpdateProjectResult.NotFound => Problem(
                    statusCode: StatusCodes.Status404NotFound, title: "Project not found."),
                UpdateProjectResult.Archived => Problem(
                    statusCode: StatusCodes.Status409Conflict, title: "Cannot modify an archived project."),
                _ => throw new InvalidOperationException("Unexpected project update result.")
            };
        }

        [HttpPost("{id}/archive")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ArchiveProject(
            [FromRoute, Range(1, int.MaxValue)] int id,
            [FromServices] ArchiveProjectUseCase useCase,
            CancellationToken cancellationToken = default)
        {
            var result = await useCase.ExecuteAsync(id, cancellationToken);
            return ArchiveStateResponse(result, "Cannot archive an archived project.");
        }

        [HttpPost("{id}/restore")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> RestoreProject(
            [FromRoute, Range(1, int.MaxValue)] int id,
            [FromServices] RestoreProjectUseCase useCase,
            CancellationToken cancellationToken = default)
        {
            var result = await useCase.ExecuteAsync(id, cancellationToken);
            return ArchiveStateResponse(result, "Cannot restore an active project.");
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteProject(
            [FromRoute, Range(1, int.MaxValue)] int id,
            [FromServices] DeleteProjectUseCase useCase,
            CancellationToken cancellationToken = default)
        {
            var result = await useCase.ExecuteAsync(id, cancellationToken);
            return result switch
            {
                DeleteProjectResult.Deleted => NoContent(),
                DeleteProjectResult.NotFound => Problem(
                    statusCode: StatusCodes.Status404NotFound, title: "Project not found."),
                DeleteProjectResult.Conflict => Problem(
                    statusCode: StatusCodes.Status409Conflict, title: "Cannot delete an active project."),
                _ => throw new InvalidOperationException("Unexpected project deletion result.")
            };
        }

        private IActionResult ArchiveStateResponse(ArchiveStateResult result, string conflictTitle) =>
            result switch
            {
                ArchiveStateResult.Changed => NoContent(),
                ArchiveStateResult.NotFound => Problem(
                    statusCode: StatusCodes.Status404NotFound, title: "Project not found."),
                ArchiveStateResult.Conflict => Problem(
                    statusCode: StatusCodes.Status409Conflict, title: conflictTitle),
                _ => throw new InvalidOperationException("Unexpected project archive state result.")
            };
    }
}
