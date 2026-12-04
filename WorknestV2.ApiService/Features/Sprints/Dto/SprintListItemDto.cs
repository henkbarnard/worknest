namespace WorknestV2.ApiService.Features.Sprints.Dto;

/// <summary>
/// DTO for list view
/// </summary>
public record SprintListItemDto(
    int Id,
    string Name,
    string Status,
    int TicketCount,
    DateTime StartDate,
    DateTime EndDate
);
