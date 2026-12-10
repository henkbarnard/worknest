using System.Net.Http.Json;
using WorknestV2.Web.Dtos;

namespace WorknestV2.Web.Services;

/// <summary>
/// Paginated response returned by GET api/projects
/// </summary>
public record PaginatedProjectsResponse(List<ProjectListItemDto> Items, int TotalCount, int PageNumber, int PageSize);

/// <summary>
/// Service for Project API operations
/// </summary>
public interface IProjectService
{
    Task<Result<ProjectDto>> GetProjectAsync(int id);
    Task<Result<IEnumerable<ProjectListItemDto>>> ListProjectsAsync();
    Task<Result<ProjectDto>> CreateProjectAsync(CreateProjectDto dto);
    Task<Result<ProjectDto>> UpdateProjectAsync(int id, UpdateProjectDto dto);
    Task<Result> DeleteProjectAsync(int id);
}

/// <summary>
/// Implementation of IProjectService using HttpClient
/// </summary>
public class ProjectService : IProjectService
{
    private readonly HttpClient _httpClient;

    public ProjectService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<Result<ProjectDto>> GetProjectAsync(int id)
    {
        try
        {
            var response = await _httpClient.GetAsync($"api/projects/{id}");
            if (response.IsSuccessStatusCode)
            {
                var project = await response.Content.ReadFromJsonAsync<ProjectDto>();
                return Result<ProjectDto>.Success(project);
            }

            var errorContent = await response.Content.ReadAsStringAsync();
            return Result<ProjectDto>.Failure($"Error: {response.StatusCode}");
        }
        catch (Exception ex)
        {
            return Result<ProjectDto>.Failure($"Exception: {ex.Message}");
        }
    }

    public async Task<Result<IEnumerable<ProjectListItemDto>>> ListProjectsAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("api/projects");
            if (response.IsSuccessStatusCode)
            {
                var page = await response.Content.ReadFromJsonAsync<PaginatedProjectsResponse>();
                return Result<IEnumerable<ProjectListItemDto>>.Success(page?.Items ?? []);
            }

            var errorContent = await response.Content.ReadAsStringAsync();
            return Result<IEnumerable<ProjectListItemDto>>.Failure($"Error: {response.StatusCode}");
        }
        catch (Exception ex)
        {
            return Result<IEnumerable<ProjectListItemDto>>.Failure($"Exception: {ex.Message}");
        }
    }

    public async Task<Result<ProjectDto>> CreateProjectAsync(CreateProjectDto dto)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("api/projects", dto);
            if (response.IsSuccessStatusCode)
            {
                var project = await response.Content.ReadFromJsonAsync<ProjectDto>();
                return Result<ProjectDto>.Success(project);
            }

            var errorContent = await response.Content.ReadAsStringAsync();
            return Result<ProjectDto>.Failure($"Error: {response.StatusCode}");
        }
        catch (Exception ex)
        {
            return Result<ProjectDto>.Failure($"Exception: {ex.Message}");
        }
    }

    public async Task<Result<ProjectDto>> UpdateProjectAsync(int id, UpdateProjectDto dto)
    {
        try
        {
            var response = await _httpClient.PutAsJsonAsync($"api/projects/{id}", dto);
            if (response.IsSuccessStatusCode)
            {
                var project = await response.Content.ReadFromJsonAsync<ProjectDto>();
                return Result<ProjectDto>.Success(project);
            }

            var errorContent = await response.Content.ReadAsStringAsync();
            return Result<ProjectDto>.Failure($"Error: {response.StatusCode}");
        }
        catch (Exception ex)
        {
            return Result<ProjectDto>.Failure($"Exception: {ex.Message}");
        }
    }

    public async Task<Result> DeleteProjectAsync(int id)
    {
        try
        {
            var response = await _httpClient.DeleteAsync($"api/projects/{id}");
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
