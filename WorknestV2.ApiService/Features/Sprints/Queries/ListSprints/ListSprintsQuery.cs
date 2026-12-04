namespace WorknestV2.ApiService.Features.Sprints.Queries.ListSprints;

using MediatR;
using WorknestV2.ApiService.Features.Sprints.Dto;
using WorknestV2.ApiService.Shared.Results;

/// <summary>
/// Query to list all Sprints for a Project
/// </summary>
public record ListSprintsQuery(
    int ProjectId,
    int PageNumber = 1,
    int PageSize = 20
) : IRequest<Result<PaginatedResultDto<SprintDto>>>;
