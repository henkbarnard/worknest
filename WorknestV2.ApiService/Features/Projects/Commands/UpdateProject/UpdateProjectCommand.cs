namespace WorknestV2.ApiService.Features.Projects.Commands.UpdateProject;

using MediatR;
using WorknestV2.ApiService.Features.Projects.Dto;
using WorknestV2.ApiService.Shared.Results;

/// <summary>
/// Command to update an existing Project
/// </summary>
public record UpdateProjectCommand(
    int Id,
    string? Name = null,
    string? Description = null
) : IRequest<Result<ProjectDto>>;
