namespace WorknestV2.ApiService.Features.Tickets.Dto;

/// <summary>
/// DTO for Kanban board view (grouped by status/swim lanes)
/// </summary>
public record TicketBoardDto(
    int SprintId,
    string SprintName,
    List<TicketLaneDto> Lanes
);

/// <summary>
/// A single swim lane (status column)
/// </summary>
public record TicketLaneDto(
    string StatusKey,
    int Count,
    List<TicketBoardItemDto> Tickets
);

/// <summary>
/// Ticket card for board display
/// </summary>
public record TicketBoardItemDto(
    int Id,
    string Title,
    string? AssigneeDisplayName,
    int? StoryPoints,
    string? PriorityKey,
    string? EnvironmentKey
);
