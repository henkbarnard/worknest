namespace WorknestV2.ApiService.Features.Sprints.Commands.DeleteSprint;

using MediatR;
using WorknestV2.ApiService.Shared.Results;

/// <summary>
/// Command to soft-delete a Sprint
/// </summary>
public record DeleteSprintCommand(int SprintId) : IRequest<Result>;
