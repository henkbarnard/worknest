namespace WorknestV2.ApiService.Features.Sprints.Queries.GetSprintById;

using MediatR;
using WorknestV2.ApiService.Features.Sprints.Dto;
using WorknestV2.ApiService.Shared.Results;

/// <summary>
/// Query to get a single Sprint by ID with ticket count
/// </summary>
public record GetSprintByIdQuery(int SprintId) : IRequest<Result<SprintDto>>;
