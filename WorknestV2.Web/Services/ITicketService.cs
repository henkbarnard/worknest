using System.Net.Http.Json;
using WorknestV2.Web.Dtos;

namespace WorknestV2.Web.Services;

/// <summary>
/// Service for managing ticket operations via API calls
/// </summary>
public interface ITicketService
{
    Task<Result<TicketDto>> GetTicketAsync(int id);
    Task<Result<PaginatedResultDto<TicketListItemDto>>> ListTicketsAsync(string? filterStatus = null, int pageNumber = 1, int pageSize = 10);
    Task<Result<TicketDto>> CreateTicketAsync(CreateTicketDto dto);
    Task<Result<TicketDto>> UpdateTicketAsync(int id, UpdateTicketDto dto);
    Task<Result> DeleteTicketAsync(int id);
    Task<Result<Dictionary<string, List<SprintBoardTicketDto>>>> GetSprintBoardAsync(int sprintId);
}

/// <summary>
/// Implementation of ticket service using HttpClient
/// </summary>
public class TicketService : ITicketService
{
    private readonly HttpClient _httpClient;

    public TicketService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<Result<TicketDto>> GetTicketAsync(int id)
    {
        try
        {
            var response = await _httpClient.GetAsync($"/api/tickets/{id}");
            if (response.IsSuccessStatusCode)
            {
                var ticket = await response.Content.ReadFromJsonAsync<TicketDto>();
                return Result<TicketDto>.Success(ticket);
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return Result<TicketDto>.Failure("Ticket not found");
            }
            else
            {
                return Result<TicketDto>.Failure("Failed to retrieve ticket");
            }
        }
        catch (Exception ex)
        {
            return Result<TicketDto>.Failure($"Error: {ex.Message}");
        }
    }

    public async Task<Result<PaginatedResultDto<TicketListItemDto>>> ListTicketsAsync(string? filterStatus = null, int pageNumber = 1, int pageSize = 10)
    {
        try
        {
            var query = $"/api/tickets?pageNumber={pageNumber}&pageSize={pageSize}";
            if (!string.IsNullOrEmpty(filterStatus))
            {
                query += $"&status={Uri.EscapeDataString(filterStatus)}";
            }

            var response = await _httpClient.GetAsync(query);
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<PaginatedResultDto<TicketListItemDto>>();
                return Result<PaginatedResultDto<TicketListItemDto>>.Success(result);
            }
            else
            {
                return Result<PaginatedResultDto<TicketListItemDto>>.Failure("Failed to retrieve tickets");
            }
        }
        catch (Exception ex)
        {
            return Result<PaginatedResultDto<TicketListItemDto>>.Failure($"Error: {ex.Message}");
        }
    }

    public async Task<Result<TicketDto>> CreateTicketAsync(CreateTicketDto dto)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("/api/tickets", dto);
            if (response.IsSuccessStatusCode)
            {
                var ticket = await response.Content.ReadFromJsonAsync<TicketDto>();
                return Result<TicketDto>.Success(ticket);
            }
            else
            {
                var error = await response.Content.ReadAsStringAsync();
                return Result<TicketDto>.Failure($"Failed to create ticket: {error}");
            }
        }
        catch (Exception ex)
        {
            return Result<TicketDto>.Failure($"Error: {ex.Message}");
        }
    }

    public async Task<Result<TicketDto>> UpdateTicketAsync(int id, UpdateTicketDto dto)
    {
        try
        {
            var response = await _httpClient.PutAsJsonAsync($"/api/tickets/{id}", dto);
            if (response.IsSuccessStatusCode)
            {
                var ticket = await response.Content.ReadFromJsonAsync<TicketDto>();
                return Result<TicketDto>.Success(ticket);
            }
            else
            {
                var error = await response.Content.ReadAsStringAsync();
                return Result<TicketDto>.Failure($"Failed to update ticket: {error}");
            }
        }
        catch (Exception ex)
        {
            return Result<TicketDto>.Failure($"Error: {ex.Message}");
        }
    }

    public async Task<Result> DeleteTicketAsync(int id)
    {
        try
        {
            var response = await _httpClient.DeleteAsync($"/api/tickets/{id}");
            if (response.IsSuccessStatusCode)
            {
                return Result.Success();
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return Result.Failure("Ticket not found");
            }
            else
            {
                return Result.Failure("Failed to delete ticket");
            }
        }
        catch (Exception ex)
        {
            return Result.Failure($"Error: {ex.Message}");
        }
    }

    public async Task<Result<Dictionary<string, List<SprintBoardTicketDto>>>> GetSprintBoardAsync(int sprintId)
    {
        try
        {
            var response = await _httpClient.GetAsync($"/api/sprints/{sprintId}/board");
            if (response.IsSuccessStatusCode)
            {
                var boardData = await response.Content.ReadFromJsonAsync<Dictionary<string, List<SprintBoardTicketDto>>>();
                return Result<Dictionary<string, List<SprintBoardTicketDto>>>.Success(boardData);
            }
            else
            {
                return Result<Dictionary<string, List<SprintBoardTicketDto>>>.Failure("Failed to retrieve sprint board");
            }
        }
        catch (Exception ex)
        {
            return Result<Dictionary<string, List<SprintBoardTicketDto>>>.Failure($"Error: {ex.Message}");
        }
    }
}
