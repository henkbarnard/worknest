namespace WorknestV2.ApiService.Shared.Entities;

/// <summary>
/// Audit trail for all changes to a Ticket
/// </summary>
public class TicketAuditLog
{
    /// <summary>
    /// Unique identifier
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Ticket that was changed
    /// </summary>
    public int TicketId { get; set; }

    /// <summary>
    /// User who made the change
    /// </summary>
    public string ChangedBy { get; set; } = "";

    /// <summary>
    /// Property name that was changed (e.g., "Status", "Assignee", "StoryPoints")
    /// </summary>
    public string PropertyName { get; set; } = "";

    /// <summary>
    /// Previous value (as string)
    /// </summary>
    public string? OldValue { get; set; }

    /// <summary>
    /// New value (as string)
    /// </summary>
    public string? NewValue { get; set; }

    /// <summary>
    /// When the change occurred
    /// </summary>
    public DateTime ChangedAt { get; set; } = DateTime.UtcNow;

    // Navigation property
    public Ticket? Ticket { get; set; }
}
