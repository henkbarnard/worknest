namespace WorknestV2.ApiService.Shared.Data.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WorknestV2.ApiService.Shared.Entities;

/// <summary>
/// EF Core configuration for TicketType entity
/// </summary>
public class TicketTypeEntityConfiguration : IEntityTypeConfiguration<TicketType>
{
    public void Configure(EntityTypeBuilder<TicketType> builder)
    {
        builder.ToTable("TicketTypes");

        builder.HasKey(t => t.Id);

        // Fixed ids so code and seed data can refer to them (e.g. TicketTypeSeed.TaskId)
        builder.Property(t => t.Id)
            .ValueGeneratedNever();

        builder.Property(t => t.Name)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(t => t.Icon)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(t => t.Color)
            .IsRequired()
            .HasMaxLength(20);

        builder.HasIndex(t => t.Name).IsUnique();

        // Created by EnsureCreated on a new database
        builder.HasData(TicketTypeSeed.All.Select(t => new TicketType
        {
            Id = t.Id,
            Name = t.Name,
            Icon = t.Icon,
            Color = t.Color,
            SortOrder = t.SortOrder
        }));
    }
}
