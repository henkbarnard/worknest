namespace WorknestV2.ApiService.Controllers;

using MediatR;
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
    private readonly IMediator _mediator;

    public SprintsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Create a new sprint
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<SprintDto>> CreateSprint([FromBody] CreateSprintCommand command)
    {
        var result = await _mediator.Send(command);
        return result.IsSuccess
            ? CreatedAtAction(nameof(GetSprint), new { id = result.Data!.Id }, result.Data)
            : BadRequest(result.ErrorMessage);
    }

    /// <summary>
    /// Get a sprint by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<SprintDto>> GetSprint(int id)
    {
        var result = await _mediator.Send(new GetSprintByIdQuery(id));
        return result.IsSuccess ? Ok(result.Data) : NotFound(result.ErrorMessage);
    }

    /// <summary>
    /// List sprints for a project
    /// </summary>
    [HttpGet("project/{projectId}")]
    public async Task<ActionResult<PaginatedResultDto<SprintDto>>> ListSprintsByProject(
        int projectId,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20)
    {
        var query = new ListSprintsQuery(projectId, pageNumber, pageSize);
        var result = await _mediator.Send(query);
        return result.IsSuccess ? Ok(result.Data) : BadRequest(result.ErrorMessage);
    }

    /// <summary>
    /// Update a sprint
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<SprintDto>> UpdateSprint(int id, [FromBody] UpdateSprintCommand command)
    {
        var updatedCommand = command with { Id = id };
        var result = await _mediator.Send(updatedCommand);
        return result.IsSuccess ? Ok(result.Data) : BadRequest(result.ErrorMessage);
    }

    /// <summary>
    /// Delete (archive) a sprint
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteSprint(int id)
    {
        var result = await _mediator.Send(new DeleteSprintCommand(id));
        return result.IsSuccess ? NoContent() : BadRequest(result.ErrorMessage);
    }
}
