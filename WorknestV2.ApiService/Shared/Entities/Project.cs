namespace WorknestV2.ApiService.Shared.Entities;

using System.ComponentModel.DataAnnotations;

/// <summary>
/// A Project is a container for Sprints and Tickets. Each project can have its own configurations.
/// </summary>
public class Project
{
    /// <summary>
    /// Unique identifier for the project
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Project name
    /// </summary>
    public string Name { get; set; } = "";

    /// <summary>
    /// Short, unique, upper-case project code (e.g. "ECOM"). Used as the prefix of
    /// ticket identifiers such as "ECOM-12".
    /// </summary>
    public string Code { get; set; } = "";

    /// <summary>
    /// Detailed project description
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// User who owns/created the project
    /// </summary>
    public string OwnerId { get; set; } = "";

    /// <summary>
    /// When the project was created
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// When the project was last updated
    /// </summary>
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Soft delete: when the project was archived (null = not archived)
    /// </summary>
    public DateTime? DeletedAt { get; set; }

    // Concurrency token for optimistic locking
    [Timestamp]
    public byte[] RowVersion { get; set; } = [];

    // Navigation properties
    public ApplicationUser? Owner { get; set; }
    public ICollection<Sprint> Sprints { get; set; } = [];
    public ICollection<Ticket> Tickets { get; set; } = [];
    public ICollection<ProjectConfiguration> Configurations { get; set; } = [];
    public ICollection<ProjectMember> Members { get; set; } = [];
}
