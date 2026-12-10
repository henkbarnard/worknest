namespace WorknestV2.ApiService.Features.Tickets.Queries.GetSprintBoard;

/// <summary>
/// Query to get Kanban board view of a Sprint (tickets grouped by status)
/// </summary>
public record GetSprintBoardQuery(int SprintId);
