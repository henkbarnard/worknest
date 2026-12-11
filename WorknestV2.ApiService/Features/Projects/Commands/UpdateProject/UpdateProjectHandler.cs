namespace WorknestV2.ApiService.Features.Projects.Commands.UpdateProject;

using Microsoft.EntityFrameworkCore;
using WorknestV2.ApiService.Features.Projects.Dto;
using WorknestV2.ApiService.Shared.Data;
using WorknestV2.ApiService.Shared.Projects;
using WorknestV2.ApiService.Shared.Results;

/// <summary>
/// Handler for UpdateProjectCommand
/// </summary>
public class UpdateProjectHandler
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<UpdateProjectHandler> _logger;

    public UpdateProjectHandler(ApplicationDbContext context, ILogger<UpdateProjectHandler> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Result<ProjectDto>> Handle(UpdateProjectCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var project = await _context.Projects
                .FirstOrDefaultAsync(p => p.Id == request.Id && !p.DeletedAt.HasValue, cancellationToken);

            if (project == null)
            {
                _logger.LogWarning("Project {ProjectId} not found", request.Id);
                return Result<ProjectDto>.Failure("Project not found");
            }

            if (!string.IsNullOrEmpty(request.Name))
                project.Name = request.Name;
            if (request.Description != null)
                project.Description = request.Description;

            if (!string.IsNullOrWhiteSpace(request.Code))
            {
                var code = ProjectCode.Normalize(request.Code);
                if (!ProjectCode.IsValid(code))
                    return Result<ProjectDto>.Failure(ProjectCode.FormatError);

                if (await _context.Projects.AnyAsync(p => p.Code == code && p.Id != project.Id, cancellationToken))
                    return Result<ProjectDto>.Failure($"Project code '{code}' is already in use");

                project.Code = code;
            }

            project.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Project {ProjectId} updated successfully", project.Id);

            return Result<ProjectDto>.Success(MapToDto(project));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating project {ProjectId}", request.Id);
            return Result<ProjectDto>.Failure("An error occurred while updating the project");
        }
    }

    private static ProjectDto MapToDto(Shared.Entities.Project project)
    {
        return new ProjectDto(
            Id: project.Id,
            Name: project.Name,
            Code: project.Code,
            Description: project.Description,
            OwnerDisplayName: "System",
            SprintCount: 0,
            TicketCount: 0,
            CreatedAt: project.CreatedAt,
            UpdatedAt: project.UpdatedAt,
            DeletedAt: project.DeletedAt,
            RowVersion: project.RowVersion
        );
    }
}
