namespace WorknestV2.ApiService.Shared.Projects;

/// <summary>
/// Builds ticket identifiers from a project code and a ticket number, e.g. "ECOM-12".
/// </summary>
public static class TicketKey
{
    /// <summary>
    /// Formats the identifier for ticket <paramref name="number"/> of the project with code <paramref name="projectCode"/>.
    /// </summary>
    public static string Format(string? projectCode, int number) => $"{projectCode}-{number}";
}
