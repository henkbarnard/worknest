namespace WorknestV2.ApiService.Features.Sprints.Commands.CreateSprint;

using MediatR;
using WorknestV2.ApiService.Features.Sprints.Dto;
using WorknestV2.ApiService.Shared.Results;

/// <summary>
/// Command to create a new Sprint
/// </summary>
public record CreateSprintCommand(
    string Name,
    string? Description,
    int ProjectId,
    int DurationInDays,
    DateTime StartDate
) : IRequest<Result<SprintDto>>;
