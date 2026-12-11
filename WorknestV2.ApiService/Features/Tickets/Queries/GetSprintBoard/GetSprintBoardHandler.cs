namespace WorknestV2.ApiService.Features.Tickets.Queries.GetSprintBoard;

using Microsoft.EntityFrameworkCore;
using WorknestV2.ApiService.Features.Tickets.Dto;
using WorknestV2.ApiService.Features.TicketTypes.Dto;
using WorknestV2.ApiService.Shared.Data;
using WorknestV2.ApiService.Shared.Projects;
using WorknestV2.ApiService.Shared.Results;

/// <summary>
/// Handler for GetSprintBoardQuery
/// </summary>
public class GetSprintBoardHandler
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<GetSprintBoardHandler> _logger;

    public GetSprintBoardHandler(ApplicationDbContext context, ILogger<GetSprintBoardHandler> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Result<TicketBoardDto>> Handle(GetSprintBoardQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var sprint = await _context.Sprints
                .Include(s => s.Project)
                .Include(s => s.Tickets)
                .ThenInclude(t => t.Assignee)
                .Include(s => s.Tickets)
                .ThenInclude(t => t.TicketType)
                .FirstOrDefaultAsync(s => s.Id == request.SprintId && !s.DeletedAt.HasValue, cancellationToken);

            if (sprint == null)
            {
                _logger.LogWarning("Sprint {SprintId} not found", request.SprintId);
                return Result<TicketBoardDto>.Failure("Sprint not found");
            }

            var statusConfig = await _context.ProjectConfigurations
                .FirstOrDefaultAsync(
                    c => c.ProjectId == sprint.ProjectId && c.ConfigKey == "Statuses",
                    cancellationToken);

            var statuses = statusConfig?.GetValues() ?? new List<string> { "To Do", "In Progress", "Done" };

            var lanes = statuses
                .Select(status =>
                {
                    var ticketsInStatus = sprint.Tickets
                        .Where(t => t.StatusKey == status && !t.DeletedAt.HasValue)
                        .ToList();

                    var items = ticketsInStatus
                        .Select(t => new TicketBoardItemDto(
                            Id: t.Id,
                            TicketKey: TicketKey.Format(sprint.Project?.Code, t.Number),
                            Type: TicketTypeMapper.ToDto(t.TicketType),
                            Title: t.Title,
                            AssigneeDisplayName: t.Assignee?.DisplayName,
                            StoryPoints: t.StoryPoints,
                            PriorityKey: t.PriorityKey,
                            EnvironmentKey: t.EnvironmentKey
                        ))
                        .ToList();

                    return new TicketLaneDto(
                        StatusKey: status,
                        Count: ticketsInStatus.Count,
                        Tickets: items
                    );
                })
                .ToList();

            var board = new TicketBoardDto(
                SprintId: sprint.Id,
                SprintName: sprint.Name,
                Lanes: lanes
            );

            return Result<TicketBoardDto>.Success(board);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting sprint board for sprint {SprintId}", request.SprintId);
            return Result<TicketBoardDto>.Failure("An error occurred while retrieving the sprint board");
        }
    }
}
