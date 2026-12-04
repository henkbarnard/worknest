namespace WorknestV2.Web.Dtos;

/// <summary>
/// Sprint board ticket data transfer object
/// </summary>
public class SprintBoardTicketDto
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string StatusKey { get; set; }
    public string AssigneeDisplayName { get; set; }
    public int? StoryPoints { get; set; }
}
