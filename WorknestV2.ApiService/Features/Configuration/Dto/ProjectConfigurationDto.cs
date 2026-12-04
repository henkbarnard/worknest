namespace WorknestV2.ApiService.Features.Configuration.Dto;

/// <summary>
/// DTO for Project Configuration (Statuses, Priorities, Severities, StoryPoints)
/// </summary>
public record ProjectConfigurationDto(
    int Id,
    int ProjectId,
    string ConfigKey,
    List<string> Values
);
