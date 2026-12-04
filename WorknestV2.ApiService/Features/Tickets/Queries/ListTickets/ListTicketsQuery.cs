namespace WorknestV2.ApiService.Features.Tickets.Queries.ListTickets;

using MediatR;
using WorknestV2.ApiService.Features.Tickets.Dto;
using WorknestV2.ApiService.Shared.Results;

/// <summary>
/// Query to list Tickets with pagination and filtering
/// </summary>
public record ListTicketsQuery(
    int PageNumber = 1,
    int PageSize = 20,
    int? SprintId = null,
    int? ProjectId = null,
    string? StatusKey = null,
    string? AssigneeId = null,
    string? OwnerId = null,
    string? SearchTerm = null
) : IRequest<Result<PaginatedResultDto<TicketListItemDto>>>;
