namespace WorknestV2.ApiService.Shared.Data;

using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WorknestV2.ApiService.Shared.Entities;
using WorknestV2.ApiService.Shared.Data.Configurations;

/// <summary>
/// Main database context for WorkNest application
/// Extends IdentityDbContext for ASP.NET Core Identity support
/// </summary>
public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) 
        : base(options)
    {
    }

    // DbSet properties for all entities
    public new DbSet<ApplicationUser> Users => Set<ApplicationUser>();
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<Sprint> Sprints => Set<Sprint>();
    public DbSet<Ticket> Tickets => Set<Ticket>();
    public DbSet<ProjectConfiguration> ProjectConfigurations => Set<ProjectConfiguration>();
    public DbSet<TicketComment> TicketComments => Set<TicketComment>();
    public DbSet<TicketAuditLog> TicketAuditLogs => Set<TicketAuditLog>();
    public DbSet<TicketLink> TicketLinks => Set<TicketLink>();
    public DbSet<ProjectMember> ProjectMembers => Set<ProjectMember>();
    public DbSet<TicketType> TicketTypes => Set<TicketType>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Apply all entity configurations
        modelBuilder.ApplyConfiguration(new ProjectEntityConfiguration());
        modelBuilder.ApplyConfiguration(new SprintEntityConfiguration());
        modelBuilder.ApplyConfiguration(new TicketEntityConfiguration());
        modelBuilder.ApplyConfiguration(new ProjectConfigurationEntityConfig());
        modelBuilder.ApplyConfiguration(new TicketCommentEntityConfiguration());
        modelBuilder.ApplyConfiguration(new TicketAuditLogEntityConfiguration());
        modelBuilder.ApplyConfiguration(new TicketLinkEntityConfiguration());
        modelBuilder.ApplyConfiguration(new ProjectMemberEntityConfiguration());
        modelBuilder.ApplyConfiguration(new TicketTypeEntityConfiguration());

        // Customize Identity tables if needed
        modelBuilder.Entity<ApplicationUser>().ToTable("AspNetUsers");
    }
}
