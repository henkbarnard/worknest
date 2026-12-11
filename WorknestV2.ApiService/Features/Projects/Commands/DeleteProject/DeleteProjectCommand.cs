namespace WorknestV2.ApiService.Features.Projects.Commands.DeleteProject;

/// <summary>
/// Command to soft-delete a Project
/// </summary>
public record DeleteProjectCommand(int ProjectId);
