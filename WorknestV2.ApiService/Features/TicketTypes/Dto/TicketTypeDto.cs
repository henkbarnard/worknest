namespace WorknestV2.ApiService.Features.TicketTypes.Dto;

/// <summary>
/// DTO for a ticket type (Bug, Story, Task, ...)
/// </summary>
/// <param name="Icon">Material Symbols icon name, e.g. "bug_report"</param>
/// <param name="Color">Color key for the icon: "red", "green", "orange" or "blue"</param>
public record TicketTypeDto(
    int Id,
    string Name,
    string Icon,
    string Color
);
