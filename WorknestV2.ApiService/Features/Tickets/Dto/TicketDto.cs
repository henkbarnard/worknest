namespace WorknestV2.ApiService.Features.Tickets.Dto;

using WorknestV2.ApiService.Features.TicketTypes.Dto;

/// <summary>
/// DTO for returning full Ticket details
/// </summary>
/// <param name="Number">Sequential number of the ticket within its project</param>
/// <param name="TicketKey">Ticket identifier: project code and number, e.g. "ECOM-12"</param>
/// <param name="TicketTypeId">Id of the ticket's type</param>
/// <param name="Type">The ticket's type (name, icon and color)</param>
public record TicketDto(
    int Id,
    int Number,
    string TicketKey,
    string Title,
    string? Description,
    int SprintId,
    int ProjectId,
    int TicketTypeId,
    TicketTypeDto? Type,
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
