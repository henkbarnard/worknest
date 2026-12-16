namespace WorknestV2.ApiService.Shared.Data;

using Microsoft.EntityFrameworkCore;
using WorknestV2.ApiService.Shared.Projects;

/// <summary>
/// Brings a database created by the old EnsureCreated startup, before ticket identifiers
/// existed, up to the InitialCreate migration: adds the Projects.Code and Tickets.Number
/// columns, fills them for existing rows and adds their unique indexes. Only
/// <see cref="LegacyDatabaseBaseline"/> calls this; new schema changes go in migrations.
/// Every step is idempotent and is a no-op on a database that already has them.
/// </summary>
public static class TicketKeySchemaUpgrade
{
    /// <summary>
    /// Applies the upgrade. Call after <see cref="TicketTypeSchemaUpgrade"/>.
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
        await DropDefaultsAsync(dbContext);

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
    /// Gives every project without a code one derived from its name. Reads and writes
    /// with plain SQL rather than through the entity model, so it keeps working after
    /// later migrations add columns that this older schema does not have yet.
    /// </summary>
    private static async Task BackfillProjectCodesAsync(ApplicationDbContext dbContext)
    {
        var projects = new List<(int Id, string Name, string Code)>();
        var connection = dbContext.Database.GetDbConnection();
        await dbContext.Database.OpenConnectionAsync();
        try
        {
            await using var command = connection.CreateCommand();
            command.CommandText = "SELECT Id, Name, Code FROM dbo.Projects ORDER BY Id";
            await using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                projects.Add((reader.GetInt32(0), reader.GetString(1), reader.GetString(2)));
            }
        }
        finally
        {
            await dbContext.Database.CloseConnectionAsync();
        }

        var missing = projects.Where(p => string.IsNullOrEmpty(p.Code)).ToList();
        if (missing.Count == 0)
            return;

        var taken = projects
            .Where(p => !string.IsNullOrEmpty(p.Code))
            .Select(p => p.Code)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (var project in missing)
        {
            var code = ProjectCode.MakeUnique(ProjectCode.FromName(project.Name), taken);
            taken.Add(code);
            await dbContext.Database.ExecuteSqlInterpolatedAsync(
                $"UPDATE dbo.Projects SET Code = {code} WHERE Id = {project.Id}");
        }
    }

    /// <summary>
    /// Numbers every unnumbered ticket within its project, oldest first, after any
    /// numbers already in use. Plain SQL for the same reason as the project codes.
    /// </summary>
    private static Task BackfillTicketNumbersAsync(ApplicationDbContext dbContext) =>
        dbContext.Database.ExecuteSqlRawAsync("""
            UPDATE t
            SET Number = x.NewNumber
            FROM dbo.Tickets t
            JOIN (
                SELECT u.Id,
                       ISNULL((SELECT MAX(n.Number) FROM dbo.Tickets n WHERE n.ProjectId = u.ProjectId), 0)
                           + ROW_NUMBER() OVER (PARTITION BY u.ProjectId ORDER BY u.CreatedAt, u.Id) AS NewNumber
                FROM dbo.Tickets u
                WHERE u.Number = 0
            ) x ON x.Id = t.Id;
            """);

    /// <summary>
    /// Drops the temporary column defaults added above, so the table matches one
    /// created by the InitialCreate migration.
    /// </summary>
    private static Task DropDefaultsAsync(ApplicationDbContext dbContext) =>
        dbContext.Database.ExecuteSqlRawAsync("""
            IF OBJECT_ID('dbo.DF_Projects_Code', 'D') IS NOT NULL
                ALTER TABLE dbo.Projects DROP CONSTRAINT DF_Projects_Code;
            IF OBJECT_ID('dbo.DF_Tickets_Number', 'D') IS NOT NULL
                ALTER TABLE dbo.Tickets DROP CONSTRAINT DF_Tickets_Number;
            """);
}
