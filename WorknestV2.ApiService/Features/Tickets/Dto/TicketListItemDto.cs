namespace WorknestV2.ApiService.Features.Tickets.Dto;

using WorknestV2.ApiService.Features.TicketTypes.Dto;

/// <summary>
/// DTO for list view (lightweight, fewer fields)
/// </summary>
/// <param name="TicketKey">Ticket identifier: project code and number, e.g. "ECOM-12"</param>
/// <param name="Type">The ticket's type (name, icon and color)</param>
public record TicketListItemDto(
    int Id,
    string TicketKey,
    TicketTypeDto? Type,
    string Title,
    string StatusKey,
    string? AssigneeDisplayName,
    int? StoryPoints,
    string? PriorityKey,
    DateTime CreatedAt,
    string? EnvironmentKey,
    DateTime? DeletedAt
);
