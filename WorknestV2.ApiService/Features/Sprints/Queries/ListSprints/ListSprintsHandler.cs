namespace WorknestV2.ApiService.Features.Sprints.Queries.ListSprints;

using MediatR;
using Microsoft.EntityFrameworkCore;
using WorknestV2.ApiService.Features.Sprints.Dto;
using WorknestV2.ApiService.Shared.Data;
using WorknestV2.ApiService.Shared.Results;

/// <summary>
/// Handler for ListSprintsQuery
/// </summary>
public class ListSprintsHandler : IRequestHandler<ListSprintsQuery, Result<PaginatedResultDto<SprintDto>>>
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<ListSprintsHandler> _logger;

    public ListSprintsHandler(ApplicationDbContext context, ILogger<ListSprintsHandler> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Result<PaginatedResultDto<SprintDto>>> Handle(
        ListSprintsQuery request,
        CancellationToken cancellationToken)
    {
        try
        {
            var query = _context.Sprints
                .Include(s => s.Tickets)
                .Where(s => s.ProjectId == request.ProjectId && !s.IsDeleted);

            var totalCount = await query.CountAsync(cancellationToken);

            var pageNumber = Math.Max(request.PageNumber, 1);
            var pageSize = Math.Max(request.PageSize, 1);
            var skip = (pageNumber - 1) * pageSize;

            var items = await query
                .OrderByDescending(s => s.StartDate)
                .Skip(skip)
                .Take(pageSize)
                .Select(s => new SprintDto(
                    Id: s.Id,
                    Name: s.Name,
                    Description: s.Description,
                    ProjectId: s.ProjectId,
                    DurationDays: s.DurationDays,
                    StartDate: s.StartDate,
                    EndDate: s.EndDate,
                    Status: s.Status.ToString(),
                    TicketCount: s.Tickets.Count(t => !t.IsDeleted),
                    CreatedAt: s.CreatedAt,
                    UpdatedAt: s.UpdatedAt,
                    RowVersion: s.RowVersion
                ))
                .ToListAsync(cancellationToken);

            var result = new PaginatedResultDto<SprintDto>(
                Items: items,
                TotalCount: totalCount,
                PageNumber: pageNumber,
                PageSize: pageSize
            );

            return Result<PaginatedResultDto<SprintDto>>.Success(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error listing sprints for project {ProjectId}", request.ProjectId);
            return Result<PaginatedResultDto<SprintDto>>.Failure("An error occurred while retrieving sprints");
        }
    }
}
