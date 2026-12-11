namespace WorknestV2.ApiService.Shared.Data;

using Microsoft.EntityFrameworkCore;
using WorknestV2.ApiService.Shared.Projects;

/// <summary>
/// Brings a database created before ticket identifiers existed up to date.
/// The app creates its schema with EnsureCreated (no migrations), which never alters
/// existing tables, so this adds the Projects.Code and Tickets.Number columns, fills them
/// for existing rows and adds their unique indexes. Every step is idempotent and is a
/// no-op on a database that already has them.
/// </summary>
public static class TicketKeySchemaUpgrade
{
    /// <summary>
    /// Applies the upgrade. Call after EnsureCreated and before seeding.
    /// </summary>
    public static async Task ApplyAsync(ApplicationDbContext dbContext)
    {
        await dbContext.Database.ExecuteSqlRawAsync("""
            IF COL_LENGTH('dbo.Projects', 'Code') IS NULL
                ALTER TABLE dbo.Projects ADD Code nvarchar(10) NOT NULL CONSTRAINT DF_Projects_Code DEFAULT N'';
            """);

        await dbContext.Database.ExecuteSqlRawAsync("""
            IF COL_LENGTH('dbo.Tickets', 'Number') IS NULL
                ALTER TABLE dbo.Tickets ADD Number int NOT NULL CONSTRAINT DF_Tickets_Number DEFAULT 0;
            """);

        await BackfillProjectCodesAsync(dbContext);
        await BackfillTicketNumbersAsync(dbContext);

        await dbContext.Database.ExecuteSqlRawAsync("""
            IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Projects_Code' AND object_id = OBJECT_ID('dbo.Projects'))
                CREATE UNIQUE INDEX IX_Projects_Code ON dbo.Projects (Code);
            """);

        await dbContext.Database.ExecuteSqlRawAsync("""
            IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Tickets_ProjectId_Number' AND object_id = OBJECT_ID('dbo.Tickets'))
                CREATE UNIQUE INDEX IX_Tickets_ProjectId_Number ON dbo.Tickets (ProjectId, Number);
            """);
    }

    /// <summary>
    /// Gives every project without a code one derived from its name.
    /// </summary>
    private static async Task BackfillProjectCodesAsync(ApplicationDbContext dbContext)
    {
        var projects = await dbContext.Projects.OrderBy(p => p.Id).ToListAsync();
        var missing = projects.Where(p => string.IsNullOrEmpty(p.Code)).ToList();
        if (missing.Count == 0)
            return;

        var taken = projects
            .Where(p => !string.IsNullOrEmpty(p.Code))
            .Select(p => p.Code)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (var project in missing)
        {
            project.Code = ProjectCode.MakeUnique(ProjectCode.FromName(project.Name), taken);
            taken.Add(project.Code);
        }

        await dbContext.SaveChangesAsync();
    }

    /// <summary>
    /// Numbers every unnumbered ticket within its project, oldest first, after any
    /// numbers already in use.
    /// </summary>
    private static async Task BackfillTicketNumbersAsync(ApplicationDbContext dbContext)
    {
        var tickets = await dbContext.Tickets.ToListAsync();
        if (!tickets.Any(t => t.Number == 0))
            return;

        foreach (var projectTickets in tickets.GroupBy(t => t.ProjectId))
        {
            var next = projectTickets.Max(t => t.Number) + 1;
            foreach (var ticket in projectTickets
                .Where(t => t.Number == 0)
                .OrderBy(t => t.CreatedAt)
                .ThenBy(t => t.Id))
            {
                ticket.Number = next++;
            }
        }

        await dbContext.SaveChangesAsync();
    }
}
