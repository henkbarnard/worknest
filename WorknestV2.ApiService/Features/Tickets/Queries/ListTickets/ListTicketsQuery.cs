namespace WorknestV2.ApiService.Features.Tickets.Queries.ListTickets;

/// <summary>
/// Query to list Tickets with pagination, filtering and sorting.
/// SortBy is one of: key, title, type, status, assignee, points, created (default).
/// SortDirection is "asc" or "desc" (default "desc" for created, "asc" otherwise).
/// </summary>
public record ListTicketsQuery(
    int PageNumber = 1,
    int PageSize = 20,
    int? SprintId = null,
    int? ProjectId = null,
    string? StatusKey = null,
    string? AssigneeId = null,
    string? OwnerId = null,
    string? SearchTerm = null,
    int? TicketTypeId = null,
    string? SortBy = null,
    string? SortDirection = null
);
