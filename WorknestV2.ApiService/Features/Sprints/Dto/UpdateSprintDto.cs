namespace WorknestV2.ApiService.Features.Sprints.Dto;

/// <summary>
/// DTO for updating an existing Sprint
/// </summary>
public record UpdateSprintDto(
    int Id,
    string? Name = null,
    string? Description = null,
    int? DurationInDays = null,
    DateTime? StartDate = null
);
