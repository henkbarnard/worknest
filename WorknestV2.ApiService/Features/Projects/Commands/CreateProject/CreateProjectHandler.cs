namespace WorknestV2.ApiService.Features.Projects.Commands.CreateProject;

using Microsoft.EntityFrameworkCore;
using WorknestV2.ApiService.Features.Projects.Dto;
using WorknestV2.ApiService.Shared.Data;
using WorknestV2.ApiService.Shared.Entities;
using WorknestV2.ApiService.Shared.Projects;
using WorknestV2.ApiService.Shared.Results;

/// <summary>
/// Handler for CreateProjectCommand
/// </summary>
public class CreateProjectHandler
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
            if (string.IsNullOrWhiteSpace(request.OwnerId))
                return Result<ProjectDto>.Failure("Owner is required");

            var ownerExists = await _context.Users
                .AnyAsync(u => u.Id == request.OwnerId, cancellationToken);
            if (!ownerExists)
                return Result<ProjectDto>.Failure("Owner not found");

            string code;
            if (string.IsNullOrWhiteSpace(request.Code))
            {
                var takenCodes = await _context.Projects
                    .Select(p => p.Code)
                    .ToListAsync(cancellationToken);
                code = ProjectCode.MakeUnique(
                    ProjectCode.FromName(request.Name),
                    takenCodes.ToHashSet(StringComparer.OrdinalIgnoreCase));
            }
            else
            {
                code = ProjectCode.Normalize(request.Code);
                if (!ProjectCode.IsValid(code))
                    return Result<ProjectDto>.Failure(ProjectCode.FormatError);

                // Codes stay reserved by archived projects too, so their ticket identifiers stay unambiguous.
                if (await _context.Projects.AnyAsync(p => p.Code == code, cancellationToken))
                    return Result<ProjectDto>.Failure($"Project code '{code}' is already in use");
            }

            var project = new Project
            {
                Name = request.Name,
                Code = code,
                Description = request.Description,
                OwnerId = request.OwnerId!,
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
