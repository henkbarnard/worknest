namespace WorknestV2.ApiService.Features.Projects.Queries.ListProjects;

using MediatR;
using Microsoft.EntityFrameworkCore;
using WorknestV2.ApiService.Features.Projects.Dto;
using WorknestV2.ApiService.Shared.Data;
using WorknestV2.ApiService.Shared.Results;

/// <summary>
/// Handler for ListProjectsQuery
/// </summary>
public class ListProjectsHandler : IRequestHandler<ListProjectsQuery, Result<PaginatedResultDto<ProjectDto>>>
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<ListProjectsHandler> _logger;

    public ListProjectsHandler(ApplicationDbContext context, ILogger<ListProjectsHandler> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Result<PaginatedResultDto<ProjectDto>>> Handle(
        ListProjectsQuery request,
        CancellationToken cancellationToken)
    {
        try
        {
            var query = _context.Projects.Where(p => !p.IsDeleted);

            var totalCount = await query.CountAsync(cancellationToken);

            var pageNumber = Math.Max(request.PageNumber, 1);
            var pageSize = Math.Max(request.PageSize, 1);
            var skip = (pageNumber - 1) * pageSize;

            var items = await query
                .OrderByDescending(p => p.CreatedAt)
                .Skip(skip)
                .Take(pageSize)
                .Select(p => new ProjectDto(
                    Id: p.Id,
                    Name: p.Name,
                    Description: p.Description,
                    OwnerDisplayName: "System",
                    SprintCount: 0,
                    TicketCount: 0,
                    CreatedAt: p.CreatedAt,
                    UpdatedAt: p.UpdatedAt,
                    RowVersion: p.RowVersion
                ))
                .ToListAsync(cancellationToken);

            var result = new PaginatedResultDto<ProjectDto>(
                Items: items,
                TotalCount: totalCount,
                PageNumber: pageNumber,
                PageSize: pageSize
            );

            return Result<PaginatedResultDto<ProjectDto>>.Success(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error listing projects");
            return Result<PaginatedResultDto<ProjectDto>>.Failure("An error occurred while retrieving projects");
        }
    }
}
