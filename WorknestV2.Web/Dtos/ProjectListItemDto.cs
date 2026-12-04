namespace WorknestV2.Web.Dtos;

/// <summary>
/// Project list item data transfer object for displaying projects in a list
/// </summary>
public class ProjectListItemDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string OwnerDisplayName { get; set; }
    public int SprintCount { get; set; }
    public int TicketCount { get; set; }
}
