namespace WorknestV2.ApiService.Features.Configuration.Commands.UpdateConfiguration;

using MediatR;
using Microsoft.EntityFrameworkCore;
using WorknestV2.ApiService.Features.Configuration.Dto;
using WorknestV2.ApiService.Shared.Data;
using WorknestV2.ApiService.Shared.Entities;
using WorknestV2.ApiService.Shared.Results;

/// <summary>
/// Handler for UpdateConfigurationCommand
/// </summary>
public class UpdateConfigurationHandler : IRequestHandler<UpdateConfigurationCommand, Result<ProjectConfigurationDto>>
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<UpdateConfigurationHandler> _logger;

    public UpdateConfigurationHandler(ApplicationDbContext context, ILogger<UpdateConfigurationHandler> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Result<ProjectConfigurationDto>> Handle(
        UpdateConfigurationCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            var config = await _context.ProjectConfigurations
                .FirstOrDefaultAsync(c =>
                    c.ProjectId == request.ProjectId &&
                    c.ConfigKey == request.ConfigKey,
                cancellationToken);

            if (config == null)
            {
                config = new ProjectConfiguration
                {
                    ProjectId = request.ProjectId,
                    ConfigKey = request.ConfigKey,
                    Values = "[\"" + string.Join("\",\"", request.Values) + "\"]"
                };
                _context.ProjectConfigurations.Add(config);
            }
            else
            {
                config.Values = "[\"" + string.Join("\",\"", request.Values) + "\"]";
            }

            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Configuration {ConfigKey} for project {ProjectId} updated", request.ConfigKey, request.ProjectId);

            return Result<ProjectConfigurationDto>.Success(MapToDto(config));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating configuration {ConfigKey} for project {ProjectId}", request.ConfigKey, request.ProjectId);
            return Result<ProjectConfigurationDto>.Failure("An error occurred while updating configuration");
        }
    }

    private static ProjectConfigurationDto MapToDto(ProjectConfiguration config)
    {
        var values = config.GetValues();
        return new ProjectConfigurationDto(
            Id: config.Id,
            ProjectId: config.ProjectId,
            ConfigKey: config.ConfigKey,
            Values: values
        );
    }
}
