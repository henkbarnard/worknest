namespace WorknestV2.ApiService.Features.Configuration.Commands.UpdateConfiguration;

/// <summary>
/// Command to update project configuration (statuses, priorities, etc.)
/// </summary>
public record UpdateConfigurationCommand(
    int ProjectId,
    string ConfigKey,
    string[] Values
);
