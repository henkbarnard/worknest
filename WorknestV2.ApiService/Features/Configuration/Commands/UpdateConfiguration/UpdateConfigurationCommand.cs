namespace WorknestV2.ApiService.Features.Configuration.Commands.UpdateConfiguration;

using MediatR;
using WorknestV2.ApiService.Features.Configuration.Dto;
using WorknestV2.ApiService.Shared.Results;

/// <summary>
/// Command to update project configuration (statuses, priorities, etc.)
/// </summary>
public record UpdateConfigurationCommand(
    int ProjectId,
    string ConfigKey,
    string[] Values
) : IRequest<Result<ProjectConfigurationDto>>;
