namespace WorknestV2.ApiService.Features.Projects.Dto;

/// <summary>
/// DTO for list view
/// </summary>
public record ProjectListItemDto(
    int Id,
    string Name,
    string? Description,
    string OwnerDisplayName,
    int SprintCount,
    int TicketCount
);
