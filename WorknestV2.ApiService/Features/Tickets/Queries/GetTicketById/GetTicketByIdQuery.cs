namespace WorknestV2.ApiService.Features.Tickets.Queries.GetTicketById;

using MediatR;
using WorknestV2.ApiService.Features.Tickets.Dto;
using WorknestV2.ApiService.Shared.Results;

/// <summary>
/// Query to get a single Ticket by ID
/// </summary>
public record GetTicketByIdQuery(int TicketId) : IRequest<Result<TicketDto>>;
