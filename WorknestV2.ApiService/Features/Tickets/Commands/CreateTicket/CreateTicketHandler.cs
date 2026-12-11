namespace WorknestV2.ApiService.Features.Tickets.Commands.CreateTicket;

using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using WorknestV2.ApiService.Features.Tickets.Dto;
using WorknestV2.ApiService.Features.TicketTypes.Dto;
using WorknestV2.ApiService.Shared.Data;
using WorknestV2.ApiService.Shared.Entities;
using WorknestV2.ApiService.Shared.Projects;
using WorknestV2.ApiService.Shared.Results;

/// <summary>
/// Handler for CreateTicketCommand
/// </summary>
public class CreateTicketHandler
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<CreateTicketHandler> _logger;

    public CreateTicketHandler(ApplicationDbContext context, ILogger<CreateTicketHandler> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Result<TicketDto>> Handle(CreateTicketCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var sprint = await _context.Sprints
                .Include(s => s.Project)
                .FirstOrDefaultAsync(s => s.Id == request.SprintId, cancellationToken);

            if (sprint == null)
            {
                _logger.LogWarning("Sprint {SprintId} not found", request.SprintId);
                return Result<TicketDto>.Failure("Sprint not found");
            }

            var owner = await _context.Users.FindAsync(new object[] { request.OwnerId }, cancellationToken);
            var reporter = await _context.Users.FindAsync(new object[] { request.ReporterId }, cancellationToken);

            if (owner == null || reporter == null)
            {
                _logger.LogWarning("Invalid Owner or Reporter ID");
                return Result<TicketDto>.Failure("Owner or Reporter not found");
            }

            var ticketTypeId = request.TicketTypeId ?? TicketTypeSeed.TaskId;
            var ticketType = await _context.TicketTypes.FindAsync(new object[] { ticketTypeId }, cancellationToken);
            if (ticketType == null)
            {
                _logger.LogWarning("Ticket type {TicketTypeId} not found", ticketTypeId);
                return Result<TicketDto>.Failure("Ticket type not found");
            }

            var ticket = new Ticket
            {
                Title = request.Title,
                Description = request.Description,
                SprintId = request.SprintId,
                ProjectId = sprint.ProjectId,
                TicketTypeId = ticketType.Id,
                TicketType = ticketType,
                OwnerId = request.OwnerId,
                AssigneeId = request.AssigneeId,
                ReporterId = request.ReporterId,
                DeveloperId = request.DeveloperId,
                StoryPoints = request.StoryPoints,
                StatusKey = request.StatusKey ?? "To Do",
                PriorityKey = request.PriorityKey,
                SeverityKey = request.SeverityKey,
                EnvironmentKey = request.EnvironmentKey,
                AcceptanceCriteriaJson = request.AcceptanceCriteria != null
                    ? JsonSerializer.Serialize(request.AcceptanceCriteria)
                    : null,
                BusinessBenefit = request.BusinessBenefit,
                ReleaseDate = request.ReleaseDate,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Tickets.Add(ticket);

            // Take the next number in the project. The unique (ProjectId, Number) index rejects a
            // number another request claimed at the same time; then pick the next one and retry.
            const int maxAttempts = 3;
            for (var attempt = 1; ; attempt++)
            {
                ticket.Number = await GetNextTicketNumber(sprint.ProjectId, cancellationToken);
                try
                {
                    await _context.SaveChangesAsync(cancellationToken);
                    break;
                }
                catch (DbUpdateException ex) when (attempt < maxAttempts)
                {
                    _logger.LogWarning(ex, "Ticket number {Number} in project {ProjectId} was taken, retrying",
                        ticket.Number, sprint.ProjectId);
                }
            }

            var ticketKey = TicketKey.Format(sprint.Project?.Code, ticket.Number);
            _logger.LogInformation("Ticket {TicketId} ({TicketKey}) created successfully", ticket.Id, ticketKey);

            return Result<TicketDto>.Success(await MapToDto(ticket, ticketKey, cancellationToken));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating ticket");
            return Result<TicketDto>.Failure("An error occurred while creating the ticket");
        }
    }

    /// <summary>
    /// Returns one more than the highest ticket number used in the project, archived tickets included,
    /// so numbers are never reused.
    /// </summary>
    private async Task<int> GetNextTicketNumber(int projectId, CancellationToken cancellationToken)
    {
        var highest = await _context.Tickets
            .Where(t => t.ProjectId == projectId)
            .MaxAsync(t => (int?)t.Number, cancellationToken);
        return (highest ?? 0) + 1;
    }

    private async Task<TicketDto> MapToDto(Ticket ticket, string ticketKey, CancellationToken cancellationToken)
    {
        var commentCount = await _context.TicketComments
            .CountAsync(c => c.TicketId == ticket.Id && !c.DeletedAt.HasValue, cancellationToken);

        var acceptanceCriteria = ticket.AcceptanceCriteriaJson != null
            ? JsonSerializer.Deserialize<string[]>(ticket.AcceptanceCriteriaJson)
            : null;

        return new TicketDto(
            Id: ticket.Id,
            Number: ticket.Number,
            TicketKey: ticketKey,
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
