namespace WorknestV2.ApiService.Features.Tickets.Commands.UpdateTicket;

using MediatR;
using WorknestV2.ApiService.Features.Tickets.Dto;
using WorknestV2.ApiService.Shared.Results;

/// <summary>
/// Command to update an existing Ticket
/// </summary>
public record UpdateTicketCommand(
    int Id,
    string? Title = null,
    string? Description = null,
    string? AssigneeId = null,
    string? DeveloperId = null,
    int? StoryPoints = null,
    string? StatusKey = null,
    string? PriorityKey = null,
    string? SeverityKey = null,
    string? EnvironmentKey = null,
    string[]? AcceptanceCriteria = null,
    string? BusinessBenefit = null,
    DateTime? ReleaseDate = null,
    byte[]? RowVersion = null
) : IRequest<Result<TicketDto>>;
