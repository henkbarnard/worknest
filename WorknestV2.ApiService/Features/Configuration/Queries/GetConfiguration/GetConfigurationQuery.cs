namespace WorknestV2.ApiService.Features.Configuration.Queries.GetConfiguration;

/// <summary>
/// Query to get project configuration by key
/// </summary>
public record GetConfigurationQuery(
    int ProjectId,
    string ConfigKey
);
