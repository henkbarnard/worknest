namespace WorknestV2.ApiService.Shared.Entities;

/// <summary>
/// A kind of backlog item (Bug, Improvement, New Feature, Question, Story, Task).
/// Ids are fixed values, not generated, so they are the same in every database.
/// </summary>
public class TicketType
{
    /// <summary>
    /// Fixed identifier of the type
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Display name, e.g. "Bug"
    /// </summary>
    public string Name { get; set; } = "";

    /// <summary>
    /// Material Symbols icon name, e.g. "bug_report"
    /// </summary>
    public string Icon { get; set; } = "";

    /// <summary>
    /// Color key for the icon ("red", "green", "orange", "blue"); the UI maps it to a CSS class
    /// </summary>
    public string Color { get; set; } = "";

    /// <summary>
    /// Position of the type in pick lists (ascending)
    /// </summary>
    public int SortOrder { get; set; }

    // Navigation properties
    public ICollection<Ticket> Tickets { get; set; } = [];
}
