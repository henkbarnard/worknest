namespace WorknestV2.ApiService.Features.Tickets.Commands.DeleteTicket;

/// <summary>
/// Command to soft-delete a Ticket (archive it)
/// </summary>
public record DeleteTicketCommand(int TicketId);
