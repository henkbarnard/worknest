namespace WorknestV2.ApiService.Features.Projects.Dto;

/// <summary>
/// DTO for returning Project details
/// </summary>
public record ProjectDto(
    int Id,
    string Name,
    string? Description,
    string OwnerDisplayName,
    int SprintCount,
    int TicketCount,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    DateTime? DeletedAt,
    byte[] RowVersion
);
