namespace WorknestV2.ApiService.Shared.Data.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WorknestV2.ApiService.Shared.Entities;

/// <summary>
/// EF Core configuration for Ticket entity
/// </summary>
public class TicketEntityConfiguration : IEntityTypeConfiguration<Ticket>
{
    public void Configure(EntityTypeBuilder<Ticket> builder)
    {
        builder.HasKey(t => t.Id);

        builder.Property(t => t.Title)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(t => t.Description)
            .HasMaxLength(4000);

        builder.Property(t => t.SprintId)
            .IsRequired();

        builder.Property(t => t.ProjectId)
            .IsRequired();

        builder.Property(t => t.OwnerId)
            .IsRequired();

        builder.Property(t => t.ReporterId)
            .IsRequired();

        builder.Property(t => t.StatusKey)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(t => t.PriorityKey)
            .HasMaxLength(100);

        builder.Property(t => t.SeverityKey)
            .HasMaxLength(100);

        builder.Property(t => t.EnvironmentKey)
            .HasMaxLength(100);

        builder.Property(t => t.AcceptanceCriteriaJson)
            .HasMaxLength(4000);

        builder.Property(t => t.BusinessBenefit)
            .HasMaxLength(2000);

        builder.Property(t => t.RowVersion)
            .IsRowVersion();

        // Relationships
        builder.HasOne(t => t.Sprint)
            .WithMany(s => s.Tickets)
            .HasForeignKey(t => t.SprintId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(t => t.Project)
            .WithMany(p => p.Tickets)
            .HasForeignKey(t => t.ProjectId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(t => t.TicketType)
            .WithMany(tt => tt.Tickets)
            .HasForeignKey(t => t.TicketTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(t => t.Owner)
            .WithMany(u => u.OwnedTickets)
            .HasForeignKey(t => t.OwnerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(t => t.Assignee)
            .WithMany(u => u.AssignedTickets)
            .HasForeignKey(t => t.AssigneeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(t => t.Reporter)
            .WithMany(u => u.ReportedTickets)
            .HasForeignKey(t => t.ReporterId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(t => t.Developer)
            .WithMany()
            .HasForeignKey(t => t.DeveloperId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(t => t.Comments)
            .WithOne(c => c.Ticket)
            .HasForeignKey(c => c.TicketId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(t => t.AuditLogs)
            .WithOne(a => a.Ticket)
            .HasForeignKey(a => a.TicketId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(t => t.LinksFrom)
            .WithOne(l => l.SourceTicket)
            .HasForeignKey(l => l.SourceTicketId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(t => t.LinksTo)
            .WithOne(l => l.TargetTicket)
            .HasForeignKey(l => l.TargetTicketId)
            .OnDelete(DeleteBehavior.Cascade);

        // Indexes
        builder.HasIndex(t => t.SprintId);
        builder.HasIndex(t => t.ProjectId);
        builder.HasIndex(t => t.TicketTypeId);
        builder.HasIndex(t => t.OwnerId);
        builder.HasIndex(t => t.AssigneeId);
        builder.HasIndex(t => t.ReporterId);
        builder.HasIndex(t => t.StatusKey);
        builder.HasIndex(t => t.DeletedAt);
        builder.HasIndex(t => new { t.ProjectId, t.StatusKey });
        builder.HasIndex(t => new { t.ProjectId, t.Number }).IsUnique();
    }
}
