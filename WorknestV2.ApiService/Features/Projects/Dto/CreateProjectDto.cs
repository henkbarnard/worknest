namespace WorknestV2.ApiService.Features.Projects.Dto;

/// <summary>
/// DTO for creating a new Project
/// </summary>
public record CreateProjectDto(
    string Name,
    string? Description,
    string[] StoryPointScale = default!,
    string[] Statuses = default!,
    string[] Priorities = default!,
    string[] Severities = default!,
    string[] Environments = default!
)
{
    public CreateProjectDto() : this(
        Name: "",
        Description: null,
        StoryPointScale: ["1", "2", "3", "5", "8"],
        Statuses: ["To Do", "In Progress", "In Review", "Done"],
        Priorities: ["Critical", "High", "Medium", "Low"],
        Severities: ["Critical", "High", "Medium", "Low"],
        Environments: ["DEV", "TEST", "STAGING", "PROD"]
    )
    {
    }
}
