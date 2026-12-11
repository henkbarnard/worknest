namespace WorknestV2.Web.Dtos;

/// <summary>
/// A single status lane on the sprint board
/// </summary>
public class TicketBoardLaneDto
{
    /// <summary>
    /// Status name shown as the lane header and stored on each ticket
    /// </summary>
    public string StatusKey { get; set; }
    public int Count { get; set; }
    public List<SprintBoardTicketDto> Tickets { get; set; } = new();
}
