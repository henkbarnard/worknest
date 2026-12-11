namespace WorknestV2.ApiService.Features.Tickets.Queries.GetTicketById;

using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using WorknestV2.ApiService.Features.Tickets.Dto;
using WorknestV2.ApiService.Features.TicketTypes.Dto;
using WorknestV2.ApiService.Shared.Data;
using WorknestV2.ApiService.Shared.Projects;
using WorknestV2.ApiService.Shared.Results;

/// <summary>
/// Handler for GetTicketByIdQuery
/// </summary>
public class GetTicketByIdHandler
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<GetTicketByIdHandler> _logger;

    public GetTicketByIdHandler(ApplicationDbContext context, ILogger<GetTicketByIdHandler> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Result<TicketDto>> Handle(GetTicketByIdQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var ticket = await _context.Tickets
                .Include(t => t.Project)
                .Include(t => t.TicketType)
                .Include(t => t.Owner)
                .Include(t => t.Assignee)
                .Include(t => t.Reporter)
                .Include(t => t.Developer)
                .FirstOrDefaultAsync(t => t.Id == request.TicketId, cancellationToken);

            if (ticket == null)
            {
                _logger.LogWarning("Ticket {TicketId} not found", request.TicketId);
                return Result<TicketDto>.Failure("Ticket not found");
            }

            var commentCount = await _context.TicketComments
                .CountAsync(c => c.TicketId == ticket.Id, cancellationToken);

            var acceptanceCriteria = ticket.AcceptanceCriteriaJson != null
                ? JsonSerializer.Deserialize<string[]>(ticket.AcceptanceCriteriaJson)
                : null;

            var dto = new TicketDto(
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
                OwnerDisplayName: ticket.Owner?.DisplayName,
                AssigneeId: ticket.AssigneeId,
                AssigneeDisplayName: ticket.Assignee?.DisplayName,
                ReporterId: ticket.ReporterId,
                ReporterDisplayName: ticket.Reporter?.DisplayName,
                DeveloperId: ticket.DeveloperId,
                DeveloperDisplayName: ticket.Developer?.DisplayName,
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

            return Result<TicketDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting ticket {TicketId}", request.TicketId);
            return Result<TicketDto>.Failure("An error occurred while retrieving the ticket");
        }
    }
}
