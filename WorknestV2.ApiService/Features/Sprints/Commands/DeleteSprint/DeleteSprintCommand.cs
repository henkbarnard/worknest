namespace WorknestV2.ApiService.Features.Sprints.Commands.DeleteSprint;

/// <summary>
/// Command to soft-delete a Sprint
/// </summary>
public record DeleteSprintCommand(int SprintId);
