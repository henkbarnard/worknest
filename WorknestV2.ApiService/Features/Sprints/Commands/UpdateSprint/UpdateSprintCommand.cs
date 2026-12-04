namespace WorknestV2.ApiService.Features.Sprints.Commands.UpdateSprint;

using MediatR;
using WorknestV2.ApiService.Features.Sprints.Dto;
using WorknestV2.ApiService.Shared.Results;

/// <summary>
/// Command to update an existing Sprint
/// </summary>
public record UpdateSprintCommand(
    int Id,
    string? Name = null,
    string? Description = null,
    int? DurationInDays = null,
    DateTime? StartDate = null
) : IRequest<Result<SprintDto>>;
