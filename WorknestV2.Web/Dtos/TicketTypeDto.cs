namespace WorknestV2.Web.Dtos;

/// <summary>
/// Type of a backlog item (Bug, Improvement, New Feature, Question, Story, Task)
/// </summary>
public class TicketTypeDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";

    /// <summary>
    /// Material Symbols icon name, e.g. "bug_report"
    /// </summary>
    public string Icon { get; set; } = "";

    /// <summary>
    /// Color key for the icon ("red", "green", "orange", "blue"), mapped to a type-color-* CSS class
    /// </summary>
    public string Color { get; set; } = "";
}
