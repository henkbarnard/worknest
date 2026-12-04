using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using MediatR;
using WorknestV2.ApiService.Shared.Data;
using WorknestV2.ApiService.Shared.Entities;

var builder = WebApplication.CreateBuilder(args);

// Add service defaults & Aspire client integrations.
builder.AddServiceDefaults();

// Add services to the container.
builder.Services.AddProblemDetails();

// Add OpenAPI/Swagger
builder.Services.AddOpenApi();

// Add database context
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") 
    ?? "Data Source=crlondevsql10;Initial Catalog=Workspace;Integrated Security=SSPI;Encrypt=false;TrustServerCertificate=false;";
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// Add ASP.NET Core Identity
builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();

// Add MediatR for CQRS pattern
builder.Services.AddMediatR(typeof(Program));

// Add logging
builder.Services.AddLogging();

// Add controllers
builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Initialize seed data
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        await SeedData.InitializeAsync(services);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred seeding the database");
    }
}

// Map controllers
app.MapControllers();

// Default health check endpoint
app.MapGet("/", () => "API service is running. Use /api/* endpoints for data.");

app.MapDefaultEndpoints();

app.Run();
