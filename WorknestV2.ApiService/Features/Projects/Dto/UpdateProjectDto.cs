namespace WorknestV2.ApiService.Features.Projects.Dto;

/// <summary>
/// DTO for updating an existing Project
/// </summary>
/// <param name="Code">New project code, or null to keep the current one</param>
public record UpdateProjectDto(
    int Id,
    string? Name = null,
    string? Description = null,
    string? Code = null
);
