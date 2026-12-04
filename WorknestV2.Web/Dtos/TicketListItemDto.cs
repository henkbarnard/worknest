namespace WorknestV2.Web.Dtos;

/// <summary>
/// Ticket list item for display in list views
/// </summary>
public class TicketListItemDto
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string AssigneeDisplayName { get; set; }
    public string StatusKey { get; set; }
    public int? StoryPoints { get; set; }
}
