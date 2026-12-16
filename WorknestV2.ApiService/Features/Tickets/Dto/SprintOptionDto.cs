namespace WorknestV2.ApiService.Features.Tickets.Dto;

/// <summary>
/// A sprint shown in a dropdown, labelled with its project code
/// </summary>
/// <param name="ProjectCode">Short project code, e.g. "ECOM"</param>
public record SprintOptionDto(
    int Id,
    string Name,
    int ProjectId,
    string ProjectCode
);
