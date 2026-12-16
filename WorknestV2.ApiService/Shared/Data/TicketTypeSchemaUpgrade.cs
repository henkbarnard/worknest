namespace WorknestV2.ApiService.Shared.Data;

using Microsoft.EntityFrameworkCore;

/// <summary>
/// Brings a database created by the old EnsureCreated startup, before ticket types existed,
/// up to the InitialCreate migration: creates the TicketTypes table, inserts any missing
/// built-in types from <see cref="TicketTypeSeed"/>, and adds Tickets.TicketTypeId with its
/// foreign key. Existing tickets get the Task type. Only <see cref="LegacyDatabaseBaseline"/>
/// calls this; new schema changes go in migrations. Every step is idempotent.
/// </summary>
public static class TicketTypeSchemaUpgrade
{
    /// <summary>
    /// Applies the upgrade. Call before <see cref="TicketKeySchemaUpgrade"/>.
    /// </summary>
    public static async Task ApplyAsync(ApplicationDbContext dbContext)
    {
        await dbContext.Database.ExecuteSqlRawAsync("""
            IF OBJECT_ID('dbo.TicketTypes', 'U') IS NULL
            BEGIN
                CREATE TABLE dbo.TicketTypes (
                    Id int NOT NULL CONSTRAINT PK_TicketTypes PRIMARY KEY,
                    Name nvarchar(50) NOT NULL,
                    Icon nvarchar(50) NOT NULL,
                    Color nvarchar(20) NOT NULL,
                    SortOrder int NOT NULL
                );
                CREATE UNIQUE INDEX IX_TicketTypes_Name ON dbo.TicketTypes (Name);
            END
            """);

        foreach (var type in TicketTypeSeed.All)
        {
            await dbContext.Database.ExecuteSqlInterpolatedAsync($"""
                IF NOT EXISTS (SELECT 1 FROM dbo.TicketTypes WHERE Id = {type.Id})
                    INSERT INTO dbo.TicketTypes (Id, Name, Icon, Color, SortOrder)
                    VALUES ({type.Id}, {type.Name}, {type.Icon}, {type.Color}, {type.SortOrder});
                """);
        }

        // The default fills existing rows with Task; new rows always get an explicit type.
        await dbContext.Database.ExecuteSqlRawAsync($"""
            IF COL_LENGTH('dbo.Tickets', 'TicketTypeId') IS NULL
                ALTER TABLE dbo.Tickets ADD TicketTypeId int NOT NULL
                    CONSTRAINT DF_Tickets_TicketTypeId DEFAULT {TicketTypeSeed.TaskId};
            """);

        await dbContext.Database.ExecuteSqlRawAsync("""
            IF OBJECT_ID('dbo.FK_Tickets_TicketTypes_TicketTypeId', 'F') IS NULL
                ALTER TABLE dbo.Tickets ADD CONSTRAINT FK_Tickets_TicketTypes_TicketTypeId
                    FOREIGN KEY (TicketTypeId) REFERENCES dbo.TicketTypes (Id);
            """);

        await dbContext.Database.ExecuteSqlRawAsync("""
            IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Tickets_TicketTypeId' AND object_id = OBJECT_ID('dbo.Tickets'))
                CREATE INDEX IX_Tickets_TicketTypeId ON dbo.Tickets (TicketTypeId);
            """);

        // The default was only needed to fill existing rows; a migrated database has none.
        await dbContext.Database.ExecuteSqlRawAsync("""
            IF OBJECT_ID('dbo.DF_Tickets_TicketTypeId', 'D') IS NOT NULL
                ALTER TABLE dbo.Tickets DROP CONSTRAINT DF_Tickets_TicketTypeId;
            """);
    }
}
