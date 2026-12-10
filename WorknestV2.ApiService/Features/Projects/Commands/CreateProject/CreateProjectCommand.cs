namespace WorknestV2.ApiService.Features.Projects.Commands.CreateProject;

/// <summary>
/// Command to create a new Project
/// </summary>
public record CreateProjectCommand(
    string Name,
    string? Description
);
