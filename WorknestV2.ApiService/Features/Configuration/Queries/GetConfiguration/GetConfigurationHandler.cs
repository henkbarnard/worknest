namespace WorknestV2.ApiService.Features.Configuration.Queries.GetConfiguration;

using MediatR;
using Microsoft.EntityFrameworkCore;
using WorknestV2.ApiService.Features.Configuration.Dto;
using WorknestV2.ApiService.Shared.Data;
using WorknestV2.ApiService.Shared.Results;

/// <summary>
/// Handler for GetConfigurationQuery
/// </summary>
public class GetConfigurationHandler : IRequestHandler<GetConfigurationQuery, Result<ProjectConfigurationDto>>
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<GetConfigurationHandler> _logger;

    public GetConfigurationHandler(ApplicationDbContext context, ILogger<GetConfigurationHandler> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Result<ProjectConfigurationDto>> Handle(
        GetConfigurationQuery request,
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
                _logger.LogWarning("Configuration {ConfigKey} for project {ProjectId} not found", request.ConfigKey, request.ProjectId);
                return Result<ProjectConfigurationDto>.Failure("Configuration not found");
            }

            var values = config.GetValues();
            var dto = new ProjectConfigurationDto(
                Id: config.Id,
                ProjectId: config.ProjectId,
                ConfigKey: config.ConfigKey,
                Values: values
            );

            return Result<ProjectConfigurationDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting configuration {ConfigKey} for project {ProjectId}", request.ConfigKey, request.ProjectId);
            return Result<ProjectConfigurationDto>.Failure("An error occurred while retrieving configuration");
        }
    }
}
