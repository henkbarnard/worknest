namespace WorknestV2.ApiService.Shared.Entities;

using Microsoft.AspNetCore.Identity;

/// <summary>
/// Extended ASP.NET Core Identity User with WorkNest-specific properties
/// </summary>
public class ApplicationUser : IdentityUser
{
    /// <summary>
    /// User's display name (Full Name)
    /// </summary>
    public string DisplayName { get; set; } = "";

    /// <summary>
    /// User's avatar URL
    /// </summary>
    public string? AvatarUrl { get; set; }

    /// <summary>
    /// When the user account was created
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// When the user account was last updated
    /// </summary>
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Soft delete: when the user was archived (null = not archived)
    /// </summary>
    public DateTime? DeletedAt { get; set; }

    /// <summary>
    /// Whether the user is archived
    /// </summary>
    public bool IsDeleted => DeletedAt.HasValue;

    // Navigation properties
    public ICollection<Ticket> OwnedTickets { get; set; } = [];
    public ICollection<Ticket> AssignedTickets { get; set; } = [];
    public ICollection<Ticket> ReportedTickets { get; set; } = [];
    public ICollection<ProjectMember> ProjectMemberships { get; set; } = [];
    public ICollection<TicketComment> Comments { get; set; } = [];
}
