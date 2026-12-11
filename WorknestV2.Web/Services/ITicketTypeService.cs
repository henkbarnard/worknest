using WorknestV2.Web.Dtos;

namespace WorknestV2.Web.Services;

/// <summary>
/// Service for ticket type lookups via the API
/// </summary>
public interface ITicketTypeService
{
    /// <summary>
    /// Lists all ticket types in display order.
    /// </summary>
    Task<Result<IEnumerable<TicketTypeDto>>> ListTicketTypesAsync();
}
