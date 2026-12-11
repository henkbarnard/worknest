namespace WorknestV2.ApiService.Features.TicketTypes.Dto;

using WorknestV2.ApiService.Shared.Entities;

/// <summary>
/// Maps TicketType entities to DTOs.
/// </summary>
public static class TicketTypeMapper
{
    /// <summary>
    /// Returns the DTO for <paramref name="type"/>, or null when the type was not loaded.
    /// </summary>
    public static TicketTypeDto? ToDto(TicketType? type) =>
        type == null ? null : new TicketTypeDto(type.Id, type.Name, type.Icon, type.Color);
}
