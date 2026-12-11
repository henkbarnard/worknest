namespace WorknestV2.ApiService.Features.Tickets.Dto;

using WorknestV2.ApiService.Features.TicketTypes.Dto;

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
/// <param name="TicketKey">Ticket identifier: project code and number, e.g. "ECOM-12"</param>
/// <param name="Type">The ticket's type (name, icon and color)</param>
public record TicketBoardItemDto(
    int Id,
    string TicketKey,
    TicketTypeDto? Type,
    string Title,
    string? AssigneeDisplayName,
    int? StoryPoints,
    string? PriorityKey,
    string? EnvironmentKey
);
