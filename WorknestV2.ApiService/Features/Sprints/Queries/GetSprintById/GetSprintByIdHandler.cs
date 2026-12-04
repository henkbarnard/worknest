namespace WorknestV2.ApiService.Features.Sprints.Queries.GetSprintById;

using MediatR;
using Microsoft.EntityFrameworkCore;
using WorknestV2.ApiService.Features.Sprints.Dto;
using WorknestV2.ApiService.Shared.Data;
using WorknestV2.ApiService.Shared.Results;

/// <summary>
/// Handler for GetSprintByIdQuery
/// </summary>
public class GetSprintByIdHandler : IRequestHandler<GetSprintByIdQuery, Result<SprintDto>>
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<GetSprintByIdHandler> _logger;

    public GetSprintByIdHandler(ApplicationDbContext context, ILogger<GetSprintByIdHandler> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Result<SprintDto>> Handle(GetSprintByIdQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var sprint = await _context.Sprints
                .Include(s => s.Tickets)
                .FirstOrDefaultAsync(s => s.Id == request.SprintId && !s.IsDeleted, cancellationToken);

            if (sprint == null)
            {
                _logger.LogWarning("Sprint {SprintId} not found", request.SprintId);
                return Result<SprintDto>.Failure("Sprint not found");
            }

            var ticketCount = sprint.Tickets.Count(t => !t.IsDeleted);

            var dto = new SprintDto(
                Id: sprint.Id,
                Name: sprint.Name,
                Description: sprint.Description,
                ProjectId: sprint.ProjectId,
                DurationDays: sprint.DurationDays,
                StartDate: sprint.StartDate,
                EndDate: sprint.EndDate,
                Status: sprint.Status.ToString(),
                TicketCount: ticketCount,
                CreatedAt: sprint.CreatedAt,
                UpdatedAt: sprint.UpdatedAt,
                RowVersion: sprint.RowVersion
            );

            return Result<SprintDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting sprint {SprintId}", request.SprintId);
            return Result<SprintDto>.Failure("An error occurred while retrieving the sprint");
        }
    }
}
