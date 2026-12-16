using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using WorknestV2.ApiService.Features.Configuration.Commands.UpdateConfiguration;
using WorknestV2.ApiService.Features.Configuration.Queries.GetConfiguration;
using WorknestV2.ApiService.Features.Projects.Commands.CreateProject;
using WorknestV2.ApiService.Features.Projects.Commands.DeleteProject;
using WorknestV2.ApiService.Features.Projects.Commands.UpdateProject;
using WorknestV2.ApiService.Features.Projects.Queries.GetProjectById;
using WorknestV2.ApiService.Features.Projects.Queries.ListProjects;
using WorknestV2.ApiService.Features.Sprints.Commands.CreateSprint;
using WorknestV2.ApiService.Features.Sprints.Commands.DeleteSprint;
using WorknestV2.ApiService.Features.Sprints.Commands.UpdateSprint;
using WorknestV2.ApiService.Features.Sprints.Queries.GetSprintById;
using WorknestV2.ApiService.Features.Sprints.Queries.ListSprints;
using WorknestV2.ApiService.Features.Tickets.Commands.CreateTicket;
using WorknestV2.ApiService.Features.Tickets.Commands.DeleteTicket;
using WorknestV2.ApiService.Features.Tickets.Commands.UpdateTicket;
using WorknestV2.ApiService.Features.Tickets.Queries.GetSprintBoard;
using WorknestV2.ApiService.Features.Tickets.Queries.GetTicketFilterOptions;
using WorknestV2.ApiService.Features.Tickets.Queries.GetTicketById;
using WorknestV2.ApiService.Features.Tickets.Queries.ListTickets;
using WorknestV2.ApiService.Features.TicketTypes.Queries.ListTicketTypes;
using WorknestV2.ApiService.Shared.Data;
using WorknestV2.ApiService.Shared.Entities;

var builder = WebApplication.CreateBuilder(args);

// Add service defaults & Aspire client integrations.
builder.AddServiceDefaults();

// Add services to the container.
builder.Services.AddProblemDetails();

// Add OpenAPI/Swagger
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();

// Add database context
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") 
    ?? "Data Source=localhost\\SQLEXPRESS;Initial Catalog=Workspace;Integrated Security=SSPI;Encrypt=false;TrustServerCertificate=false;";
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// Add ASP.NET Core Identity
builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();


// Add logging
builder.Services.AddLogging();

// Add health checks
builder.Services.AddHealthChecks()
    .AddCheck("database", () =>
    {
        try
        {
            using var scope = builder.Services.BuildServiceProvider().CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            return context.Database.CanConnect() ? HealthCheckResult.Healthy() : HealthCheckResult.Unhealthy();
        }
        catch (Exception)
        {
            return HealthCheckResult.Unhealthy();
        }
    });

// Add feature handlers
builder.Services.AddScoped<CreateProjectHandler>();
builder.Services.AddScoped<UpdateProjectHandler>();
builder.Services.AddScoped<DeleteProjectHandler>();
builder.Services.AddScoped<GetProjectByIdHandler>();
builder.Services.AddScoped<ListProjectsHandler>();
builder.Services.AddScoped<CreateSprintHandler>();
builder.Services.AddScoped<UpdateSprintHandler>();
builder.Services.AddScoped<DeleteSprintHandler>();
builder.Services.AddScoped<GetSprintByIdHandler>();
builder.Services.AddScoped<ListSprintsHandler>();
builder.Services.AddScoped<CreateTicketHandler>();
builder.Services.AddScoped<UpdateTicketHandler>();
builder.Services.AddScoped<DeleteTicketHandler>();
builder.Services.AddScoped<GetTicketByIdHandler>();
builder.Services.AddScoped<ListTicketsHandler>();
builder.Services.AddScoped<GetTicketFilterOptionsHandler>();
builder.Services.AddScoped<GetSprintBoardHandler>();
builder.Services.AddScoped<ListTicketTypesHandler>();
builder.Services.AddScoped<GetConfigurationHandler>();
builder.Services.AddScoped<UpdateConfigurationHandler>();

// Add controllers
builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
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

app.MapDefaultEndpoints();

app.Run();

public partial class ApiEntryPoint { }
