namespace WorknestV2.ApiService.Shared.Entities;

/// <summary>
/// Represents a User's membership in a Project with their role
/// </summary>
public class ProjectMember
{
    /// <summary>
    /// Unique identifier
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Project
    /// </summary>
    public int ProjectId { get; set; }

    /// <summary>
    /// User
    /// </summary>
    public string UserId { get; set; } = "";

    /// <summary>
    /// Role in this project: "Admin", "ProjectOwner", "TeamMember"
    /// </summary>
    public string Role { get; set; } = "TeamMember";

    /// <summary>
    /// When the user joined the project
    /// </summary>
    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public Project? Project { get; set; }
    public ApplicationUser? User { get; set; }
}
