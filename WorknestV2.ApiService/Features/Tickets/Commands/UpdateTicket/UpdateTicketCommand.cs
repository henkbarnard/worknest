namespace WorknestV2.ApiService.Features.Tickets.Commands.UpdateTicket;

/// <summary>
/// Command to update an existing Ticket. Null fields (including TicketTypeId) are left unchanged.
/// </summary>
public record UpdateTicketCommand(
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
