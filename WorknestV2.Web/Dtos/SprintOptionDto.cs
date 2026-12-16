namespace WorknestV2.Web.Dtos;

/// <summary>
/// A sprint shown in a dropdown, labelled with its project code
/// </summary>
public class SprintOptionDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int ProjectId { get; set; }
    public string ProjectCode { get; set; }
}
