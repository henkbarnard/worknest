namespace WorknestV2.ApiService.Shared.Data.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WorknestV2.ApiService.Shared.Entities;

/// <summary>
/// EF Core configuration for TicketAuditLog entity
/// </summary>
public class TicketAuditLogEntityConfiguration : IEntityTypeConfiguration<TicketAuditLog>
{
    public void Configure(EntityTypeBuilder<TicketAuditLog> builder)
    {
        builder.HasKey(a => a.Id);

        builder.Property(a => a.TicketId)
            .IsRequired();

        builder.Property(a => a.ChangedBy)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(a => a.PropertyName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(a => a.OldValue)
            .HasMaxLength(1000);

        builder.Property(a => a.NewValue)
            .HasMaxLength(1000);

        // Relationships
        builder.HasOne(a => a.Ticket)
            .WithMany(t => t.AuditLogs)
            .HasForeignKey(a => a.TicketId)
            .OnDelete(DeleteBehavior.Cascade);

        // Indexes
        builder.HasIndex(a => a.TicketId);
        builder.HasIndex(a => a.ChangedAt);
    }
}
