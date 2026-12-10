using System.Net.Http.Json;
using WorknestV2.Web.Dtos;

namespace WorknestV2.Web.Services;

/// <summary>
/// Service for User API operations
/// </summary>
public interface IUserService
{
    Task<Result<IEnumerable<UserListItemDto>>> ListUsersAsync();
}

/// <summary>
/// Implementation of IUserService using HttpClient
/// </summary>
public class UserService : IUserService
{
    private readonly HttpClient _httpClient;

    public UserService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<Result<IEnumerable<UserListItemDto>>> ListUsersAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("api/users");
            if (response.IsSuccessStatusCode)
            {
                var users = await response.Content.ReadFromJsonAsync<List<UserListItemDto>>();
                return Result<IEnumerable<UserListItemDto>>.Success(users ?? []);
            }

            return Result<IEnumerable<UserListItemDto>>.Failure($"Error: {response.StatusCode}");
        }
        catch (Exception ex)
        {
            return Result<IEnumerable<UserListItemDto>>.Failure($"Exception: {ex.Message}");
        }
    }
}
