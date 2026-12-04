namespace WorknestV2.Web.Dtos;

/// <summary>
/// Paginated result wrapper for lists
/// </summary>
public class PaginatedResultDto<T>
{
    public List<T> Items { get; set; } = new();
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages { get; set; }
}
