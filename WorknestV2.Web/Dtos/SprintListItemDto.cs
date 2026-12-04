namespace WorknestV2.Web.Dtos;

/// <summary>
/// Sprint list item data transfer object for displaying sprints in a list
/// </summary>
public class SprintListItemDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Status { get; set; }
    public int DurationDays { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int TicketCount { get; set; }
}
