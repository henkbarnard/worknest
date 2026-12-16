namespace WorknestV2.ApiService.Shared.Data;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

/// <summary>
/// Creates <see cref="ApplicationDbContext"/> for the EF Core command-line tools
/// (<c>dotnet ef migrations add</c>, <c>dotnet ef database update</c>), so they don't
/// have to start the whole API host. Reads <c>DefaultConnection</c> from appsettings like
/// <c>Program.cs</c> does; pass <c>--connection</c> to the tools to target another database.
/// </summary>
public class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    /// <summary>
    /// The connection string used when none is configured.
    /// </summary>
    public const string DefaultConnectionString =
        "Data Source=localhost\\SQLEXPRESS;Initial Catalog=Workspace;Integrated Security=SSPI;Encrypt=false;TrustServerCertificate=false;";

    /// <summary>
    /// Builds a context for design-time use.
    /// </summary>
    public ApplicationDbContext CreateDbContext(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: true)
            .AddJsonFile("appsettings.Development.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? DefaultConnectionString;

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlServer(connectionString)
            .Options;

        return new ApplicationDbContext(options);
    }
}
