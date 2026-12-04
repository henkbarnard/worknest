namespace WorknestV2.ApiService.Shared.Entities;

using System.Text.Json;

/// <summary>
/// Per-project configuration for allowed values (statuses, priorities, etc.)
/// </summary>
public class ProjectConfiguration
{
    /// <summary>
    /// Unique identifier
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Project this configuration belongs to
    /// </summary>
    public int ProjectId { get; set; }

    /// <summary>
    /// Configuration key: "StoryPointScale", "Statuses", "Priorities", "Severities", "Environments"
    /// </summary>
    public string ConfigKey { get; set; } = "";

    /// <summary>
    /// JSON array of allowed values
    /// E.g., ["1", "2", "3", "5", "8"] for StoryPointScale
    /// E.g., ["To Do", "In Progress", "Done"] for Statuses
    /// </summary>
    public string Values { get; set; } = "[]";

    /// <summary>
    /// When created
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// When last updated
    /// </summary>
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation property
    public Project? Project { get; set; }

    /// <summary>
    /// Helper to deserialize Values JSON
    /// </summary>
    public List<string> GetValues() => JsonSerializer.Deserialize<List<string>>(Values) ?? [];

    /// <summary>
    /// Helper to serialize Values to JSON
    /// </summary>
    public void SetValues(List<string> values) => Values = JsonSerializer.Serialize(values);
}
