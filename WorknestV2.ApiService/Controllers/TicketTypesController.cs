namespace WorknestV2.ApiService.Controllers;

using Microsoft.AspNetCore.Mvc;
using WorknestV2.ApiService.Features.TicketTypes.Dto;
using WorknestV2.ApiService.Features.TicketTypes.Queries.ListTicketTypes;

/// <summary>
/// Controller for ticket type lookup endpoints
/// </summary>
[ApiController]
[Route("api/ticket-types")]
public class TicketTypesController : ControllerBase
{
    private readonly ListTicketTypesHandler _listTicketTypesHandler;

    public TicketTypesController(ListTicketTypesHandler listTicketTypesHandler)
    {
        _listTicketTypesHandler = listTicketTypesHandler;
    }

    /// <summary>
    /// List all ticket types in display order
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<TicketTypeDto>>> ListTicketTypes(CancellationToken cancellationToken)
    {
        var result = await _listTicketTypesHandler.Handle(new ListTicketTypesQuery(), cancellationToken);
        return result.IsSuccess ? Ok(result.Data) : BadRequest(result.ErrorMessage);
    }
}
