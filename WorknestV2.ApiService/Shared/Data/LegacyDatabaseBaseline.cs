namespace WorknestV2.ApiService.Shared.Data;

using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using WorknestV2.ApiService.Shared.Data.Migrations;

/// <summary>
/// Moves a database that was created by the old <c>EnsureCreated</c> startup (before the app
/// used migrations) onto migrations. Such a database already has every table but no record
/// of the InitialCreate migration, so applying migrations would fail with "There is already
/// an object named 'AspNetUsers' in the database". This brings its schema up to the
/// InitialCreate shape with the old idempotent upgraders and then records InitialCreate as
/// applied, so <c>Migrate</c> only runs the migrations that come after it.
/// Does nothing for a new, empty database or one that is already on migrations.
/// </summary>
public static class LegacyDatabaseBaseline
{
    /// <summary>
    /// The id of the migration that a legacy database is marked as already having.
    /// </summary>
    public static readonly string InitialMigrationId =
        typeof(InitialCreate).GetCustomAttribute<MigrationAttribute>()!.Id;

    /// <summary>
    /// Baselines the database if it was created without migrations. Call before
    /// <c>Database.MigrateAsync()</c>.
    /// </summary>
    /// <returns>True when the database was baselined.</returns>
    public static async Task<bool> ApplyAsync(ApplicationDbContext dbContext)
    {
        if (!await dbContext.Database.CanConnectAsync())
            return false;

        var applied = await dbContext.Database.GetAppliedMigrationsAsync();
        if (applied.Contains(InitialMigrationId))
            return false;

        var hasLegacySchema = await dbContext.Database
            .SqlQueryRaw<int>("SELECT CASE WHEN OBJECT_ID(N'dbo.AspNetUsers', N'U') IS NULL THEN 0 ELSE 1 END AS [Value]")
            .SingleAsync() == 1;
        if (!hasLegacySchema)
            return false;

        // Order matters: TicketKeySchemaUpgrade needs the TicketTypeId column to exist.
        await TicketTypeSchemaUpgrade.ApplyAsync(dbContext);
        await TicketKeySchemaUpgrade.ApplyAsync(dbContext);

        var historyRepository = dbContext.GetService<IHistoryRepository>();
        await dbContext.Database.ExecuteSqlRawAsync(historyRepository.GetCreateIfNotExistsScript());
        await dbContext.Database.ExecuteSqlRawAsync(historyRepository.GetInsertScript(
            new HistoryRow(InitialMigrationId, ProductInfo.GetVersion())));

        return true;
    }
}
