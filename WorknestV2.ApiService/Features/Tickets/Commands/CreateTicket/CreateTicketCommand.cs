namespace WorknestV2.ApiService.Features.Tickets.Commands.CreateTicket;

/// <summary>
/// Command to create a new Ticket
/// </summary>
public record CreateTicketCommand(
    string Title,
    string? Description,
    int SprintId,
    string OwnerId,
    string? AssigneeId,
    string ReporterId,
    string? DeveloperId = null,
    int? StoryPoints = null,
    string? StatusKey = null,
    string? PriorityKey = null,
    string? SeverityKey = null,
    string? EnvironmentKey = null,
    string[]? AcceptanceCriteria = null,
    string? BusinessBenefit = null,
    DateTime? ReleaseDate = null
);
