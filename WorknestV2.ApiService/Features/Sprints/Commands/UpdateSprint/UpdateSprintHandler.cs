namespace WorknestV2.ApiService.Features.Sprints.Commands.UpdateSprint;

using MediatR;
using Microsoft.EntityFrameworkCore;
using WorknestV2.ApiService.Features.Sprints.Dto;
using WorknestV2.ApiService.Shared.Data;
using WorknestV2.ApiService.Shared.Results;

/// <summary>
/// Handler for UpdateSprintCommand
/// </summary>
public class UpdateSprintHandler : IRequestHandler<UpdateSprintCommand, Result<SprintDto>>
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<UpdateSprintHandler> _logger;

    public UpdateSprintHandler(ApplicationDbContext context, ILogger<UpdateSprintHandler> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Result<SprintDto>> Handle(UpdateSprintCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var sprint = await _context.Sprints
                .FirstOrDefaultAsync(s => s.Id == request.Id && !s.IsDeleted, cancellationToken);

            if (sprint == null)
            {
                _logger.LogWarning("Sprint {SprintId} not found", request.Id);
                return Result<SprintDto>.Failure("Sprint not found");
            }

            if (!string.IsNullOrEmpty(request.Name))
                sprint.Name = request.Name;
            if (request.Description != null)
                sprint.Description = request.Description;
            if (request.DurationInDays.HasValue)
                sprint.DurationDays = request.DurationInDays.Value;
            if (request.StartDate.HasValue)
                sprint.StartDate = request.StartDate.Value;

            sprint.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Sprint {SprintId} updated successfully", sprint.Id);

            return Result<SprintDto>.Success(MapToDto(sprint));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating sprint {SprintId}", request.Id);
            return Result<SprintDto>.Failure("An error occurred while updating the sprint");
        }
    }

    private static SprintDto MapToDto(Shared.Entities.Sprint sprint)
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
