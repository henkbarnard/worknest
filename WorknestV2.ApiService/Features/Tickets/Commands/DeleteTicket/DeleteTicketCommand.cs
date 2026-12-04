namespace WorknestV2.ApiService.Features.Tickets.Commands.DeleteTicket;

using MediatR;
using WorknestV2.ApiService.Shared.Results;

/// <summary>
/// Command to soft-delete a Ticket (archive it)
/// </summary>
public record DeleteTicketCommand(int TicketId) : IRequest<Result>;
