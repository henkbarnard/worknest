namespace WorknestV2.ApiService.Features.Projects.Commands.CreateProject;

using MediatR;
using WorknestV2.ApiService.Features.Projects.Dto;
using WorknestV2.ApiService.Shared.Data;
using WorknestV2.ApiService.Shared.Entities;
using WorknestV2.ApiService.Shared.Results;

/// <summary>
/// Handler for CreateProjectCommand
/// </summary>
public class CreateProjectHandler : IRequestHandler<CreateProjectCommand, Result<ProjectDto>>
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<CreateProjectHandler> _logger;

    public CreateProjectHandler(ApplicationDbContext context, ILogger<CreateProjectHandler> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Result<ProjectDto>> Handle(CreateProjectCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var project = new Project
            {
                Name = request.Name,
                Description = request.Description,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Projects.Add(project);
            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Project {ProjectId} created successfully", project.Id);

            return Result<ProjectDto>.Success(MapToDto(project));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating project");
            return Result<ProjectDto>.Failure("An error occurred while creating the project");
        }
    }

    private static ProjectDto MapToDto(Project project)
    {
        return new ProjectDto(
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
    }
}
