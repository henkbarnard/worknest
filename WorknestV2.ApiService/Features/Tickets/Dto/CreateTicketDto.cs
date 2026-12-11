namespace WorknestV2.ApiService.Features.Tickets.Dto;

/// <summary>
/// DTO for creating a new Ticket. TicketTypeId defaults to Task when omitted.
/// </summary>
public record CreateTicketDto(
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
    DateTime? ReleaseDate = null,
    int? TicketTypeId = null
);
