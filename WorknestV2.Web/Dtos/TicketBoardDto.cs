namespace WorknestV2.Web.Dtos;

/// <summary>
/// Kanban board for a sprint, grouped into status lanes
/// </summary>
public class TicketBoardDto
{
    public int SprintId { get; set; }
    public string SprintName { get; set; }
    public List<TicketBoardLaneDto> Lanes { get; set; } = new();
}
