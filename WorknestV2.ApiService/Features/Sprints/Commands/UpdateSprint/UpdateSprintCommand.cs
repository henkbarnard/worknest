namespace WorknestV2.ApiService.Features.Sprints.Commands.UpdateSprint;

/// <summary>
/// Command to update an existing Sprint
/// </summary>
public record UpdateSprintCommand(
    int Id,
    string? Name = null,
    string? Description = null,
    int? DurationInDays = null,
    DateTime? StartDate = null
);
