namespace WorknestV2.ApiService.Features.Sprints.Dto;

/// <summary>
/// DTO for returning Sprint details
/// </summary>
public record SprintDto(
    int Id,
    string Name,
    string? Description,
    int ProjectId,
    int DurationDays,
    DateTime StartDate,
    DateTime EndDate,
    string Status,
    int TicketCount,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    byte[] RowVersion
);
