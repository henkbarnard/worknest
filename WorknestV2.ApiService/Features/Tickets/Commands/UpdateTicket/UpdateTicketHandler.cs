namespace WorknestV2.ApiService.Features.Tickets.Commands.UpdateTicket;

using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using WorknestV2.ApiService.Features.Tickets.Dto;
using WorknestV2.ApiService.Features.TicketTypes.Dto;
using WorknestV2.ApiService.Shared.Data;
using WorknestV2.ApiService.Shared.Projects;
using WorknestV2.ApiService.Shared.Results;

/// <summary>
/// Handler for UpdateTicketCommand
/// </summary>
public class UpdateTicketHandler
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<UpdateTicketHandler> _logger;

    public UpdateTicketHandler(ApplicationDbContext context, ILogger<UpdateTicketHandler> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Result<TicketDto>> Handle(UpdateTicketCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var ticket = await _context.Tickets
                .Include(t => t.Project)
                .Include(t => t.TicketType)
                .FirstOrDefaultAsync(t => t.Id == request.Id && !t.DeletedAt.HasValue, cancellationToken);

            if (ticket == null)
            {
                _logger.LogWarning("Ticket {TicketId} not found", request.Id);
                return Result<TicketDto>.Failure("Ticket not found");
            }

            if (request.RowVersion != null && !ticket.RowVersion.SequenceEqual(request.RowVersion))
            {
                _logger.LogWarning("Concurrency conflict for ticket {TicketId}", request.Id);
                return Result<TicketDto>.Failure("This ticket has been modified by another user. Please refresh and try again.");
            }

            if (request.TicketTypeId.HasValue && request.TicketTypeId.Value != ticket.TicketTypeId)
            {
                var ticketType = await _context.TicketTypes.FindAsync(new object[] { request.TicketTypeId.Value }, cancellationToken);
                if (ticketType == null)
                {
                    _logger.LogWarning("Ticket type {TicketTypeId} not found", request.TicketTypeId.Value);
                    return Result<TicketDto>.Failure("Ticket type not found");
                }

                ticket.TicketTypeId = ticketType.Id;
                ticket.TicketType = ticketType;
            }

            if (!string.IsNullOrEmpty(request.Title))
                ticket.Title = request.Title;
            if (request.Description != null)
                ticket.Description = request.Description;
            if (request.AssigneeId != null)
                ticket.AssigneeId = request.AssigneeId;
            if (request.DeveloperId != null)
                ticket.DeveloperId = request.DeveloperId;
            if (request.StoryPoints.HasValue)
                ticket.StoryPoints = request.StoryPoints.Value;
            if (!string.IsNullOrEmpty(request.StatusKey))
                ticket.StatusKey = request.StatusKey;
            if (request.PriorityKey != null)
                ticket.PriorityKey = request.PriorityKey;
            if (request.SeverityKey != null)
                ticket.SeverityKey = request.SeverityKey;
            if (request.EnvironmentKey != null)
                ticket.EnvironmentKey = request.EnvironmentKey;
            if (request.AcceptanceCriteria != null)
                ticket.AcceptanceCriteriaJson = JsonSerializer.Serialize(request.AcceptanceCriteria);
            if (request.BusinessBenefit != null)
                ticket.BusinessBenefit = request.BusinessBenefit;
            if (request.ReleaseDate.HasValue)
                ticket.ReleaseDate = request.ReleaseDate.Value;

            ticket.UpdatedAt = DateTime.UtcNow;

            try
            {
                await _context.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException ex)
            {
                _logger.LogWarning(ex, "Concurrency exception updating ticket {TicketId}", request.Id);
                return Result<TicketDto>.Failure("This ticket has been modified by another user. Please refresh and try again.");
            }

            _logger.LogInformation("Ticket {TicketId} updated successfully", ticket.Id);

            return Result<TicketDto>.Success(await MapToDto(ticket, cancellationToken));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating ticket {TicketId}", request.Id);
            return Result<TicketDto>.Failure("An error occurred while updating the ticket");
        }
    }

    private async Task<TicketDto> MapToDto(Shared.Entities.Ticket ticket, CancellationToken cancellationToken)
    {
        var commentCount = await _context.TicketComments
            .CountAsync(c => c.TicketId == ticket.Id && !c.DeletedAt.HasValue, cancellationToken);

        var acceptanceCriteria = ticket.AcceptanceCriteriaJson != null
            ? JsonSerializer.Deserialize<string[]>(ticket.AcceptanceCriteriaJson)
            : null;

        return new TicketDto(
            Id: ticket.Id,
            Number: ticket.Number,
            TicketKey: TicketKey.Format(ticket.Project?.Code, ticket.Number),
            Title: ticket.Title,
            Description: ticket.Description,
            SprintId: ticket.SprintId,
            ProjectId: ticket.ProjectId,
            TicketTypeId: ticket.TicketTypeId,
            Type: TicketTypeMapper.ToDto(ticket.TicketType),
            OwnerId: ticket.OwnerId,
            OwnerDisplayName: null,
            AssigneeId: ticket.AssigneeId,
            AssigneeDisplayName: null,
            ReporterId: ticket.ReporterId,
            ReporterDisplayName: null,
            DeveloperId: ticket.DeveloperId,
            DeveloperDisplayName: null,
            StatusKey: ticket.StatusKey,
            PriorityKey: ticket.PriorityKey,
            SeverityKey: ticket.SeverityKey,
            StoryPoints: ticket.StoryPoints,
            EnvironmentKey: ticket.EnvironmentKey,
            AcceptanceCriteria: acceptanceCriteria,
            BusinessBenefit: ticket.BusinessBenefit,
            ReleaseDate: ticket.ReleaseDate,
            CreatedAt: ticket.CreatedAt,
            UpdatedAt: ticket.UpdatedAt,
            CommentCount: commentCount,
            RowVersion: ticket.RowVersion
        );
    }
}
