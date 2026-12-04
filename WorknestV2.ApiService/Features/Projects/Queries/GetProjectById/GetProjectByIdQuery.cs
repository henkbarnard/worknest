namespace WorknestV2.ApiService.Features.Projects.Queries.GetProjectById;

using MediatR;
using WorknestV2.ApiService.Features.Projects.Dto;
using WorknestV2.ApiService.Shared.Results;

/// <summary>
/// Query to get a single Project by ID
/// </summary>
public record GetProjectByIdQuery(int ProjectId) : IRequest<Result<ProjectDto>>;
