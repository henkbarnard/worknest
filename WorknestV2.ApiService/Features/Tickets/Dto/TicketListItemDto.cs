namespace WorknestV2.ApiService.Features.Tickets.Dto;

/// <summary>
/// DTO for list view (lightweight, fewer fields)
/// </summary>
public record TicketListItemDto(
    int Id,
    string Title,
    string StatusKey,
    string? AssigneeDisplayName,
    int? StoryPoints,
    string? PriorityKey,
    DateTime CreatedAt,
    string? EnvironmentKey,
    DateTime? DeletedAt
);
