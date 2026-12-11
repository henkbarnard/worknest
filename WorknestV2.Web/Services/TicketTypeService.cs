using System.Net.Http.Json;
using WorknestV2.Web.Dtos;

namespace WorknestV2.Web.Services;

/// <summary>
/// Implementation of ITicketTypeService using HttpClient
/// </summary>
public class TicketTypeService : ITicketTypeService
{
    private readonly HttpClient _httpClient;

    public TicketTypeService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<Result<IEnumerable<TicketTypeDto>>> ListTicketTypesAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("api/ticket-types");
            if (response.IsSuccessStatusCode)
            {
                var types = await response.Content.ReadFromJsonAsync<List<TicketTypeDto>>();
                return Result<IEnumerable<TicketTypeDto>>.Success(types ?? []);
            }

            return Result<IEnumerable<TicketTypeDto>>.Failure($"Error: {response.StatusCode}");
        }
        catch (Exception ex)
        {
            return Result<IEnumerable<TicketTypeDto>>.Failure($"Exception: {ex.Message}");
        }
    }
}
