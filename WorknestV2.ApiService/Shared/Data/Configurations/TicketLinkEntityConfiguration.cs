namespace WorknestV2.ApiService.Shared.Data.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WorknestV2.ApiService.Shared.Entities;

/// <summary>
/// EF Core configuration for TicketLink entity
/// </summary>
public class TicketLinkEntityConfiguration : IEntityTypeConfiguration<TicketLink>
{
    public void Configure(EntityTypeBuilder<TicketLink> builder)
    {
        builder.HasKey(l => l.Id);

        builder.Property(l => l.SourceTicketId)
            .IsRequired();

        builder.Property(l => l.TargetTicketId)
            .IsRequired();

        builder.Property(l => l.LinkType)
            .IsRequired()
            .HasMaxLength(100);

        // Relationships
        builder.HasOne(l => l.SourceTicket)
            .WithMany(t => t.LinksFrom)
            .HasForeignKey(l => l.SourceTicketId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(l => l.TargetTicket)
            .WithMany(t => t.LinksTo)
            .HasForeignKey(l => l.TargetTicketId)
            .OnDelete(DeleteBehavior.Restrict);

        // Indexes
        builder.HasIndex(l => l.SourceTicketId);
        builder.HasIndex(l => l.TargetTicketId);
        builder.HasIndex(l => new { l.SourceTicketId, l.TargetTicketId })
            .IsUnique();
    }
}
