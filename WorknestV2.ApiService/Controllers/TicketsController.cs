namespace WorknestV2.ApiService.Controllers;

using Microsoft.AspNetCore.Mvc;
using WorknestV2.ApiService.Features.Tickets.Commands.CreateTicket;
using WorknestV2.ApiService.Features.Tickets.Commands.DeleteTicket;
using WorknestV2.ApiService.Features.Tickets.Commands.UpdateTicket;
using WorknestV2.ApiService.Features.Tickets.Dto;
using WorknestV2.ApiService.Features.Tickets.Queries.GetSprintBoard;
using WorknestV2.ApiService.Features.Tickets.Queries.GetTicketFilterOptions;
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
    private readonly CreateTicketHandler _createTicketHandler;
    private readonly GetTicketByIdHandler _getTicketByIdHandler;
    private readonly ListTicketsHandler _listTicketsHandler;
    private readonly UpdateTicketHandler _updateTicketHandler;
    private readonly DeleteTicketHandler _deleteTicketHandler;
    private readonly GetSprintBoardHandler _getSprintBoardHandler;
    private readonly GetTicketFilterOptionsHandler _getTicketFilterOptionsHandler;

    public TicketsController(
        CreateTicketHandler createTicketHandler,
        GetTicketByIdHandler getTicketByIdHandler,
        ListTicketsHandler listTicketsHandler,
        UpdateTicketHandler updateTicketHandler,
        DeleteTicketHandler deleteTicketHandler,
        GetSprintBoardHandler getSprintBoardHandler,
        GetTicketFilterOptionsHandler getTicketFilterOptionsHandler)
    {
        _createTicketHandler = createTicketHandler;
        _getTicketByIdHandler = getTicketByIdHandler;
        _listTicketsHandler = listTicketsHandler;
        _updateTicketHandler = updateTicketHandler;
        _deleteTicketHandler = deleteTicketHandler;
        _getSprintBoardHandler = getSprintBoardHandler;
        _getTicketFilterOptionsHandler = getTicketFilterOptionsHandler;
    }

    /// <summary>
    /// Create a new ticket
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<TicketDto>> CreateTicket(
        [FromBody] CreateTicketCommand command,
        CancellationToken cancellationToken)
    {
        var result = await _createTicketHandler.Handle(command, cancellationToken);
        return result.IsSuccess
            ? CreatedAtAction(nameof(GetTicket), new { id = result.Data!.Id }, result.Data)
            : BadRequest(result.ErrorMessage);
    }

    /// <summary>
    /// Get a ticket by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<TicketDto>> GetTicket(int id, CancellationToken cancellationToken)
    {
        var result = await _getTicketByIdHandler.Handle(new GetTicketByIdQuery(id), cancellationToken);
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
        [FromQuery] string? searchTerm = null,
        [FromQuery] int? ticketTypeId = null,
        [FromQuery] string? sortBy = null,
        [FromQuery] string? sortDirection = null,
        CancellationToken cancellationToken = default)
    {
        var query = new ListTicketsQuery(pageNumber, pageSize, sprintId, projectId, statusKey, assigneeId, ownerId, searchTerm, ticketTypeId, sortBy, sortDirection);
        var result = await _listTicketsHandler.Handle(query, cancellationToken);
        return result.IsSuccess ? Ok(result.Data) : BadRequest(result.ErrorMessage);
    }

    /// <summary>
    /// Update a ticket
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<TicketDto>> UpdateTicket(
        int id,
        [FromBody] UpdateTicketCommand command,
        CancellationToken cancellationToken)
    {
        var updatedCommand = command with { Id = id };
        var result = await _updateTicketHandler.Handle(updatedCommand, cancellationToken);
        return result.IsSuccess ? Ok(result.Data) : BadRequest(result.ErrorMessage);
    }

    /// <summary>
    /// Delete (archive) a ticket
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTicket(int id, CancellationToken cancellationToken)
    {
        var result = await _deleteTicketHandler.Handle(new DeleteTicketCommand(id), cancellationToken);
        return result.IsSuccess ? NoContent() : BadRequest(result.ErrorMessage);
    }

    /// <summary>
    /// Get sprint board (Kanban view with swim lanes)
    /// </summary>
    /// <summary>
    /// Get the sprints, statuses, users and ticket types used to fill the backlog filter dropdowns
    /// </summary>
    [HttpGet("filter-options")]
    public async Task<ActionResult<TicketFilterOptionsDto>> GetFilterOptions(CancellationToken cancellationToken)
    {
        var result = await _getTicketFilterOptionsHandler.Handle(new GetTicketFilterOptionsQuery(), cancellationToken);
        return result.IsSuccess ? Ok(result.Data) : BadRequest(result.ErrorMessage);
    }

    [HttpGet("board/sprint/{sprintId}")]
    public async Task<ActionResult<TicketBoardDto>> GetSprintBoard(int sprintId, CancellationToken cancellationToken)
    {
        var result = await _getSprintBoardHandler.Handle(new GetSprintBoardQuery(sprintId), cancellationToken);
        return result.IsSuccess ? Ok(result.Data) : NotFound(result.ErrorMessage);
    }
}
