namespace WorknestV2.Web.Dtos;

/// <summary>
/// Project data transfer object for displaying project details
/// </summary>
public class ProjectDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    /// <summary>
    /// Project code, the prefix of the project's ticket identifiers (e.g. "ECOM")
    /// </summary>
    public string Code { get; set; }
    public string Description { get; set; }
    public string OwnerDisplayName { get; set; }
    public int SprintCount { get; set; }
    public int TicketCount { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
