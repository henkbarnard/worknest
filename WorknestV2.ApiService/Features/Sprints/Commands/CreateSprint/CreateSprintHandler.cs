namespace WorknestV2.ApiService.Features.Sprints.Commands.CreateSprint;

using MediatR;
using Microsoft.EntityFrameworkCore;
using WorknestV2.ApiService.Features.Sprints.Dto;
using WorknestV2.ApiService.Shared.Data;
using WorknestV2.ApiService.Shared.Entities;
using WorknestV2.ApiService.Shared.Results;

/// <summary>
/// Handler for CreateSprintCommand
/// </summary>
public class CreateSprintHandler : IRequestHandler<CreateSprintCommand, Result<SprintDto>>
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<CreateSprintHandler> _logger;

    public CreateSprintHandler(ApplicationDbContext context, ILogger<CreateSprintHandler> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Result<SprintDto>> Handle(CreateSprintCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var project = await _context.Projects
                .FirstOrDefaultAsync(p => p.Id == request.ProjectId && !p.IsDeleted, cancellationToken);

            if (project == null)
            {
                _logger.LogWarning("Project {ProjectId} not found", request.ProjectId);
                return Result<SprintDto>.Failure("Project not found");
            }

            var sprint = new Sprint
            {
                Name = request.Name,
                Description = request.Description,
                ProjectId = request.ProjectId,
                DurationDays = request.DurationInDays,
                StartDate = request.StartDate,
                Status = SprintStatus.Planned,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Sprints.Add(sprint);
            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Sprint {SprintId} created successfully", sprint.Id);

            return Result<SprintDto>.Success(MapToDto(sprint));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating sprint");
            return Result<SprintDto>.Failure("An error occurred while creating the sprint");
        }
    }

    private static SprintDto MapToDto(Sprint sprint)
    {
        return new SprintDto(
            Id: sprint.Id,
            Name: sprint.Name,
            Description: sprint.Description,
            ProjectId: sprint.ProjectId,
            DurationDays: sprint.DurationDays,
            StartDate: sprint.StartDate,
            EndDate: sprint.EndDate,
            Status: sprint.Status.ToString(),
            TicketCount: 0,
            CreatedAt: sprint.CreatedAt,
            UpdatedAt: sprint.UpdatedAt,
            RowVersion: sprint.RowVersion
        );
    }
}
