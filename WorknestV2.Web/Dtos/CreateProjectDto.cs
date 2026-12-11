namespace WorknestV2.Web.Dtos;

/// <summary>
/// Create project request data transfer object
/// </summary>
public class CreateProjectDto
{
    public string Name { get; set; }
    /// <summary>
    /// Project code, the prefix of the project's ticket identifiers (e.g. "ECOM")
    /// </summary>
    public string Code { get; set; }
    public string Description { get; set; }
    public string OwnerId { get; set; }
}
