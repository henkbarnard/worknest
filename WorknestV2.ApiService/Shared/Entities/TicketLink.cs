namespace WorknestV2.ApiService.Shared.Entities;

/// <summary>
/// Link between two Tickets (e.g., "depends on", "blocks", "related to")
/// </summary>
public class TicketLink
{
    /// <summary>
    /// Unique identifier
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Source Ticket
    /// </summary>
    public int SourceTicketId { get; set; }

    /// <summary>
    /// Target Ticket
    /// </summary>
    public int TargetTicketId { get; set; }

    /// <summary>
    /// Link type: "DependsOn", "Blocks", "RelatedTo"
    /// </summary>
    public string LinkType { get; set; } = "RelatedTo";

    /// <summary>
    /// When the link was created
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public Ticket? SourceTicket { get; set; }
    public Ticket? TargetTicket { get; set; }
}
