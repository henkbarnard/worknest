namespace WorknestV2.ApiService.Features.Configuration.Queries.GetConfiguration;

using MediatR;
using WorknestV2.ApiService.Features.Configuration.Dto;
using WorknestV2.ApiService.Shared.Results;

/// <summary>
/// Query to get project configuration by key
/// </summary>
public record GetConfigurationQuery(
    int ProjectId,
    string ConfigKey
) : IRequest<Result<ProjectConfigurationDto>>;
