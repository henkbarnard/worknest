namespace WorknestV2.ApiService.Controllers;

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WorknestV2.ApiService.Shared.Data;

/// <summary>
/// Controller for user lookup endpoints
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public UsersController(ApplicationDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// List active users that can be assigned as project owners
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<UserListItemDto>>> ListUsers(CancellationToken cancellationToken)
    {
        var users = await _context.Users
            .Where(u => !u.DeletedAt.HasValue)
            .OrderBy(u => u.DisplayName)
            .Select(u => new UserListItemDto(u.Id, u.DisplayName, u.UserName))
            .ToListAsync(cancellationToken);

        return Ok(users);
    }
}

/// <summary>
/// User item returned by GET api/users
/// </summary>
public record UserListItemDto(string Id, string DisplayName, string? UserName);
