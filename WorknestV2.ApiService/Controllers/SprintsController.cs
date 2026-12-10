namespace WorknestV2.ApiService.Controllers;

using Microsoft.AspNetCore.Mvc;
using WorknestV2.ApiService.Features.Sprints.Commands.CreateSprint;
using WorknestV2.ApiService.Features.Sprints.Commands.DeleteSprint;
using WorknestV2.ApiService.Features.Sprints.Commands.UpdateSprint;
using WorknestV2.ApiService.Features.Sprints.Dto;
using WorknestV2.ApiService.Features.Sprints.Queries.GetSprintById;
using WorknestV2.ApiService.Features.Sprints.Queries.ListSprints;
using WorknestV2.ApiService.Shared.Results;

/// <summary>
/// Controller for Sprint management endpoints
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class SprintsController : ControllerBase
{
    private readonly CreateSprintHandler _createSprintHandler;
    private readonly GetSprintByIdHandler _getSprintByIdHandler;
    private readonly ListSprintsHandler _listSprintsHandler;
    private readonly UpdateSprintHandler _updateSprintHandler;
    private readonly DeleteSprintHandler _deleteSprintHandler;

    public SprintsController(
        CreateSprintHandler createSprintHandler,
        GetSprintByIdHandler getSprintByIdHandler,
        ListSprintsHandler listSprintsHandler,
        UpdateSprintHandler updateSprintHandler,
        DeleteSprintHandler deleteSprintHandler)
    {
        _createSprintHandler = createSprintHandler;
        _getSprintByIdHandler = getSprintByIdHandler;
        _listSprintsHandler = listSprintsHandler;
        _updateSprintHandler = updateSprintHandler;
        _deleteSprintHandler = deleteSprintHandler;
    }

    /// <summary>
    /// Create a new sprint
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<SprintDto>> CreateSprint(
        [FromBody] CreateSprintCommand command,
        CancellationToken cancellationToken)
    {
        var result = await _createSprintHandler.Handle(command, cancellationToken);
        return result.IsSuccess
            ? CreatedAtAction(nameof(GetSprint), new { id = result.Data!.Id }, result.Data)
            : BadRequest(result.ErrorMessage);
    }

    /// <summary>
    /// Get a sprint by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<SprintDto>> GetSprint(int id, CancellationToken cancellationToken)
    {
        var result = await _getSprintByIdHandler.Handle(new GetSprintByIdQuery(id), cancellationToken);
        return result.IsSuccess ? Ok(result.Data) : NotFound(result.ErrorMessage);
    }

    /// <summary>
    /// List sprints for a project
    /// </summary>
    [HttpGet("project/{projectId}")]
    public async Task<ActionResult<PaginatedResultDto<SprintDto>>> ListSprintsByProject(
        int projectId,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var query = new ListSprintsQuery(projectId, pageNumber, pageSize);
        var result = await _listSprintsHandler.Handle(query, cancellationToken);
        return result.IsSuccess ? Ok(result.Data) : BadRequest(result.ErrorMessage);
    }

    /// <summary>
    /// Update a sprint
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<SprintDto>> UpdateSprint(
        int id,
        [FromBody] UpdateSprintCommand command,
        CancellationToken cancellationToken)
    {
        var updatedCommand = command with { Id = id };
        var result = await _updateSprintHandler.Handle(updatedCommand, cancellationToken);
        return result.IsSuccess ? Ok(result.Data) : BadRequest(result.ErrorMessage);
    }

    /// <summary>
    /// Delete (archive) a sprint
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteSprint(int id, CancellationToken cancellationToken)
    {
        var result = await _deleteSprintHandler.Handle(new DeleteSprintCommand(id), cancellationToken);
        return result.IsSuccess ? NoContent() : BadRequest(result.ErrorMessage);
    }
}
