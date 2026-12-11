namespace WorknestV2.ApiService.Shared.Data;

using WorknestV2.ApiService.Shared.Entities;

/// <summary>
/// The built-in ticket types. Used as EF Core seed data for new databases and by
/// <see cref="TicketTypeSchemaUpgrade"/> to add them to existing ones.
/// </summary>
public static class TicketTypeSeed
{
    /// <summary>Id of the "Bug" type.</summary>
    public const int BugId = 1;

    /// <summary>Id of the "Improvement" type.</summary>
    public const int ImprovementId = 2;

    /// <summary>Id of the "New Feature" type.</summary>
    public const int NewFeatureId = 3;

    /// <summary>Id of the "Question" type.</summary>
    public const int QuestionId = 4;

    /// <summary>Id of the "Story" type.</summary>
    public const int StoryId = 5;

    /// <summary>Id of the "Task" type; the default for tickets created without a type.</summary>
    public const int TaskId = 6;

    /// <summary>
    /// All built-in types, in display order.
    /// </summary>
    public static IReadOnlyList<TicketType> All { get; } =
    [
        new() { Id = BugId, Name = "Bug", Icon = "bug_report", Color = "red", SortOrder = 1 },
        new() { Id = ImprovementId, Name = "Improvement", Icon = "arrow_upward", Color = "green", SortOrder = 2 },
        new() { Id = NewFeatureId, Name = "New Feature", Icon = "add_box", Color = "green", SortOrder = 3 },
        new() { Id = QuestionId, Name = "Question", Icon = "help", Color = "orange", SortOrder = 4 },
        new() { Id = StoryId, Name = "Story", Icon = "bookmark", Color = "green", SortOrder = 5 },
        new() { Id = TaskId, Name = "Task", Icon = "check_box", Color = "blue", SortOrder = 6 },
    ];
}
