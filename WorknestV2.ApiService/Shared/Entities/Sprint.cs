namespace WorknestV2.ApiService.Shared.Entities;

using System.ComponentModel.DataAnnotations;

/// <summary>
/// A Sprint is a time-boxed iteration within a Project. Contains Tickets for completion.
/// </summary>
public class Sprint
{
    /// <summary>
    /// Unique identifier for the sprint
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Sprint name (e.g., "Sprint 1", "Release 2.0")
    /// </summary>
    public string Name { get; set; } = "";

    /// <summary>
    /// Detailed description of sprint goals
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Project this sprint belongs to
    /// </summary>
    public int ProjectId { get; set; }

    /// <summary>
    /// Sprint duration in days
    /// </summary>
    public int DurationDays { get; set; }

    /// <summary>
    /// Start date of the sprint
    /// </summary>
    public DateTime StartDate { get; set; }

    /// <summary>
    /// End date of the sprint (calculated from StartDate + DurationDays)
    /// </summary>
    public DateTime EndDate => StartDate.AddDays(DurationDays);

    /// <summary>
    /// Current status: Planned, Active, Completed
    /// </summary>
    public SprintStatus Status { get; set; } = SprintStatus.Planned;

    /// <summary>
    /// When the sprint was created
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// When the sprint was last updated
    /// </summary>
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Soft delete: when the sprint was archived (null = not archived)
    /// </summary>
    public DateTime? DeletedAt { get; set; }

    /// <summary>
    /// Whether the sprint is archived
    /// </summary>
    public bool IsDeleted => DeletedAt.HasValue;

    // Concurrency token for optimistic locking
    [Timestamp]
    public byte[] RowVersion { get; set; } = [];

    // Navigation properties
    public Project? Project { get; set; }
    public ICollection<Ticket> Tickets { get; set; } = [];
}

/// <summary>
/// Sprint status enumeration
/// </summary>
public enum SprintStatus
{
    Planned = 0,
    Active = 1,
    Completed = 2
}
