namespace WorknestV2.ApiService.Features.Projects.Commands.DeleteProject;

using Microsoft.EntityFrameworkCore;
using WorknestV2.ApiService.Shared.Data;
using WorknestV2.ApiService.Shared.Results;

/// <summary>
/// Handler for DeleteProjectCommand. Soft-deletes (archives) the project by setting DeletedAt.
/// </summary>
public class DeleteProjectHandler
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<DeleteProjectHandler> _logger;

    public DeleteProjectHandler(ApplicationDbContext context, ILogger<DeleteProjectHandler> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Archives the project with the given id, if it exists and is not already deleted.
    /// </summary>
    public async Task<Result> Handle(DeleteProjectCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var project = await _context.Projects
                .FirstOrDefaultAsync(p => p.Id == request.ProjectId && !p.DeletedAt.HasValue, cancellationToken);

            if (project == null)
            {
                _logger.LogWarning("Project {ProjectId} not found", request.ProjectId);
                return Result.Failure("Project not found");
            }

            project.DeletedAt = DateTime.UtcNow;
            project.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Project {ProjectId} deleted (archived)", request.ProjectId);
            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting project {ProjectId}", request.ProjectId);
            return Result.Failure("An error occurred while deleting the project");
        }
    }
}
