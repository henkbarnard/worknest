namespace WorknestV2.ApiService.Features.Tickets.Queries.GetSprintBoard;

using MediatR;
using WorknestV2.ApiService.Features.Tickets.Dto;
using WorknestV2.ApiService.Shared.Results;

/// <summary>
/// Query to get Kanban board view of a Sprint (tickets grouped by status)
/// </summary>
public record GetSprintBoardQuery(int SprintId) : IRequest<Result<TicketBoardDto>>;
