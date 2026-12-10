namespace WorknestV2.ApiService.Features.Sprints.Commands.CreateSprint;

/// <summary>
/// Command to create a new Sprint
/// </summary>
public record CreateSprintCommand(
    string Name,
    string? Description,
    int ProjectId,
    int DurationInDays,
    DateTime StartDate
);
