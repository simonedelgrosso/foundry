using Microsoft.AspNetCore.Mvc;

using System.ComponentModel.DataAnnotations;

using Foundry.Api.Dtos.Projects;
using Foundry.Api.Dtos.Projects.CreateProject;
using Foundry.Application.Projects.CreateProject;
using Foundry.Application.Projects.GetProjectById;
using Foundry.Application.Projects.GetProjects;
using Foundry.Application.Projects.Filters;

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
    }
}
