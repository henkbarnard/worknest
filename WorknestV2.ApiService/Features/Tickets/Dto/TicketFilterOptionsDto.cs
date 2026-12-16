namespace WorknestV2.ApiService.Features.Tickets.Dto;

using WorknestV2.ApiService.Features.TicketTypes.Dto;

/// <summary>
/// Values for the backlog filter dropdowns, all read from the database
/// </summary>
/// <param name="Sprints">Every active sprint across all projects</param>
/// <param name="Statuses">Status names configured for the projects, in configured order</param>
/// <param name="Users">Active users who can be assigned work</param>
/// <param name="Types">Ticket types in display order</param>
public record TicketFilterOptionsDto(
    List<SprintOptionDto> Sprints,
    List<string> Statuses,
    List<UserOptionDto> Users,
    List<TicketTypeDto> Types
);
