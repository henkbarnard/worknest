namespace WorknestV2.ApiService.Shared.Entities;

/// <summary>
/// A comment on a Ticket for discussion and collaboration
/// </summary>
public class TicketComment
{
    /// <summary>
    /// Unique identifier
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Ticket this comment belongs to
    /// </summary>
    public int TicketId { get; set; }

    /// <summary>
    /// User who wrote the comment
    /// </summary>
    public string AuthorId { get; set; } = "";

    /// <summary>
    /// Comment text
    /// </summary>
    public string Text { get; set; } = "";

    /// <summary>
    /// When the comment was created
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// When the comment was last edited (null if never edited)
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// When the comment was deleted (soft delete)
    /// </summary>
    public DateTime? DeletedAt { get; set; }

    /// <summary>
    /// Whether the comment is archived
    /// </summary>
    public bool IsDeleted => DeletedAt.HasValue;

    // Navigation properties
    public Ticket? Ticket { get; set; }
    public ApplicationUser? Author { get; set; }
}
