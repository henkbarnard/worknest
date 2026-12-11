namespace WorknestV2.Web.Dtos;

/// <summary>
/// Sprint board ticket data transfer object
/// </summary>
public class SprintBoardTicketDto
{
    public int Id { get; set; }
    /// <summary>
    /// Ticket identifier: project code and number, e.g. "ECOM-12"
    /// </summary>
    public string TicketKey { get; set; }

    /// <summary>
    /// Type of the item (name, icon and color)
    /// </summary>
    public TicketTypeDto? Type { get; set; }
    public string Title { get; set; }
    public string StatusKey { get; set; }
    public string AssigneeDisplayName { get; set; }
    public int? StoryPoints { get; set; }
}
