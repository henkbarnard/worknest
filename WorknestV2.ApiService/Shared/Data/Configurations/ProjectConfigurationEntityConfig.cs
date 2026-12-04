namespace WorknestV2.ApiService.Shared.Data.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WorknestV2.ApiService.Shared.Entities;

/// <summary>
/// EF Core configuration for ProjectConfiguration entity
/// </summary>
public class ProjectConfigurationEntityConfig : IEntityTypeConfiguration<ProjectConfiguration>
{
    public void Configure(EntityTypeBuilder<ProjectConfiguration> builder)
    {
        builder.HasKey(c => c.Id);

        builder.Property(c => c.ProjectId)
            .IsRequired();

        builder.Property(c => c.ConfigKey)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(c => c.Values)
            .IsRequired()
            .HasMaxLength(2000);

        // Relationships
        builder.HasOne(c => c.Project)
            .WithMany(p => p.Configurations)
            .HasForeignKey(c => c.ProjectId)
            .OnDelete(DeleteBehavior.Cascade);

        // Indexes - unique constraint on (ProjectId, ConfigKey)
        builder.HasIndex(c => new { c.ProjectId, c.ConfigKey })
            .IsUnique();
    }
}
