namespace WorknestV2.ApiService.Features.Sprints.Dto;

/// <summary>
/// DTO for creating a new Sprint
/// </summary>
public record CreateSprintDto(
    string Name,
    string? Description,
    int ProjectId,
    int DurationDays,
    DateTime StartDate
);
