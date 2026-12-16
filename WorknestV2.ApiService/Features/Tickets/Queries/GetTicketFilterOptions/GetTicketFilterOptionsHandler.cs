namespace WorknestV2.ApiService.Features.Tickets.Queries.GetTicketFilterOptions;

using Microsoft.EntityFrameworkCore;
using WorknestV2.ApiService.Features.Tickets.Dto;
using WorknestV2.ApiService.Features.TicketTypes.Dto;
using WorknestV2.ApiService.Shared.Data;
using WorknestV2.ApiService.Shared.Results;

/// <summary>
/// Handler for GetTicketFilterOptionsQuery. Reads the sprints, statuses, users and ticket
/// types that the backlog filter dropdowns offer.
/// </summary>
public class GetTicketFilterOptionsHandler
{
    private const string StatusesConfigKey = "Statuses";

    private readonly ApplicationDbContext _context;
    private readonly ILogger<GetTicketFilterOptionsHandler> _logger;

    public GetTicketFilterOptionsHandler(ApplicationDbContext context, ILogger<GetTicketFilterOptionsHandler> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Loads the filter dropdown values. Statuses come from each project's Statuses
    /// configuration; if no project has one, they fall back to the statuses in use on tickets.
    /// </summary>
    public async Task<Result<TicketFilterOptionsDto>> Handle(GetTicketFilterOptionsQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var sprints = await _context.Sprints
                .Where(s => !s.DeletedAt.HasValue)
                .OrderBy(s => s.Project!.Code)
                .ThenBy(s => s.StartDate)
                .Select(s => new SprintOptionDto(s.Id, s.Name, s.ProjectId, s.Project!.Code))
                .ToListAsync(cancellationToken);

            var statusConfigs = await _context.ProjectConfigurations
                .Where(c => c.ConfigKey == StatusesConfigKey)
                .OrderBy(c => c.ProjectId)
                .ToListAsync(cancellationToken);

            var statuses = statusConfigs
                .SelectMany(c => c.GetValues())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (statuses.Count == 0)
            {
                statuses = await _context.Tickets
                    .Where(t => !t.DeletedAt.HasValue)
                    .Select(t => t.StatusKey)
                    .Distinct()
                    .OrderBy(s => s)
                    .ToListAsync(cancellationToken);
            }

            var users = await _context.Users
                .Where(u => !u.DeletedAt.HasValue)
                .OrderBy(u => u.DisplayName)
                .Select(u => new UserOptionDto(u.Id, u.DisplayName))
                .ToListAsync(cancellationToken);

            var types = await _context.TicketTypes
                .OrderBy(t => t.SortOrder)
                .Select(t => new TicketTypeDto(t.Id, t.Name, t.Icon, t.Color))
                .ToListAsync(cancellationToken);

            return Result<TicketFilterOptionsDto>.Success(new TicketFilterOptionsDto(sprints, statuses, users, types));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading ticket filter options");
            return Result<TicketFilterOptionsDto>.Failure("An error occurred while loading the filter options");
        }
    }
}
