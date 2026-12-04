namespace WorknestV2.ApiService.Shared.Data;

using Microsoft.AspNetCore.Identity;
using System.Text.Json;
using WorknestV2.ApiService.Shared.Entities;

/// <summary>
/// Helper class to seed initial data into the database
/// </summary>
public static class SeedData
{
    /// <summary>
    /// Initializes the database with sample data if it doesn't already exist
    /// </summary>
    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        // Ensure database is created
        await dbContext.Database.EnsureCreatedAsync();

        // Check if data already seeded
        if (dbContext.Projects.Any())
        {
            return;
        }

        // Create sample users
        var users = new List<ApplicationUser>
        {
            new ApplicationUser
            {
                Id = "user-1",
                UserName = "alice@worknest.com",
                Email = "alice@worknest.com",
                DisplayName = "Alice Johnson",
                EmailConfirmed = true,
                CreatedAt = DateTime.UtcNow
            },
            new ApplicationUser
            {
                Id = "user-2",
                UserName = "bob@worknest.com",
                Email = "bob@worknest.com",
                DisplayName = "Bob Smith",
                EmailConfirmed = true,
                CreatedAt = DateTime.UtcNow
            },
            new ApplicationUser
            {
                Id = "user-3",
                UserName = "carol@worknest.com",
                Email = "carol@worknest.com",
                DisplayName = "Carol Williams",
                EmailConfirmed = true,
                CreatedAt = DateTime.UtcNow
            }
        };

        foreach (var user in users)
        {
            if (await userManager.FindByIdAsync(user.Id) == null)
            {
                await userManager.CreateAsync(user, "Password123!");
            }
        }

