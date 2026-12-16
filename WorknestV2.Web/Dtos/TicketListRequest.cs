namespace WorknestV2.Web.Dtos;

/// <summary>
/// Paging, filter and sort settings for the backlog grid. Null filters are not applied.
/// </summary>
public class TicketListRequest
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public int? SprintId { get; set; }
    public string? StatusKey { get; set; }
    public string? AssigneeId { get; set; }
    public int? TicketTypeId { get; set; }

    /// <summary>
    /// One of: key, title, type, status, assignee, points, created
    /// </summary>
    public string? SortBy { get; set; }

    /// <summary>
    /// "asc" or "desc"
    /// </summary>
    public string? SortDirection { get; set; }
}
