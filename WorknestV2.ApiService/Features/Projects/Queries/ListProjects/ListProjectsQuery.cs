namespace WorknestV2.ApiService.Features.Projects.Queries.ListProjects;

using MediatR;
using WorknestV2.ApiService.Features.Projects.Dto;
using WorknestV2.ApiService.Shared.Results;

/// <summary>
/// Query to list all Projects
/// </summary>
public record ListProjectsQuery(
    int PageNumber = 1,
    int PageSize = 20
) : IRequest<Result<PaginatedResultDto<ProjectDto>>>;
