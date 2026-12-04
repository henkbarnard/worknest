namespace WorknestV2.ApiService.Features.Tickets.Commands.CreateTicket;

using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using WorknestV2.ApiService.Features.Tickets.Dto;
using WorknestV2.ApiService.Shared.Data;
using WorknestV2.ApiService.Shared.Entities;
using WorknestV2.ApiService.Shared.Results;

/// <summary>
/// Handler for CreateTicketCommand
/// </summary>
public class CreateTicketHandler : IRequestHandler<CreateTicketCommand, Result<TicketDto>>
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
                .FirstOrDefaultAsync(s => s.Id == request.SprintId && !s.IsDeleted, cancellationToken);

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

            var ticket = new Ticket
            {
                Title = request.Title,
                Description = request.Description,
                SprintId = request.SprintId,
                ProjectId = sprint.ProjectId,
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
            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Ticket {TicketId} created successfully", ticket.Id);

            return Result<TicketDto>.Success(await MapToDto(ticket, cancellationToken));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating ticket");
            return Result<TicketDto>.Failure("An error occurred while creating the ticket");
        }
    }

    private async Task<TicketDto> MapToDto(Ticket ticket, CancellationToken cancellationToken)
    {
        var commentCount = await _context.TicketComments
            .CountAsync(c => c.TicketId == ticket.Id && !c.IsDeleted, cancellationToken);

        var acceptanceCriteria = ticket.AcceptanceCriteriaJson != null
            ? JsonSerializer.Deserialize<string[]>(ticket.AcceptanceCriteriaJson)
            : null;

        return new TicketDto(
            Id: ticket.Id,
            Title: ticket.Title,
            Description: ticket.Description,
            SprintId: ticket.SprintId,
            ProjectId: ticket.ProjectId,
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
