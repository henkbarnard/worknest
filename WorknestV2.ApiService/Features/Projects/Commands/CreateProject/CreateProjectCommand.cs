namespace WorknestV2.ApiService.Features.Projects.Commands.CreateProject;

/// <summary>
/// Command to create a new Project
/// </summary>
/// <param name="Name">Project name</param>
/// <param name="Description">Optional project description</param>
/// <param name="Code">
/// Optional project code used as the ticket identifier prefix (e.g. "ECOM").
/// When omitted, one is generated from the project name.
/// </param>
/// <param name="OwnerId">
/// ID of the user who owns the project. Must match an existing user.
/// </param>
public record CreateProjectCommand(
    string Name,
    string? Description,
    string? Code = null,
    string? OwnerId = null
);
