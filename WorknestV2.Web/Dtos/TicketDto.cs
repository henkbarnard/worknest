namespace WorknestV2.Web.Dtos;

/// <summary>
/// Ticket data transfer object
/// </summary>
public class TicketDto
{
    public int Id { get; set; }

    /// <summary>
    /// Sequential number of the ticket within its project
    /// </summary>
    public int Number { get; set; }

    /// <summary>
    /// Ticket identifier: project code and number, e.g. "ECOM-12"
    /// </summary>
    public string TicketKey { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public int SprintId { get; set; }
    public int ProjectId { get; set; }

    /// <summary>
    /// Id of the item's type
    /// </summary>
    public int TicketTypeId { get; set; }

    /// <summary>
    /// Type of the item (name, icon and color)
    /// </summary>
    public TicketTypeDto? Type { get; set; }
    public string OwnerId { get; set; }
    public string OwnerDisplayName { get; set; }
    public string AssigneeId { get; set; }
    public string AssigneeDisplayName { get; set; }
    public string ReporterId { get; set; }
    public string ReporterDisplayName { get; set; }
    public string DeveloperId { get; set; }
    public string DeveloperDisplayName { get; set; }
    public string StatusKey { get; set; }
    public string PriorityKey { get; set; }
    public string SeverityKey { get; set; }
    public int? StoryPoints { get; set; }
    public string EnvironmentKey { get; set; }
    public string[] AcceptanceCriteria { get; set; }
    public string BusinessBenefit { get; set; }
    public DateTime? ReleaseDate { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public int CommentCount { get; set; }
}
