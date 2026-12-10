namespace WorknestV2.Web.Dtos;

/// <summary>
/// Create project request data transfer object
/// </summary>
public class CreateProjectDto
{
    public string Name { get; set; }
    public string Description { get; set; }
    public string OwnerId { get; set; }
}
