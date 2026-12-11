namespace WorknestV2.Web.Dtos;

/// <summary>
/// Update sprint request data transfer object
/// </summary>
public class UpdateSprintDto
{
    public string Name { get; set; }
    public string Description { get; set; }
    public int ProjectId { get; set; }
    public int DurationInDays { get; set; }
    public DateTime StartDate { get; set; }
    public string Status { get; set; }
}
