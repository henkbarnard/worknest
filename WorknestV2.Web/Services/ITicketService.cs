using System.Net.Http.Json;
using WorknestV2.Web.Dtos;

namespace WorknestV2.Web.Services;

/// <summary>
/// Service for managing ticket operations via API calls
/// </summary>
public interface ITicketService
{
    Task<Result<TicketDto>> GetTicketAsync(int id);
    Task<Result<PaginatedResultDto<TicketListItemDto>>> ListTicketsAsync(TicketListRequest request);
    Task<Result<TicketFilterOptionsDto>> GetFilterOptionsAsync();
    Task<Result<TicketDto>> CreateTicketAsync(CreateTicketDto dto);
    Task<Result<TicketDto>> UpdateTicketAsync(int id, UpdateTicketDto dto);
    Task<Result> DeleteTicketAsync(int id);
    Task<Result<TicketBoardDto>> GetSprintBoardAsync(int sprintId);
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

    public async Task<Result<PaginatedResultDto<TicketListItemDto>>> ListTicketsAsync(TicketListRequest request)
    {
        try
        {
            var parameters = new List<string>
            {
                $"pageNumber={request.PageNumber}",
                $"pageSize={request.PageSize}"
            };

            if (request.SprintId is { } sprintId)
            {
                parameters.Add($"sprintId={sprintId}");
            }

            if (!string.IsNullOrEmpty(request.StatusKey))
            {
                parameters.Add($"statusKey={Uri.EscapeDataString(request.StatusKey)}");
            }

            if (!string.IsNullOrEmpty(request.AssigneeId))
            {
                parameters.Add($"assigneeId={Uri.EscapeDataString(request.AssigneeId)}");
            }

            if (request.TicketTypeId is { } typeId)
            {
                parameters.Add($"ticketTypeId={typeId}");
            }

            if (!string.IsNullOrEmpty(request.SortBy))
            {
                parameters.Add($"sortBy={Uri.EscapeDataString(request.SortBy)}");
            }

            if (!string.IsNullOrEmpty(request.SortDirection))
            {
                parameters.Add($"sortDirection={Uri.EscapeDataString(request.SortDirection)}");
            }

            var response = await _httpClient.GetAsync("/api/tickets?" + string.Join("&", parameters));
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

    public async Task<Result<TicketFilterOptionsDto>> GetFilterOptionsAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("/api/tickets/filter-options");
            if (response.IsSuccessStatusCode)
            {
                var options = await response.Content.ReadFromJsonAsync<TicketFilterOptionsDto>();
                return Result<TicketFilterOptionsDto>.Success(options ?? new TicketFilterOptionsDto());
            }

            return Result<TicketFilterOptionsDto>.Failure("Failed to retrieve filter options");
        }
        catch (Exception ex)
        {
            return Result<TicketFilterOptionsDto>.Failure($"Error: {ex.Message}");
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

    public async Task<Result<TicketBoardDto>> GetSprintBoardAsync(int sprintId)
    {
        try
        {
            var response = await _httpClient.GetAsync($"/api/tickets/board/sprint/{sprintId}");
            if (response.IsSuccessStatusCode)
            {
                var boardData = await response.Content.ReadFromJsonAsync<TicketBoardDto>();
                return Result<TicketBoardDto>.Success(boardData);
            }
            else
            {
                return Result<TicketBoardDto>.Failure("Failed to retrieve sprint board");
            }
        }
        catch (Exception ex)
        {
            return Result<TicketBoardDto>.Failure($"Error: {ex.Message}");
        }
    }
}
