namespace WorknestV2.ApiService.Controllers;

using MediatR;
using Microsoft.AspNetCore.Mvc;
using WorknestV2.ApiService.Features.Tickets.Commands.CreateTicket;
using WorknestV2.ApiService.Features.Tickets.Commands.DeleteTicket;
using WorknestV2.ApiService.Features.Tickets.Commands.UpdateTicket;
using WorknestV2.ApiService.Features.Tickets.Dto;
using WorknestV2.ApiService.Features.Tickets.Queries.GetSprintBoard;
using WorknestV2.ApiService.Features.Tickets.Queries.GetTicketById;
using WorknestV2.ApiService.Features.Tickets.Queries.ListTickets;
using WorknestV2.ApiService.Shared.Results;

/// <summary>
/// Controller for Ticket management endpoints
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class TicketsController : ControllerBase
{
    private readonly IMediator _mediator;

    public TicketsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Create a new ticket
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<TicketDto>> CreateTicket([FromBody] CreateTicketCommand command)
    {
        var result = await _mediator.Send(command);
        return result.IsSuccess
            ? CreatedAtAction(nameof(GetTicket), new { id = result.Data!.Id }, result.Data)
            : BadRequest(result.ErrorMessage);
    }

    /// <summary>
    /// Get a ticket by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<TicketDto>> GetTicket(int id)
    {
        var result = await _mediator.Send(new GetTicketByIdQuery(id));
        return result.IsSuccess ? Ok(result.Data) : NotFound(result.ErrorMessage);
    }

    /// <summary>
    /// List tickets with filtering and pagination
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<PaginatedResultDto<TicketListItemDto>>> ListTickets(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] int? sprintId = null,
        [FromQuery] int? projectId = null,
        [FromQuery] string? statusKey = null,
        [FromQuery] string? assigneeId = null,
        [FromQuery] string? ownerId = null,
        [FromQuery] string? searchTerm = null)
    {
        var query = new ListTicketsQuery(pageNumber, pageSize, sprintId, projectId, statusKey, assigneeId, ownerId, searchTerm);
        var result = await _mediator.Send(query);
        return result.IsSuccess ? Ok(result.Data) : BadRequest(result.ErrorMessage);
    }

    /// <summary>
    /// Update a ticket
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<TicketDto>> UpdateTicket(int id, [FromBody] UpdateTicketCommand command)
    {
        var updatedCommand = command with { Id = id };
        var result = await _mediator.Send(updatedCommand);
        return result.IsSuccess ? Ok(result.Data) : BadRequest(result.ErrorMessage);
    }

    /// <summary>
    /// Delete (archive) a ticket
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTicket(int id)
    {
        var result = await _mediator.Send(new DeleteTicketCommand(id));
        return result.IsSuccess ? NoContent() : BadRequest(result.ErrorMessage);
    }

    /// <summary>
    /// Get sprint board (Kanban view with swim lanes)
    /// </summary>
    [HttpGet("board/sprint/{sprintId}")]
    public async Task<ActionResult<TicketBoardDto>> GetSprintBoard(int sprintId)
    {
        var result = await _mediator.Send(new GetSprintBoardQuery(sprintId));
        return result.IsSuccess ? Ok(result.Data) : NotFound(result.ErrorMessage);
    }
}
