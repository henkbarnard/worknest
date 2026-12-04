namespace WorknestV2.ApiService.Features.Projects.Commands.CreateProject;

using MediatR;
using WorknestV2.ApiService.Features.Projects.Dto;
using WorknestV2.ApiService.Shared.Results;

/// <summary>
/// Command to create a new Project
/// </summary>
public record CreateProjectCommand(
    string Name,
    string? Description
) : IRequest<Result<ProjectDto>>;
