namespace WorknestV2.ApiService.Features.Tickets.Dto;

/// <summary>
/// DTO for updating an existing Ticket. Null fields (including TicketTypeId) are left unchanged.
/// </summary>
public record UpdateTicketDto(
    int Id,
    string? Title = null,
    string? Description = null,
    string? AssigneeId = null,
    string? DeveloperId = null,
    int? StoryPoints = null,
    string? StatusKey = null,
    string? PriorityKey = null,
    string? SeverityKey = null,
    string? EnvironmentKey = null,
    string[]? AcceptanceCriteria = null,
    string? BusinessBenefit = null,
    DateTime? ReleaseDate = null,
    byte[]? RowVersion = null,
    int? TicketTypeId = null
);
