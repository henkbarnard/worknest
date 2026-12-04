using System.Net.Http.Json;
using WorknestV2.Web.Dtos;

namespace WorknestV2.Web.Services;

/// <summary>
/// Service for Sprint API operations
/// </summary>
public interface ISprintService
{
    Task<Result<SprintDto>> GetSprintAsync(int id);
    Task<Result<PaginatedResultDto<SprintListItemDto>>> ListSprintsAsync(int projectId, int pageNumber = 1, int pageSize = 20);
    Task<Result<SprintDto>> CreateSprintAsync(CreateSprintDto dto);
    Task<Result<SprintDto>> UpdateSprintAsync(int id, UpdateSprintDto dto);
    Task<Result> DeleteSprintAsync(int id);
}

/// <summary>
/// Implementation of ISprintService using HttpClient
/// </summary>
public class SprintService : ISprintService
{
    private readonly HttpClient _httpClient;

    public SprintService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<Result<SprintDto>> GetSprintAsync(int id)
    {
        try
        {
            var response = await _httpClient.GetAsync($"api/sprints/{id}");
            if (response.IsSuccessStatusCode)
            {
                var sprint = await response.Content.ReadFromJsonAsync<SprintDto>();
                return Result<SprintDto>.Success(sprint);
            }

            var errorContent = await response.Content.ReadAsStringAsync();
            return Result<SprintDto>.Failure($"Error: {response.StatusCode}");
        }
        catch (Exception ex)
        {
            return Result<SprintDto>.Failure($"Exception: {ex.Message}");
        }
    }

    public async Task<Result<PaginatedResultDto<SprintListItemDto>>> ListSprintsAsync(int projectId, int pageNumber = 1, int pageSize = 20)
    {
        try
        {
            var response = await _httpClient.GetAsync($"api/sprints?projectId={projectId}&pageNumber={pageNumber}&pageSize={pageSize}");
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<PaginatedResultDto<SprintListItemDto>>();
                return Result<PaginatedResultDto<SprintListItemDto>>.Success(result);
            }

            var errorContent = await response.Content.ReadAsStringAsync();
            return Result<PaginatedResultDto<SprintListItemDto>>.Failure($"Error: {response.StatusCode}");
        }
        catch (Exception ex)
        {
            return Result<PaginatedResultDto<SprintListItemDto>>.Failure($"Exception: {ex.Message}");
        }
    }

    public async Task<Result<SprintDto>> CreateSprintAsync(CreateSprintDto dto)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("api/sprints", dto);
            if (response.IsSuccessStatusCode)
            {
                var sprint = await response.Content.ReadFromJsonAsync<SprintDto>();
                return Result<SprintDto>.Success(sprint);
            }

            var errorContent = await response.Content.ReadAsStringAsync();
            return Result<SprintDto>.Failure($"Error: {response.StatusCode}");
        }
        catch (Exception ex)
        {
            return Result<SprintDto>.Failure($"Exception: {ex.Message}");
        }
    }

    public async Task<Result<SprintDto>> UpdateSprintAsync(int id, UpdateSprintDto dto)
    {
        try
        {
            var response = await _httpClient.PutAsJsonAsync($"api/sprints/{id}", dto);
            if (response.IsSuccessStatusCode)
            {
                var sprint = await response.Content.ReadFromJsonAsync<SprintDto>();
                return Result<SprintDto>.Success(sprint);
            }

            var errorContent = await response.Content.ReadAsStringAsync();
            return Result<SprintDto>.Failure($"Error: {response.StatusCode}");
        }
        catch (Exception ex)
        {
            return Result<SprintDto>.Failure($"Exception: {ex.Message}");
        }
    }

    public async Task<Result> DeleteSprintAsync(int id)
    {
        try
        {
            var response = await _httpClient.DeleteAsync($"api/sprints/{id}");
            if (response.IsSuccessStatusCode)
            {
                return Result.Success();
            }

            var errorContent = await response.Content.ReadAsStringAsync();
            return Result.Failure($"Error: {response.StatusCode}");
        }
        catch (Exception ex)
        {
            return Result.Failure($"Exception: {ex.Message}");
        }
    }
}
