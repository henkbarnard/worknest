namespace WorknestV2.ApiService.Controllers;

using MediatR;
using Microsoft.AspNetCore.Mvc;
using WorknestV2.ApiService.Features.Projects.Commands.CreateProject;
using WorknestV2.ApiService.Features.Projects.Commands.UpdateProject;
using WorknestV2.ApiService.Features.Projects.Dto;
using WorknestV2.ApiService.Features.Projects.Queries.GetProjectById;
using WorknestV2.ApiService.Features.Projects.Queries.ListProjects;
using WorknestV2.ApiService.Shared.Results;

/// <summary>
/// Controller for Project management endpoints
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class ProjectsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProjectsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Create a new project
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<ProjectDto>> CreateProject([FromBody] CreateProjectCommand command)
    {
        var result = await _mediator.Send(command);
        return result.IsSuccess
            ? CreatedAtAction(nameof(GetProject), new { id = result.Data!.Id }, result.Data)
            : BadRequest(result.ErrorMessage);
    }

    /// <summary>
    /// Get a project by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<ProjectDto>> GetProject(int id)
    {
        var result = await _mediator.Send(new GetProjectByIdQuery(id));
        return result.IsSuccess ? Ok(result.Data) : NotFound(result.ErrorMessage);
    }

    /// <summary>
    /// List all projects
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<PaginatedResultDto<ProjectDto>>> ListProjects(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20)
    {
        var query = new ListProjectsQuery(pageNumber, pageSize);
        var result = await _mediator.Send(query);
        return result.IsSuccess ? Ok(result.Data) : BadRequest(result.ErrorMessage);
    }

    /// <summary>
    /// Update a project
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<ProjectDto>> UpdateProject(int id, [FromBody] UpdateProjectCommand command)
    {
        var updatedCommand = command with { Id = id };
        var result = await _mediator.Send(updatedCommand);
        return result.IsSuccess ? Ok(result.Data) : BadRequest(result.ErrorMessage);
    }
}
