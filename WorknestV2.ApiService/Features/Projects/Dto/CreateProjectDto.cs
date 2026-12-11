namespace WorknestV2.ApiService.Features.Projects.Dto;

/// <summary>
/// DTO for creating a new Project. Code is optional; one is generated from the name when omitted.
/// </summary>
public record CreateProjectDto(
    string Name,
    string? Code,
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
        Code: null,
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
