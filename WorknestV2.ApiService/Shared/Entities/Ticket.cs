namespace WorknestV2.ApiService.Shared.Entities;

using System.ComponentModel.DataAnnotations;

/// <summary>
/// A Ticket is a unit of work (task, bug, feature) within a Sprint.
/// </summary>
public class Ticket
{
    /// <summary>
    /// Unique identifier for the ticket
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Sequential number of the ticket within its project, starting at 1.
    /// Combined with the project code it forms the ticket identifier (e.g. "ECOM-12").
    /// </summary>
    public int Number { get; set; }

    /// <summary>
    /// Brief title/summary of the ticket
    /// </summary>
    public string Title { get; set; } = "";

    /// <summary>
    /// Detailed description of work needed
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Sprint this ticket belongs to
    /// </summary>
    public int SprintId { get; set; }

    /// <summary>
    /// Project this ticket belongs to (derived from Sprint)
    /// </summary>
    public int ProjectId { get; set; }

    /// <summary>
    /// Type of the ticket (Bug, Story, Task, ...); references TicketTypes
    /// </summary>
    public int TicketTypeId { get; set; }

    /// <summary>
    /// User responsible/accountable for the ticket
    /// </summary>
    public string OwnerId { get; set; } = "";

    /// <summary>
    /// User actively working on the ticket
    /// </summary>
    public string? AssigneeId { get; set; }

    /// <summary>
    /// User who reported/created the ticket
    /// </summary>
    public string ReporterId { get; set; } = "";

    /// <summary>
    /// Developer assigned to implement
    /// </summary>
    public string? DeveloperId { get; set; }

    /// <summary>
    /// Current status key (e.g., "To Do", "In Progress", "Done")
    /// References ProjectConfiguration for allowed values
    /// </summary>
    public string StatusKey { get; set; } = "To Do";

    /// <summary>
    /// Priority key (e.g., "Critical", "High", "Medium", "Low")
    /// References ProjectConfiguration for allowed values
    /// </summary>
    public string? PriorityKey { get; set; }

    /// <summary>
    /// Severity key for bugs (e.g., "Critical", "High", "Medium", "Low")
    /// References ProjectConfiguration for allowed values
    /// </summary>
    public string? SeverityKey { get; set; }

    /// <summary>
    /// Story points estimate (1-8 by default, configurable per project)
    /// </summary>
    public int? StoryPoints { get; set; }

    /// <summary>
    /// Environment key (optional): "DEV", "TEST", "STAGING", "PROD"
    /// </summary>
    public string? EnvironmentKey { get; set; }

    /// <summary>
    /// Acceptance criteria as JSON array
    /// </summary>
    public string? AcceptanceCriteriaJson { get; set; }

    /// <summary>
    /// Business value/benefit description
    /// </summary>
    public string? BusinessBenefit { get; set; }

    /// <summary>
    /// Target release date
    /// </summary>
    public DateTime? ReleaseDate { get; set; }

    /// <summary>
    /// When the ticket was created
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// When the ticket was last updated
    /// </summary>
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Soft delete: when the ticket was archived (null = not archived)
    /// </summary>
    public DateTime? DeletedAt { get; set; }

    // Concurrency token for optimistic locking
    [Timestamp]
    public byte[] RowVersion { get; set; } = [];

    // Navigation properties
    public Project? Project { get; set; }
    public Sprint? Sprint { get; set; }
    public TicketType? TicketType { get; set; }
    public ApplicationUser? Owner { get; set; }
    public ApplicationUser? Assignee { get; set; }
    public ApplicationUser? Reporter { get; set; }
    public ApplicationUser? Developer { get; set; }
    public ICollection<TicketComment> Comments { get; set; } = [];
    public ICollection<TicketAuditLog> AuditLogs { get; set; } = [];
    public ICollection<TicketLink> LinksFrom { get; set; } = [];
    public ICollection<TicketLink> LinksTo { get; set; } = [];
}

/// <summary>
/// Helper to deserialize acceptance criteria JSON
/// </summary>
public record AcceptanceCriterion(string Text, bool IsComplete = false);
