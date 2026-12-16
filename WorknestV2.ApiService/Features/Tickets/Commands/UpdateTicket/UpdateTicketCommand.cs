namespace WorknestV2.ApiService.Features.Tickets.Commands.UpdateTicket;

/// <summary>
/// Command to update an existing Ticket. Null fields (including TicketTypeId) are left unchanged.
/// Changing SprintId moves the ticket to that sprint's project; ProjectId, when given, must match it.
/// Moving to another project gives the ticket a new number (and so a new key) in that project.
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
    int? TicketTypeId = null,
    int? SprintId = null,
    int? ProjectId = null,
    string? OwnerId = null,
    string? ReporterId = null
);
