namespace WorknestV2.ApiService.Features.Projects.Queries.GetProjectById;

using MediatR;
using Microsoft.EntityFrameworkCore;
using WorknestV2.ApiService.Features.Projects.Dto;
using WorknestV2.ApiService.Shared.Data;
using WorknestV2.ApiService.Shared.Results;

/// <summary>
/// Handler for GetProjectByIdQuery
/// </summary>
public class GetProjectByIdHandler : IRequestHandler<GetProjectByIdQuery, Result<ProjectDto>>
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<GetProjectByIdHandler> _logger;

    public GetProjectByIdHandler(ApplicationDbContext context, ILogger<GetProjectByIdHandler> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Result<ProjectDto>> Handle(GetProjectByIdQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var project = await _context.Projects
                .FirstOrDefaultAsync(p => p.Id == request.ProjectId && !p.IsDeleted, cancellationToken);

            if (project == null)
            {
                _logger.LogWarning("Project {ProjectId} not found", request.ProjectId);
                return Result<ProjectDto>.Failure("Project not found");
            }

            var dto = new ProjectDto(
                Id: project.Id,
                Name: project.Name,
                Description: project.Description,
                OwnerDisplayName: "System",
                SprintCount: 0,
                TicketCount: 0,
                CreatedAt: project.CreatedAt,
                UpdatedAt: project.UpdatedAt,
                RowVersion: project.RowVersion
            );

            return Result<ProjectDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting project {ProjectId}", request.ProjectId);
            return Result<ProjectDto>.Failure("An error occurred while retrieving the project");
        }
    }
}
