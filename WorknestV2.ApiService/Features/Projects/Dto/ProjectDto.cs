namespace WorknestV2.ApiService.Features.Projects.Dto;

/// <summary>
/// DTO for returning Project details
/// </summary>
/// <param name="Code">Project code, the prefix of the project's ticket identifiers (e.g. "ECOM")</param>
public record ProjectDto(
    int Id,
    string Name,
    string Code,
    string? Description,
    string OwnerDisplayName,
    int SprintCount,
    int TicketCount,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    DateTime? DeletedAt,
    byte[] RowVersion
);
