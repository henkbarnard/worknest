namespace WorknestV2.ApiService.Features.Projects.Dto;

/// <summary>
/// DTO for updating an existing Project
/// </summary>
public record UpdateProjectDto(
    int Id,
    string? Name = null,
    string? Description = null
);
