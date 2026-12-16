namespace WorknestV2.Web.Dtos;

/// <summary>
/// Update ticket request DTO
/// </summary>
public class UpdateTicketDto
{
    public string Title { get; set; }
    public string Description { get; set; }

    /// <summary>
    /// Sprint to move the item to; null leaves it unchanged. The item's project follows the sprint.
    /// </summary>
    public int? SprintId { get; set; }

    /// <summary>
    /// Project the item should be in; null leaves it unchanged. Must match the sprint's project.
    /// Moving to another project gives the item a new key in that project.
    /// </summary>
    public int? ProjectId { get; set; }

    /// <summary>
    /// Id of the owning user; null leaves it unchanged
    /// </summary>
    public string OwnerId { get; set; }

    /// <summary>
    /// Id of the reporting user; null leaves it unchanged
    /// </summary>
    public string ReporterId { get; set; }
    public string AssigneeId { get; set; }
    public string DeveloperId { get; set; }
    public string StatusKey { get; set; }
    public string PriorityKey { get; set; }
    public string SeverityKey { get; set; }
    public int? StoryPoints { get; set; }
    public string EnvironmentKey { get; set; }
    public string[] AcceptanceCriteria { get; set; }
    public string BusinessBenefit { get; set; }
    public DateTime? ReleaseDate { get; set; }

    /// <summary>
    /// Id of the item's type; null leaves it unchanged on update and means Task on create
    /// </summary>
    public int? TicketTypeId { get; set; }
    public byte[] RowVersion { get; set; }
}
