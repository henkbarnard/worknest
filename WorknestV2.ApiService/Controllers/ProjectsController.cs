namespace WorknestV2.ApiService.Controllers;

using Microsoft.AspNetCore.Mvc;
using WorknestV2.ApiService.Features.Projects.Commands.CreateProject;
using WorknestV2.ApiService.Features.Projects.Commands.DeleteProject;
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
    private readonly CreateProjectHandler _createProjectHandler;
    private readonly GetProjectByIdHandler _getProjectByIdHandler;
    private readonly ListProjectsHandler _listProjectsHandler;
    private readonly UpdateProjectHandler _updateProjectHandler;
    private readonly DeleteProjectHandler _deleteProjectHandler;

    public ProjectsController(
        CreateProjectHandler createProjectHandler,
        GetProjectByIdHandler getProjectByIdHandler,
        ListProjectsHandler listProjectsHandler,
        UpdateProjectHandler updateProjectHandler,
        DeleteProjectHandler deleteProjectHandler)
    {
        _createProjectHandler = createProjectHandler;
        _getProjectByIdHandler = getProjectByIdHandler;
        _listProjectsHandler = listProjectsHandler;
        _updateProjectHandler = updateProjectHandler;
        _deleteProjectHandler = deleteProjectHandler;
    }

    /// <summary>
    /// Create a new project
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<ProjectDto>> CreateProject(
        [FromBody] CreateProjectCommand command,
        CancellationToken cancellationToken)
    {
        var result = await _createProjectHandler.Handle(command, cancellationToken);
        return result.IsSuccess
            ? CreatedAtAction(nameof(GetProject), new { id = result.Data!.Id }, result.Data)
            : BadRequest(result.ErrorMessage);
    }

    /// <summary>
    /// Get a project by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<ProjectDto>> GetProject(int id, CancellationToken cancellationToken)
    {
        var result = await _getProjectByIdHandler.Handle(new GetProjectByIdQuery(id), cancellationToken);
        return result.IsSuccess ? Ok(result.Data) : NotFound(result.ErrorMessage);
    }

    /// <summary>
    /// List all projects
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<PaginatedResultDto<ProjectDto>>> ListProjects(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var query = new ListProjectsQuery(pageNumber, pageSize);
        var result = await _listProjectsHandler.Handle(query, cancellationToken);
        return result.IsSuccess ? Ok(result.Data) : BadRequest(result.ErrorMessage);
    }

    /// <summary>
    /// Update a project
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<ProjectDto>> UpdateProject(
        int id,
        [FromBody] UpdateProjectCommand command,
        CancellationToken cancellationToken)
    {
        var updatedCommand = command with { Id = id };
        var result = await _updateProjectHandler.Handle(updatedCommand, cancellationToken);
        return result.IsSuccess ? Ok(result.Data) : BadRequest(result.ErrorMessage);
    }

    /// <summary>
    /// Delete (archive) a project
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProject(int id, CancellationToken cancellationToken)
    {
        var result = await _deleteProjectHandler.Handle(new DeleteProjectCommand(id), cancellationToken);
        return result.IsSuccess ? NoContent() : NotFound(result.ErrorMessage);
    }
}
