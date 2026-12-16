namespace WorknestV2.Web.Dtos;

/// <summary>
/// Values for the backlog filter dropdowns, loaded from the API
/// </summary>
public class TicketFilterOptionsDto
{
    public List<SprintOptionDto> Sprints { get; set; } = new();
    public List<string> Statuses { get; set; } = new();
    public List<UserListItemDto> Users { get; set; } = new();
    public List<TicketTypeDto> Types { get; set; } = new();
}
