namespace WorknestV2.ApiService.Features.Tickets.Queries.ListTickets;

using Microsoft.EntityFrameworkCore;
using WorknestV2.ApiService.Features.Tickets.Dto;
using WorknestV2.ApiService.Features.TicketTypes.Dto;
using WorknestV2.ApiService.Shared.Data;
using WorknestV2.ApiService.Shared.Results;

/// <summary>
/// Handler for ListTicketsQuery
/// </summary>
public class ListTicketsHandler
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<ListTicketsHandler> _logger;

    public ListTicketsHandler(ApplicationDbContext context, ILogger<ListTicketsHandler> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Result<PaginatedResultDto<TicketListItemDto>>> Handle(
        ListTicketsQuery request,
        CancellationToken cancellationToken)
    {
        try
        {
            var query = _context.Tickets
                .Include(t => t.Assignee)
                .Where(t => !t.DeletedAt.HasValue);

            if (request.SprintId.HasValue)
                query = query.Where(t => t.SprintId == request.SprintId.Value);

            if (request.ProjectId.HasValue)
                query = query.Where(t => t.ProjectId == request.ProjectId.Value);

            if (!string.IsNullOrEmpty(request.StatusKey))
                query = query.Where(t => t.StatusKey == request.StatusKey);

            if (!string.IsNullOrEmpty(request.AssigneeId))
                query = query.Where(t => t.AssigneeId == request.AssigneeId);

            if (!string.IsNullOrEmpty(request.OwnerId))
                query = query.Where(t => t.OwnerId == request.OwnerId);

            if (!string.IsNullOrEmpty(request.SearchTerm))
                query = query.Where(t =>
                    (t.Project!.Code + "-" + t.Number).Contains(request.SearchTerm) ||
                    t.Title.Contains(request.SearchTerm) ||
                    t.Description != null && t.Description.Contains(request.SearchTerm));

            var totalCount = await query.CountAsync(cancellationToken);

            var pageNumber = Math.Max(request.PageNumber, 1);
            var pageSize = Math.Max(request.PageSize, 1);
            var skip = (pageNumber - 1) * pageSize;

            var items = await query
                .OrderByDescending(t => t.CreatedAt)
                .Skip(skip)
                .Take(pageSize)
                .Select(t => new TicketListItemDto(
                    Id: t.Id,
                    TicketKey: t.Project!.Code + "-" + t.Number,
                    Type: new TicketTypeDto(t.TicketType!.Id, t.TicketType.Name, t.TicketType.Icon, t.TicketType.Color),
                    Title: t.Title,
                    StatusKey: t.StatusKey,
                    AssigneeDisplayName: t.Assignee != null ? t.Assignee.DisplayName : null,
                    StoryPoints: t.StoryPoints,
                    PriorityKey: t.PriorityKey,
                    CreatedAt: t.CreatedAt,
                    EnvironmentKey: t.EnvironmentKey,
                    DeletedAt: t.DeletedAt
                ))
                .ToListAsync(cancellationToken);

            var result = new PaginatedResultDto<TicketListItemDto>(
                Items: items,
                TotalCount: totalCount,
                PageNumber: pageNumber,
                PageSize: pageSize
            );

            return Result<PaginatedResultDto<TicketListItemDto>>.Success(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error listing tickets");
            return Result<PaginatedResultDto<TicketListItemDto>>.Failure("An error occurred while retrieving tickets");
        }
    }
}
