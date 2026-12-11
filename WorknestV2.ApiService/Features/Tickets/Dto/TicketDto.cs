namespace WorknestV2.ApiService.Features.Tickets.Dto;

/// <summary>
/// DTO for returning full Ticket details
/// </summary>
/// <param name="Number">Sequential number of the ticket within its project</param>
/// <param name="TicketKey">Ticket identifier: project code and number, e.g. "ECOM-12"</param>
public record TicketDto(
    int Id,
    int Number,
    string TicketKey,
    string Title,
    string? Description,
    int SprintId,
    int ProjectId,
    string OwnerId,
    string? OwnerDisplayName,
    string? AssigneeId,
    string? AssigneeDisplayName,
    string ReporterId,
    string? ReporterDisplayName,
    string? DeveloperId,
    string? DeveloperDisplayName,
    string StatusKey,
    string? PriorityKey,
    string? SeverityKey,
    int? StoryPoints,
    string? EnvironmentKey,
    string[]? AcceptanceCriteria,
    string? BusinessBenefit,
    DateTime? ReleaseDate,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    int CommentCount,
    byte[] RowVersion
);
