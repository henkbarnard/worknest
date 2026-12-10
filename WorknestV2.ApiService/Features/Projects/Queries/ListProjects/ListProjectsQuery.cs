namespace WorknestV2.ApiService.Features.Projects.Queries.ListProjects;

/// <summary>
/// Query to list all Projects
/// </summary>
public record ListProjectsQuery(
    int PageNumber = 1,
    int PageSize = 20
);
