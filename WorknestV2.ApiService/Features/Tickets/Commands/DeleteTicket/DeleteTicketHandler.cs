namespace WorknestV2.ApiService.Features.Tickets.Commands.DeleteTicket;

using MediatR;
using Microsoft.EntityFrameworkCore;
using WorknestV2.ApiService.Shared.Data;
using WorknestV2.ApiService.Shared.Results;

/// <summary>
/// Handler for DeleteTicketCommand
/// </summary>
public class DeleteTicketHandler : IRequestHandler<DeleteTicketCommand, Result>
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<DeleteTicketHandler> _logger;

    public DeleteTicketHandler(ApplicationDbContext context, ILogger<DeleteTicketHandler> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Result> Handle(DeleteTicketCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var ticket = await _context.Tickets
                .FirstOrDefaultAsync(t => t.Id == request.TicketId && !t.IsDeleted, cancellationToken);

            if (ticket == null)
            {
                _logger.LogWarning("Ticket {TicketId} not found", request.TicketId);
                return Result.Failure("Ticket not found");
            }

            ticket.DeletedAt = DateTime.UtcNow;
            ticket.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Ticket {TicketId} deleted (archived)", request.TicketId);
            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting ticket {TicketId}", request.TicketId);
            return Result.Failure("An error occurred while deleting the ticket");
        }
    }
}
