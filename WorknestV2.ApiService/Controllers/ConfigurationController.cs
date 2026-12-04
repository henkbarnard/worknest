namespace WorknestV2.ApiService.Controllers;

using MediatR;
using Microsoft.AspNetCore.Mvc;
using WorknestV2.ApiService.Features.Configuration.Commands.UpdateConfiguration;
using WorknestV2.ApiService.Features.Configuration.Dto;
using WorknestV2.ApiService.Features.Configuration.Queries.GetConfiguration;

/// <summary>
/// Controller for Project Configuration endpoints
/// </summary>
[ApiController]
[Route("api/projects/{projectId}/configuration")]
public class ConfigurationController : ControllerBase
{
    private readonly IMediator _mediator;

    public ConfigurationController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Get a configuration by key (e.g., Statuses, Priorities, Severities, StoryPoints)
    /// </summary>
    [HttpGet("{configKey}")]
    public async Task<ActionResult<ProjectConfigurationDto>> GetConfiguration(int projectId, string configKey)
    {
        var result = await _mediator.Send(new GetConfigurationQuery(projectId, configKey));
        return result.IsSuccess ? Ok(result.Data) : NotFound(result.ErrorMessage);
    }

    /// <summary>
    /// Update a configuration (e.g., add/remove statuses, priorities, etc.)
    /// </summary>
    [HttpPut("{configKey}")]
    public async Task<ActionResult<ProjectConfigurationDto>> UpdateConfiguration(
        int projectId,
        string configKey,
        [FromBody] string[] values)
    {
        var command = new UpdateConfigurationCommand(projectId, configKey, values);
        var result = await _mediator.Send(command);
        return result.IsSuccess ? Ok(result.Data) : BadRequest(result.ErrorMessage);
    }
}
