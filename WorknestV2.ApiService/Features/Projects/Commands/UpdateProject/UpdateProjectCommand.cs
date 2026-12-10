namespace WorknestV2.ApiService.Features.Projects.Commands.UpdateProject;

/// <summary>
/// Command to update an existing Project
/// </summary>
public record UpdateProjectCommand(
    int Id,
    string? Name = null,
    string? Description = null
);
