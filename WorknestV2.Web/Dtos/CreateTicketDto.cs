namespace WorknestV2.Web.Dtos;

/// <summary>
/// Create ticket request DTO
/// </summary>
public class CreateTicketDto
{
    public string Title { get; set; }
    public string Description { get; set; }
    public int SprintId { get; set; }
    public int ProjectId { get; set; }
    public string OwnerId { get; set; }
    public string AssigneeId { get; set; }
    public string ReporterId { get; set; }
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
}
