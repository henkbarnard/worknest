namespace WorknestV2.ApiService.Features.TicketTypes.Queries.ListTicketTypes;

using Microsoft.EntityFrameworkCore;
using WorknestV2.ApiService.Features.TicketTypes.Dto;
using WorknestV2.ApiService.Shared.Data;
using WorknestV2.ApiService.Shared.Results;

/// <summary>
/// Handler for ListTicketTypesQuery. Returns every ticket type ordered by SortOrder.
/// </summary>
public class ListTicketTypesHandler
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<ListTicketTypesHandler> _logger;

    public ListTicketTypesHandler(ApplicationDbContext context, ILogger<ListTicketTypesHandler> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Lists all ticket types.
    /// </summary>
    public async Task<Result<List<TicketTypeDto>>> Handle(ListTicketTypesQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var types = await _context.TicketTypes
                .OrderBy(t => t.SortOrder)
                .Select(t => new TicketTypeDto(t.Id, t.Name, t.Icon, t.Color))
                .ToListAsync(cancellationToken);

            return Result<List<TicketTypeDto>>.Success(types);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error listing ticket types");
            return Result<List<TicketTypeDto>>.Failure("An error occurred while retrieving ticket types");
        }
    }
}
