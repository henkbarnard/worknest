namespace WorknestV2.Web.Dtos;

/// <summary>
/// Sprint data transfer object for displaying sprint details
/// </summary>
public class SprintDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public int ProjectId { get; set; }
    public int DurationDays { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string Status { get; set; }
    public int TicketCount { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public List<SprintBoardTicketDto> Tickets { get; set; } = new();
}
