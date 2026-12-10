namespace WorknestV2.ApiService.Controllers;

using Microsoft.AspNetCore.Mvc;
using WorknestV2.ApiService.Features.Configuration.Commands.UpdateConfiguration;
using WorknestV2.ApiService.Features.Configuration.Dto;
using WorknestV2.ApiService.Features.Configuration.Queries.GetConfiguration;

/// <summary>
/// Controller for Project Configuration endpoints
/// </summary>
[ApiController]
[Route("api/projects/{projectId}/configuration")]
public class ConfigurationController(
    GetConfigurationHandler getConfigurationHandler,
    UpdateConfigurationHandler updateConfigurationHandler) : ControllerBase
{
    private readonly GetConfigurationHandler _getConfigurationHandler = getConfigurationHandler;
    private readonly UpdateConfigurationHandler _updateConfigurationHandler = updateConfigurationHandler;

    /// <summary>
    /// Get a configuration by key (e.g., Statuses, Priorities, Severities, StoryPoints)
    /// </summary>
    [HttpGet("{configKey}")]
    public async Task<ActionResult<ProjectConfigurationDto>> GetConfiguration(
        int projectId,
        string configKey,
        CancellationToken cancellationToken)
    {
        var query = new GetConfigurationQuery(projectId, configKey);
        var result = await _getConfigurationHandler.Handle(query, cancellationToken);
        return result.IsSuccess ? Ok(result.Data) : NotFound(result.ErrorMessage);
    }

    /// <summary>
    /// Update a configuration (e.g., add/remove statuses, priorities, etc.)
    /// </summary>
    [HttpPut("{configKey}")]
    public async Task<ActionResult<ProjectConfigurationDto>> UpdateConfiguration(
        int projectId,
        string configKey,
        [FromBody] string[] values,
        CancellationToken cancellationToken)
    {
        var command = new UpdateConfigurationCommand(projectId, configKey, values);
        var result = await _updateConfigurationHandler.Handle(command, cancellationToken);
        return result.IsSuccess ? Ok(result.Data) : BadRequest(result.ErrorMessage);
    }
}