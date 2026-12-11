namespace WorknestV2.ApiService.Features.Projects.Dto;

/// <summary>
/// DTO for list view
/// </summary>
/// <param name="Code">Project code, the prefix of the project's ticket identifiers (e.g. "ECOM")</param>
public record ProjectListItemDto(
    int Id,
    string Name,
    string Code,
    string? Description,
    string OwnerDisplayName,
    int SprintCount,
    int TicketCount
);
