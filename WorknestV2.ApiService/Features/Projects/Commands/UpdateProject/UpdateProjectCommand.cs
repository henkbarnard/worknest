namespace WorknestV2.ApiService.Features.Projects.Commands.UpdateProject;

/// <summary>
/// Command to update an existing Project
/// </summary>
/// <param name="Id">Project to update</param>
/// <param name="Name">New name, or null to keep the current one</param>
/// <param name="Description">New description, or null to keep the current one</param>
/// <param name="Code">
/// New project code, or null to keep the current one. Existing ticket identifiers
/// follow the new code because they are built from it.
/// </param>
public record UpdateProjectCommand(
    int Id,
    string? Name = null,
    string? Description = null,
    string? Code = null
);