        // Create sample projects
        var projects = new List<Project>
        {
            new Project
            {
                Name = "Website Redesign",
                Description = "Complete redesign of the company website with modern UI/UX",
                OwnerId = "user-1",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new Project
            {
                Name = "Mobile App Development",
                Description = "Development of native mobile applications for iOS and Android",
                OwnerId = "user-2",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new Project
            {
                Name = "API Modernization",
                Description = "Migrate legacy APIs to modern microservices architecture",
                OwnerId = "user-3",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            }
        };

        dbContext.Projects.AddRange(projects);
        await dbContext.SaveChangesAsync();

        // Create sample sprints
        var sprints = new List<Sprint>
        {
            // Website Redesign sprints
            new Sprint
            {
                Name = "Sprint 1 - Design Phase",
                Description = "Wireframes and design mockups",
                ProjectId = projects[0].Id,
                DurationDays = 14,
                StartDate = DateTime.UtcNow.AddDays(1),
                Status = SprintStatus.Active,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new Sprint
            {
                Name = "Sprint 2 - Frontend Development",
                Description = "HTML, CSS, and React components",
                ProjectId = projects[0].Id,
                DurationDays = 14,
                StartDate = DateTime.UtcNow.AddDays(15),
                Status = SprintStatus.Planned,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            // Mobile App sprints
            new Sprint
            {
                Name = "Sprint 1 - Core Features",
                Description = "Authentication and core app features",
                ProjectId = projects[1].Id,
                DurationDays = 21,
                StartDate = DateTime.UtcNow.AddDays(-7),
                Status = SprintStatus.Active,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            // API Modernization sprint
            new Sprint
            {
                Name = "Sprint 1 - Architecture Setup",
                Description = "Setup microservices infrastructure",
                ProjectId = projects[2].Id,
                DurationDays = 10,
                StartDate = DateTime.UtcNow.AddDays(5),
                Status = SprintStatus.Planned,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            }
        };

        dbContext.Sprints.AddRange(sprints);
        await dbContext.SaveChangesAsync();

        // Create sample tickets
        var tickets = new List<Ticket>
        {
            // Website Redesign - Sprint 1
            new Ticket
            {
                Title = "Create homepage wireframe",
                Description = "Design wireframes for the main landing page",
                SprintId = sprints[0].Id,
                ProjectId = projects[0].Id,
                OwnerId = "user-1",
                AssigneeId = "user-1",
                ReporterId = "user-1",
                PriorityKey = "High",
                StatusKey = "In Progress",
                StoryPoints = 5,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new Ticket
            {
                Title = "Design color scheme and typography",
                Description = "Define the color palette and font selection for the site",
                SprintId = sprints[0].Id,
                ProjectId = projects[0].Id,
                OwnerId = "user-2",
                AssigneeId = "user-2",
                ReporterId = "user-1",
                PriorityKey = "High",
                StatusKey = "To Do",
                StoryPoints = 3,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            // Website Redesign - Sprint 2
            new Ticket
            {
                Title = "Build responsive navigation component",
                Description = "Create a mobile-responsive navigation bar using React",
                SprintId = sprints[1].Id,
                ProjectId = projects[0].Id,
                OwnerId = "user-1",
                AssigneeId = null,
                ReporterId = "user-1",
                PriorityKey = "Medium",
                StatusKey = "To Do",
                StoryPoints = 8,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            // Mobile App - Sprint 1
            new Ticket
            {
                Title = "Implement user authentication",
                Description = "Add login/signup functionality using Firebase Auth",
                SprintId = sprints[2].Id,
                ProjectId = projects[1].Id,
                OwnerId = "user-2",
                AssigneeId = "user-2",
                ReporterId = "user-2",
                PriorityKey = "Critical",
                StatusKey = "In Progress",
                StoryPoints = 13,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new Ticket
            {
                Title = "Fix login screen UI glitch",
                Description = "Text overflow issue on small screens",
                SprintId = sprints[2].Id,
                ProjectId = projects[1].Id,
                OwnerId = "user-3",
                AssigneeId = "user-3",
                ReporterId = "user-2",
                PriorityKey = "Medium",
                StatusKey = "Done",
                StoryPoints = 2,
                CreatedAt = DateTime.UtcNow.AddDays(-3),
                UpdatedAt = DateTime.UtcNow
            },
            // API Modernization
            new Ticket
            {
                Title = "Set up Kubernetes cluster",
                Description = "Configure and deploy initial k8s cluster",
                SprintId = sprints[3].Id,
                ProjectId = projects[2].Id,
                OwnerId = "user-3",
                AssigneeId = "user-3",
                ReporterId = "user-3",
                PriorityKey = "Critical",
                StatusKey = "To Do",
                StoryPoints = 21,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new Ticket
            {
                Title = "Design service mesh architecture",
                Description = "Plan and document the microservices communication layer",
                SprintId = sprints[3].Id,
                ProjectId = projects[2].Id,
                OwnerId = "user-1",
                AssigneeId = null,
                ReporterId = "user-3",
                PriorityKey = "High",
                StatusKey = "To Do",
                StoryPoints = 8,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            }
        };

        dbContext.Tickets.AddRange(tickets);
        await dbContext.SaveChangesAsync();

        // Create sample configurations
        var configurations = new List<ProjectConfiguration>
        {
            new ProjectConfiguration
            {
                ProjectId = projects[0].Id,
                ConfigKey = "Statuses",
                Values = JsonSerializer.Serialize(new[] { "To Do", "In Progress", "In Review", "Done" }),
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new ProjectConfiguration
            {
                ProjectId = projects[0].Id,
                ConfigKey = "Priorities",
                Values = JsonSerializer.Serialize(new[] { "Critical", "High", "Medium", "Low" }),
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new ProjectConfiguration
            {
                ProjectId = projects[0].Id,
                ConfigKey = "StoryPointScale",
                Values = JsonSerializer.Serialize(new[] { "1", "2", "3", "5", "8", "13", "21" }),
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new ProjectConfiguration
            {
                ProjectId = projects[1].Id,
                ConfigKey = "Statuses",
                Values = JsonSerializer.Serialize(new[] { "To Do", "In Progress", "In Review", "Done" }),
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new ProjectConfiguration
            {
                ProjectId = projects[1].Id,
                ConfigKey = "Priorities",
                Values = JsonSerializer.Serialize(new[] { "Critical", "High", "Medium", "Low" }),
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new ProjectConfiguration
            {
                ProjectId = projects[2].Id,
                ConfigKey = "Statuses",
                Values = JsonSerializer.Serialize(new[] { "To Do", "In Progress", "In Review", "Done" }),
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            }
        };

        dbContext.ProjectConfigurations.AddRange(configurations);
        await dbContext.SaveChangesAsync();
    }
}
