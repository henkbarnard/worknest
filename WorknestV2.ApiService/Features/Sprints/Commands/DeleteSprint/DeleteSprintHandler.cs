namespace WorknestV2.ApiService.Features.Sprints.Commands.DeleteSprint;

using MediatR;
using Microsoft.EntityFrameworkCore;
using WorknestV2.ApiService.Shared.Data;
using WorknestV2.ApiService.Shared.Results;

/// <summary>
/// Handler for DeleteSprintCommand
/// </summary>
public class DeleteSprintHandler : IRequestHandler<DeleteSprintCommand, Result>
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<DeleteSprintHandler> _logger;

    public DeleteSprintHandler(ApplicationDbContext context, ILogger<DeleteSprintHandler> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Result> Handle(DeleteSprintCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var sprint = await _context.Sprints
                .FirstOrDefaultAsync(s => s.Id == request.SprintId && !s.IsDeleted, cancellationToken);

            if (sprint == null)
            {
                _logger.LogWarning("Sprint {SprintId} not found", request.SprintId);
                return Result.Failure("Sprint not found");
            }

            sprint.DeletedAt = DateTime.UtcNow;
            sprint.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Sprint {SprintId} deleted (archived)", request.SprintId);
            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting sprint {SprintId}", request.SprintId);
            return Result.Failure("An error occurred while deleting the sprint");
        }
    }
}
