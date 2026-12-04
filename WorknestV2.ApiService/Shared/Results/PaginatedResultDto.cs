namespace WorknestV2.ApiService.Shared.Results;

/// <summary>
/// Generic paginated result DTO for list endpoints
/// </summary>
public record PaginatedResultDto<T>(
    List<T> Items,
    int TotalCount,
    int PageNumber,
    int PageSize
)
{
    public int TotalPages => (TotalCount + PageSize - 1) / PageSize;
    public bool HasPreviousPage => PageNumber > 1;
    public bool HasNextPage => PageNumber < TotalPages;
}
