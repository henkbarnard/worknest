namespace WorknestV2.ApiService.Shared.Data;

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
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

        await dbContext.Database.EnsureCreatedAsync();

        // Order matters: TicketKeySchemaUpgrade loads Ticket entities, which select the
        // TicketTypeId column, so that column must exist before it runs.
        await TicketTypeSchemaUpgrade.ApplyAsync(dbContext);
        await TicketKeySchemaUpgrade.ApplyAsync(dbContext);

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
            },
            new ApplicationUser
            {
                Id = "user-4",
                UserName = "david@worknest.com",
                Email = "david@worknest.com",
                DisplayName = "David Brown",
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

        // Create sample projects with realistic names
        var projects = new List<Project>
        {
            new Project
            {
                Name = "E-Commerce Platform",
                Code = "ECOM",
                Description = "Complete redesign of the online retail platform with modern UI/UX, payment integration, and mobile responsiveness",
                OwnerId = "user-1",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new Project
            {
                Name = "CRM System",
                Code = "CRM",
                Description = "Customer relationship management system for sales and support teams with pipeline management and reporting",
                OwnerId = "user-2",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new Project
            {
                Name = "Analytics Dashboard",
                Code = "ANLY",
                Description = "Real-time analytics and business intelligence platform with interactive visualizations and custom reports",
                OwnerId = "user-3",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            }
        };

        dbContext.Projects.AddRange(projects);
        await dbContext.SaveChangesAsync();

        // Create sample sprints - 2 per project
        var sprints = new List<Sprint>
        {
            // E-Commerce Platform sprints
            new Sprint
            {
                Name = "Sprint 1",
                Description = "Homepage and product catalog implementation",
                ProjectId = projects[0].Id,
                DurationDays = 14,
                StartDate = DateTime.UtcNow.AddDays(-7),
                Status = SprintStatus.Active,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new Sprint
            {
                Name = "Sprint 2",
                Description = "Checkout and payment processing",
                ProjectId = projects[0].Id,
                DurationDays = 14,
                StartDate = DateTime.UtcNow.AddDays(7),
                Status = SprintStatus.Planned,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            // CRM System sprints
            new Sprint
            {
                Name = "Sprint 1",
                Description = "Lead management and sales pipeline setup",
                ProjectId = projects[1].Id,
                DurationDays = 21,
                StartDate = DateTime.UtcNow.AddDays(-14),
                Status = SprintStatus.Active,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new Sprint
            {
                Name = "Sprint 2",
                Description = "Customer interaction history and email integration",
                ProjectId = projects[1].Id,
                DurationDays = 21,
                StartDate = DateTime.UtcNow.AddDays(7),
                Status = SprintStatus.Planned,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            // Analytics Dashboard sprints
            new Sprint
            {
                Name = "Sprint 1",
                Description = "Data warehouse connection and core metrics",
                ProjectId = projects[2].Id,
                DurationDays = 14,
                StartDate = DateTime.UtcNow.AddDays(1),
                Status = SprintStatus.Planned,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new Sprint
            {
                Name = "Sprint 2",
                Description = "Dashboard UI and custom report builder",
                ProjectId = projects[2].Id,
                DurationDays = 14,
                StartDate = DateTime.UtcNow.AddDays(15),
                Status = SprintStatus.Planned,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            }
        };

        dbContext.Sprints.AddRange(sprints);
        await dbContext.SaveChangesAsync();

        // Create comprehensive sample tickets (5-10 per sprint with various statuses)
        var tickets = new List<Ticket>
        {
            // E-Commerce Platform - Sprint 1
            new Ticket
            {
                Title = "Design homepage layout and hero section",
                Description = "Create responsive hero section with call-to-action buttons and featured product carousel",
                SprintId = sprints[0].Id,
                ProjectId = projects[0].Id,
                OwnerId = "user-1",
                AssigneeId = "user-1",
                ReporterId = "user-1",
                PriorityKey = "Critical",
                StatusKey = "Done",
                SeverityKey = null,
                StoryPoints = 5,
                BusinessBenefit = "First impression for customers drives conversion rates",
                AcceptanceCriteriaJson = JsonSerializer.Serialize(new[]
                {
                    new AcceptanceCriterion("Hero section displays brand message prominently"),
                    new AcceptanceCriterion("Call-to-action buttons are clickable and lead to products"),
                    new AcceptanceCriterion("Carousel rotates through featured products every 5 seconds")
                }),
                ReleaseDate = DateTime.UtcNow.AddMonths(1),
                CreatedAt = DateTime.UtcNow.AddDays(-7),
                UpdatedAt = DateTime.UtcNow
            },
            new Ticket
            {
                Title = "Implement product catalog filtering",
                Description = "Add filter and search functionality for product categories, price range, and ratings",
                SprintId = sprints[0].Id,
                ProjectId = projects[0].Id,
                OwnerId = "user-2",
                AssigneeId = "user-2",
                ReporterId = "user-1",
                PriorityKey = "High",
                StatusKey = "In Progress",
                SeverityKey = null,
                StoryPoints = 8,
                BusinessBenefit = "Customers can quickly find products they want to purchase",
                ReleaseDate = DateTime.UtcNow.AddMonths(1),
                CreatedAt = DateTime.UtcNow.AddDays(-6),
                UpdatedAt = DateTime.UtcNow
            },
            new Ticket
            {
                Title = "Create product detail page component",
                Description = "Build reusable product detail page with images, description, pricing, and reviews",
                SprintId = sprints[0].Id,
                ProjectId = projects[0].Id,
                OwnerId = "user-3",
                AssigneeId = "user-3",
                ReporterId = "user-1",
                PriorityKey = "Critical",
                StatusKey = "In Progress",
                SeverityKey = null,
                StoryPoints = 8,
                BusinessBenefit = "Complete product information helps customers make purchase decisions",
                ReleaseDate = DateTime.UtcNow.AddMonths(1),
                CreatedAt = DateTime.UtcNow.AddDays(-5),
                UpdatedAt = DateTime.UtcNow
            },
            new Ticket
            {
                Title = "Fix product image loading on mobile",
                Description = "Images are stretched on small screens. Need responsive image sizing",
                SprintId = sprints[0].Id,
                ProjectId = projects[0].Id,
                OwnerId = "user-2",
                AssigneeId = "user-4",
                ReporterId = "user-2",
                PriorityKey = "High",
                StatusKey = "To Do",
                SeverityKey = "Major",
                StoryPoints = 3,
                BusinessBenefit = "Better mobile experience improves customer satisfaction",
                ReleaseDate = DateTime.UtcNow.AddMonths(1),
                CreatedAt = DateTime.UtcNow.AddDays(-4),
                UpdatedAt = DateTime.UtcNow
            },
            new Ticket
            {
                Title = "Implement shopping cart persistence",
                Description = "Save cart contents to localStorage so users don't lose items on page refresh",
                SprintId = sprints[0].Id,
                ProjectId = projects[0].Id,
                OwnerId = "user-1",
                AssigneeId = null,
                ReporterId = "user-1",
                PriorityKey = "Medium",
                StatusKey = "To Do",
                SeverityKey = null,
                StoryPoints = 5,
                BusinessBenefit = "Reduces cart abandonment and improves user experience",
                ReleaseDate = DateTime.UtcNow.AddMonths(1),
                CreatedAt = DateTime.UtcNow.AddDays(-3),
                UpdatedAt = DateTime.UtcNow
            },
            new Ticket
            {
                Title = "Set up product recommendation algorithm",
                Description = "Implement basic recommendation engine based on viewed and purchased items",
                SprintId = sprints[0].Id,
                ProjectId = projects[0].Id,
                OwnerId = "user-3",
                AssigneeId = "user-3",
                ReporterId = "user-1",
                PriorityKey = "Medium",
                StatusKey = "To Do",
                SeverityKey = null,
                StoryPoints = 13,
                BusinessBenefit = "Increases average order value through cross-selling",
                ReleaseDate = DateTime.UtcNow.AddMonths(1),
                CreatedAt = DateTime.UtcNow.AddDays(-2),
                UpdatedAt = DateTime.UtcNow
            },
            new Ticket
            {
                Title = "Add product rating and review system",
                Description = "Allow customers to rate and leave reviews on products with moderation",
                SprintId = sprints[0].Id,
                ProjectId = projects[0].Id,
                OwnerId = "user-2",
                AssigneeId = null,
                ReporterId = "user-1",
                PriorityKey = "High",
                StatusKey = "To Do",
                SeverityKey = null,
                StoryPoints = 8,
                BusinessBenefit = "Social proof from reviews builds customer trust and increases conversions",
                ReleaseDate = DateTime.UtcNow.AddMonths(1),
                CreatedAt = DateTime.UtcNow.AddDays(-1),
                UpdatedAt = DateTime.UtcNow
            },

            // E-Commerce Platform - Sprint 2
            new Ticket
            {
                Title = "Design secure checkout flow",
                Description = "Create multi-step checkout with shipping and billing address forms",
                SprintId = sprints[1].Id,
                ProjectId = projects[0].Id,
                OwnerId = "user-1",
                AssigneeId = "user-1",
                ReporterId = "user-1",
                PriorityKey = "Critical",
                StatusKey = "To Do",
                SeverityKey = null,
                StoryPoints = 8,
                BusinessBenefit = "Clear checkout process reduces cart abandonment",
                ReleaseDate = DateTime.UtcNow.AddMonths(2),
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new Ticket
            {
                Title = "Integrate Stripe payment gateway",
                Description = "Add secure payment processing with Stripe, handle test and production keys",
                SprintId = sprints[1].Id,
                ProjectId = projects[0].Id,
                OwnerId = "user-2",
                AssigneeId = "user-2",
                ReporterId = "user-1",
                PriorityKey = "Critical",
                StatusKey = "To Do",
                SeverityKey = null,
                StoryPoints = 13,
                BusinessBenefit = "Enable customers to complete purchases and generate revenue",
                ReleaseDate = DateTime.UtcNow.AddMonths(2),
                CreatedAt = DateTime.UtcNow.AddDays(1),
                UpdatedAt = DateTime.UtcNow
            },
            new Ticket
            {
                Title = "Implement order confirmation email",
                Description = "Send transactional emails with order details to customers after purchase",
                SprintId = sprints[1].Id,
                ProjectId = projects[0].Id,
                OwnerId = "user-3",
                AssigneeId = null,
                ReporterId = "user-1",
                PriorityKey = "High",
                StatusKey = "To Do",
                SeverityKey = null,
                StoryPoints = 5,
                BusinessBenefit = "Professional order confirmation improves customer confidence",
                ReleaseDate = DateTime.UtcNow.AddMonths(2),
                CreatedAt = DateTime.UtcNow.AddDays(2),
                UpdatedAt = DateTime.UtcNow
            },

            // CRM System - Sprint 1
            new Ticket
            {
                Title = "Design sales pipeline dashboard",
                Description = "Create visual pipeline showing leads by stage with drag-and-drop status updates",
                SprintId = sprints[2].Id,
                ProjectId = projects[1].Id,
                OwnerId = "user-2",
                AssigneeId = "user-2",
                ReporterId = "user-2",
                PriorityKey = "Critical",
                StatusKey = "Done",
                SeverityKey = null,
                StoryPoints = 8,
                BusinessBenefit = "Sales team gets clear visibility into pipeline and forecast",
                ReleaseDate = DateTime.UtcNow.AddMonths(1),
                CreatedAt = DateTime.UtcNow.AddDays(-14),
                UpdatedAt = DateTime.UtcNow
            },
            new Ticket
            {
                Title = "Create lead capture form",
                Description = "Build web form for capturing leads with validation and integration",
                SprintId = sprints[2].Id,
                ProjectId = projects[1].Id,
                OwnerId = "user-3",
                AssigneeId = "user-3",
                ReporterId = "user-2",
                PriorityKey = "High",
                StatusKey = "In Progress",
                SeverityKey = null,
                StoryPoints = 5,
                BusinessBenefit = "Automate lead collection from website",
                ReleaseDate = DateTime.UtcNow.AddMonths(1),
                CreatedAt = DateTime.UtcNow.AddDays(-13),
                UpdatedAt = DateTime.UtcNow
            },
            new Ticket
            {
                Title = "Implement contact management",
                Description = "Store and manage customer contacts with interaction history",
                SprintId = sprints[2].Id,
                ProjectId = projects[1].Id,
                OwnerId = "user-1",
                AssigneeId = "user-1",
                ReporterId = "user-2",
                PriorityKey = "Critical",
                StatusKey = "In Progress",
                SeverityKey = null,
                StoryPoints = 8,
                BusinessBenefit = "Sales teams have complete customer context for better interactions",
                ReleaseDate = DateTime.UtcNow.AddMonths(1),
                CreatedAt = DateTime.UtcNow.AddDays(-12),
                UpdatedAt = DateTime.UtcNow
            },
            new Ticket
            {
                Title = "Fix contact search performance",
                Description = "Contact search is slow with 10k+ records. Add database indexing",
                SprintId = sprints[2].Id,
                ProjectId = projects[1].Id,
                OwnerId = "user-2",
                AssigneeId = "user-4",
                ReporterId = "user-3",
                PriorityKey = "High",
                StatusKey = "To Do",
                SeverityKey = "Major",
                StoryPoints = 5,
                BusinessBenefit = "Faster search improves productivity for sales teams",
                ReleaseDate = DateTime.UtcNow.AddMonths(1),
                CreatedAt = DateTime.UtcNow.AddDays(-11),
                UpdatedAt = DateTime.UtcNow
            },
            new Ticket
            {
                Title = "Add activity timeline to contacts",
                Description = "Show chronological log of all interactions with each contact",
                SprintId = sprints[2].Id,
                ProjectId = projects[1].Id,
                OwnerId = "user-3",
                AssigneeId = null,
                ReporterId = "user-2",
                PriorityKey = "Medium",
                StatusKey = "To Do",
                SeverityKey = null,
                StoryPoints = 5,
                BusinessBenefit = "Sales reps can see entire relationship history at a glance",
                ReleaseDate = DateTime.UtcNow.AddMonths(1),
                CreatedAt = DateTime.UtcNow.AddDays(-10),
                UpdatedAt = DateTime.UtcNow
            },
            new Ticket
            {
                Title = "Implement bulk import from CSV",
                Description = "Allow uploading customer data via CSV file with validation and mapping",
                SprintId = sprints[2].Id,
                ProjectId = projects[1].Id,
                OwnerId = "user-1",
                AssigneeId = "user-1",
                ReporterId = "user-2",
                PriorityKey = "Medium",
                StatusKey = "To Do",
                SeverityKey = null,
                StoryPoints = 8,
                BusinessBenefit = "Quick migration from legacy systems and data onboarding",
                ReleaseDate = DateTime.UtcNow.AddMonths(1),
                CreatedAt = DateTime.UtcNow.AddDays(-9),
                UpdatedAt = DateTime.UtcNow
            },

            // CRM System - Sprint 2
            new Ticket
            {
                Title = "Integrate email provider for outreach",
                Description = "Connect to Gmail/Outlook to send and track emails from CRM",
                SprintId = sprints[3].Id,
                ProjectId = projects[1].Id,
                OwnerId = "user-2",
                AssigneeId = "user-2",
                ReporterId = "user-2",
                PriorityKey = "High",
                StatusKey = "To Do",
                SeverityKey = null,
                StoryPoints = 13,
                BusinessBenefit = "Sales team stays in CRM for all communication",
                ReleaseDate = DateTime.UtcNow.AddMonths(2),
                CreatedAt = DateTime.UtcNow.AddDays(7),
                UpdatedAt = DateTime.UtcNow
            },
            new Ticket
            {
                Title = "Create sales forecasting reports",
                Description = "Generate revenue forecast reports based on pipeline and win rates",
                SprintId = sprints[3].Id,
                ProjectId = projects[1].Id,
                OwnerId = "user-3",
                AssigneeId = null,
                ReporterId = "user-2",
                PriorityKey = "High",
                StatusKey = "To Do",
                SeverityKey = null,
                StoryPoints = 8,
                BusinessBenefit = "Better financial planning and revenue predictions",
                ReleaseDate = DateTime.UtcNow.AddMonths(2),
                CreatedAt = DateTime.UtcNow.AddDays(8),
                UpdatedAt = DateTime.UtcNow
            },

            // Analytics Dashboard - Sprint 1
            new Ticket
            {
                Title = "Set up data warehouse connection",
                Description = "Configure connection to data warehouse and test data pipeline",
                SprintId = sprints[4].Id,
                ProjectId = projects[2].Id,
                OwnerId = "user-3",
                AssigneeId = "user-3",
                ReporterId = "user-3",
                PriorityKey = "Critical",
                StatusKey = "To Do",
                SeverityKey = null,
                StoryPoints = 8,
                BusinessBenefit = "Foundation for all analytics features",
                ReleaseDate = DateTime.UtcNow.AddMonths(1),
                CreatedAt = DateTime.UtcNow.AddDays(1),
                UpdatedAt = DateTime.UtcNow
            },
            new Ticket
            {
                Title = "Create core metrics calculations",
                Description = "Implement business logic for revenue, users, and engagement metrics",
                SprintId = sprints[4].Id,
                ProjectId = projects[2].Id,
                OwnerId = "user-1",
                AssigneeId = "user-1",
                ReporterId = "user-3",
                PriorityKey = "Critical",
                StatusKey = "To Do",
                SeverityKey = null,
                StoryPoints = 13,
                BusinessBenefit = "Enable monitoring of key business metrics",
                ReleaseDate = DateTime.UtcNow.AddMonths(1),
                CreatedAt = DateTime.UtcNow.AddDays(2),
                UpdatedAt = DateTime.UtcNow
            },
            new Ticket
            {
                Title = "Design dashboard grid layout",
                Description = "Create responsive grid system for arranging and resizing widgets",
                SprintId = sprints[4].Id,
                ProjectId = projects[2].Id,
                OwnerId = "user-2",
                AssigneeId = null,
                ReporterId = "user-3",
                PriorityKey = "High",
                StatusKey = "To Do",
                SeverityKey = null,
                StoryPoints = 5,
                BusinessBenefit = "Users can customize dashboard layout to their needs",
                ReleaseDate = DateTime.UtcNow.AddMonths(1),
                CreatedAt = DateTime.UtcNow.AddDays(3),
                UpdatedAt = DateTime.UtcNow
            },

            // Analytics Dashboard - Sprint 2
            new Ticket
            {
                Title = "Build chart visualization components",
                Description = "Implement line, bar, pie, and area charts using D3 or Chart.js",
                SprintId = sprints[5].Id,
                ProjectId = projects[2].Id,
                OwnerId = "user-1",
                AssigneeId = "user-1",
                ReporterId = "user-3",
                PriorityKey = "High",
                StatusKey = "To Do",
                SeverityKey = null,
                StoryPoints = 13,
                BusinessBenefit = "Visual representation makes data easier to understand",
                ReleaseDate = DateTime.UtcNow.AddMonths(2),
                CreatedAt = DateTime.UtcNow.AddDays(15),
                UpdatedAt = DateTime.UtcNow
            },
            new Ticket
            {
                Title = "Create custom report builder",
                Description = "Allow users to select metrics and create custom reports with scheduling",
                SprintId = sprints[5].Id,
                ProjectId = projects[2].Id,
                OwnerId = "user-3",
                AssigneeId = null,
                ReporterId = "user-3",
                PriorityKey = "Medium",
                StatusKey = "To Do",
                SeverityKey = null,
                StoryPoints = 21,
                BusinessBenefit = "Executives get reports tailored to their needs automatically",
                ReleaseDate = DateTime.UtcNow.AddMonths(2),
                CreatedAt = DateTime.UtcNow.AddDays(16),
                UpdatedAt = DateTime.UtcNow
            },
            new Ticket
            {
                Title = "Implement data export to Excel/CSV",
                Description = "Allow users to export dashboard data in common formats for further analysis",
                SprintId = sprints[5].Id,
                ProjectId = projects[2].Id,
                OwnerId = "user-2",
                AssigneeId = "user-2",
                ReporterId = "user-3",
                PriorityKey = "Medium",
                StatusKey = "To Do",
                SeverityKey = null,
                StoryPoints = 5,
                BusinessBenefit = "Users can analyze data in their preferred tools",
                ReleaseDate = DateTime.UtcNow.AddMonths(2),
                CreatedAt = DateTime.UtcNow.AddDays(17),
                UpdatedAt = DateTime.UtcNow
            }
        };

        // Give each sample ticket a type that fits its title
        foreach (var ticket in tickets)
        {
            ticket.TicketTypeId = ticket.Title switch
            {
                var t when t.Contains("performance", StringComparison.OrdinalIgnoreCase) => TicketTypeSeed.ImprovementId,
                var t when t.StartsWith("Fix", StringComparison.OrdinalIgnoreCase) => TicketTypeSeed.BugId,
                var t when t.StartsWith("Add", StringComparison.OrdinalIgnoreCase) => TicketTypeSeed.NewFeatureId,
                var t when t.StartsWith("Set up", StringComparison.OrdinalIgnoreCase) => TicketTypeSeed.TaskId,
                var t when t.StartsWith("Design", StringComparison.OrdinalIgnoreCase) => TicketTypeSeed.TaskId,
                _ => TicketTypeSeed.StoryId
            };
        }

        // Number tickets sequentially within each project (ECOM-1, ECOM-2, ...)
        foreach (var projectTickets in tickets.GroupBy(t => t.ProjectId))
        {
            var number = 1;
            foreach (var ticket in projectTickets.OrderBy(t => t.CreatedAt))
            {
                ticket.Number = number++;
            }
        }

        dbContext.Tickets.AddRange(tickets);
        await dbContext.SaveChangesAsync();

        // Create comprehensive project configurations for all projects
        var configurations = new List<ProjectConfiguration>
        {
            // E-Commerce Platform configurations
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
                ConfigKey = "Severities",
                Values = JsonSerializer.Serialize(new[] { "Critical", "Major", "Minor" }),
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

            // CRM System configurations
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
                ProjectId = projects[1].Id,
                ConfigKey = "Severities",
                Values = JsonSerializer.Serialize(new[] { "Critical", "Major", "Minor" }),
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new ProjectConfiguration
            {
                ProjectId = projects[1].Id,
                ConfigKey = "StoryPointScale",
                Values = JsonSerializer.Serialize(new[] { "1", "2", "3", "5", "8", "13", "21" }),
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },

            // Analytics Dashboard configurations
            new ProjectConfiguration
            {
                ProjectId = projects[2].Id,
                ConfigKey = "Statuses",
                Values = JsonSerializer.Serialize(new[] { "To Do", "In Progress", "In Review", "Done" }),
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new ProjectConfiguration
            {
                ProjectId = projects[2].Id,
                ConfigKey = "Priorities",
                Values = JsonSerializer.Serialize(new[] { "Critical", "High", "Medium", "Low" }),
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new ProjectConfiguration
            {
                ProjectId = projects[2].Id,
                ConfigKey = "Severities",
                Values = JsonSerializer.Serialize(new[] { "Critical", "Major", "Minor" }),
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new ProjectConfiguration
            {
                ProjectId = projects[2].Id,
                ConfigKey = "StoryPointScale",
                Values = JsonSerializer.Serialize(new[] { "1", "2", "3", "5", "8", "13", "21" }),
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            }
        };

        dbContext.ProjectConfigurations.AddRange(configurations);
        await dbContext.SaveChangesAsync();
    }
}
