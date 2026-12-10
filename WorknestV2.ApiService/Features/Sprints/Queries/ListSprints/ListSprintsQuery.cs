namespace WorknestV2.ApiService.Features.Sprints.Queries.ListSprints;

/// <summary>
/// Query to list all Sprints for a Project
/// </summary>
public record ListSprintsQuery(
    int ProjectId,
    int PageNumber = 1,
    int PageSize = 20
);
