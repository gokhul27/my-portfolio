using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Portfolio.Domain.Entities;
using Portfolio.Domain.Enums;
using Portfolio.Infrastructure.Identity;

namespace Portfolio.Infrastructure.Persistence.Seed;

public static class ApplicationDbContextSeeder
{
    public static async Task SeedAsync(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager,
        IConfiguration configuration)
    {
        if (context.Database.IsRelational())
        {
            await context.Database.MigrateAsync();
        }

        await SeedAdminUserAsync(userManager, roleManager, configuration);
        await SeedSkillsAsync(context);
        await SeedExperiencesAsync(context);
        await SeedProjectsAsync(context);

        await context.SaveChangesAsync();
    }

    private static async Task SeedAdminUserAsync(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager,
        IConfiguration configuration)
    {
        const string adminRole = "Admin";

        if (await roleManager.FindByNameAsync(adminRole) is null)
        {
            await roleManager.CreateAsync(new IdentityRole(adminRole));
        }

        var adminEmail = configuration["AdminUser:Email"] ?? "admin@portfolio.local";
        var adminPassword = configuration["AdminUser:Password"] ?? "ChangeMe123!";

        if (await userManager.FindByEmailAsync(adminEmail) is not null)
        {
            return;
        }

        var adminUser = new ApplicationUser
        {
            UserName = adminEmail,
            Email = adminEmail,
            DisplayName = "Portfolio Admin",
            EmailConfirmed = true,
        };

        var result = await userManager.CreateAsync(adminUser, adminPassword);

        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(adminUser, adminRole);
        }
    }

    private static async Task SeedSkillsAsync(ApplicationDbContext context)
    {
        if (context.Skills.Any())
        {
            return;
        }

        context.Skills.AddRange(
            // Backend
            new Skill { Name = "C#", Category = SkillCategory.Backend, ProficiencyLevel = 5, DisplayOrder = 1 },
            new Skill { Name = "ASP.NET Core / MVC", Category = SkillCategory.Backend, ProficiencyLevel = 5, DisplayOrder = 2 },
            new Skill { Name = "Web API", Category = SkillCategory.Backend, ProficiencyLevel = 5, DisplayOrder = 3 },
            new Skill { Name = "Entity Framework Core", Category = SkillCategory.Backend, ProficiencyLevel = 5, DisplayOrder = 4 },
            new Skill { Name = "Microservices Architecture", Category = SkillCategory.Backend, ProficiencyLevel = 4, DisplayOrder = 5 },
            new Skill { Name = "C", Category = SkillCategory.Backend, ProficiencyLevel = 3, DisplayOrder = 6 },
            // Frontend
            new Skill { Name = "Angular", Category = SkillCategory.Frontend, ProficiencyLevel = 5, DisplayOrder = 1 },
            new Skill { Name = "TypeScript", Category = SkillCategory.Frontend, ProficiencyLevel = 4, DisplayOrder = 2 },
            new Skill { Name = "HTML / CSS", Category = SkillCategory.Frontend, ProficiencyLevel = 4, DisplayOrder = 3 },
            new Skill { Name = "JavaScript / jQuery", Category = SkillCategory.Frontend, ProficiencyLevel = 4, DisplayOrder = 4 },
            new Skill { Name = "Bootstrap", Category = SkillCategory.Frontend, ProficiencyLevel = 4, DisplayOrder = 5 },
            // Database
            new Skill { Name = "SQL Server (SSMS)", Category = SkillCategory.Database, ProficiencyLevel = 5, DisplayOrder = 1 },
            new Skill { Name = "PostgreSQL (DBeaver)", Category = SkillCategory.Database, ProficiencyLevel = 4, DisplayOrder = 2 },
            // DevOps
            new Skill { Name = "AWS (Lambda, SQS, SNS, ECS, CloudWatch)", Category = SkillCategory.DevOps, ProficiencyLevel = 3, DisplayOrder = 1 },
            // Tools
            new Skill { Name = "Git / GitHub", Category = SkillCategory.Tools, ProficiencyLevel = 5, DisplayOrder = 1 },
            new Skill { Name = "Unit Testing", Category = SkillCategory.Tools, ProficiencyLevel = 4, DisplayOrder = 2 },
            new Skill { Name = "WinForms", Category = SkillCategory.Tools, ProficiencyLevel = 3, DisplayOrder = 3 });

        await context.SaveChangesAsync();
    }

    private static async Task SeedExperiencesAsync(ApplicationDbContext context)
    {
        if (context.Experiences.Any())
        {
            return;
        }

        context.Experiences.AddRange(
            new Experience
            {
                CompanyName = "iResponsive Solutions",
                Role = "SDE-I",
                Location = "Coimbatore",
                StartDate = new DateOnly(2025, 8, 1),
                Description = "Developing scalable .NET Core backend services and APIs using microservices " +
                    "architecture for healthcare and e-commerce platforms. Working on the HealPros Medical " +
                    "Service Provider project, focusing on API design, business logic, and backend " +
                    "integrations. Managing and optimizing PostgreSQL databases with DBeaver, and using " +
                    "AWS services (SNS, SQS, Lambda, CloudWatch, ECS) to build and monitor event-driven, " +
                    "scalable backend services.",
                DisplayOrder = 1,
            },
            new Experience
            {
                CompanyName = "Aspire Systems",
                Role = "Software Development (Full Time)",
                Location = "Chennai",
                StartDate = new DateOnly(2024, 11, 1),
                EndDate = new DateOnly(2025, 3, 31),
                Description = "Developed and maintained full-stack web applications using .NET, ASP.NET MVC, " +
                    "Web API, Angular, and SQL Server. Implemented database operations, business logic, and " +
                    "CRUD functionality with Entity Framework and LINQ. Identified, debugged, and resolved " +
                    "application issues while improving system reliability, and contributed to code reviews " +
                    "and performance optimization throughout the SDLC.",
                DisplayOrder = 2,
            },
            new Experience
            {
                CompanyName = "Z-Motion Autonomous Systems",
                Role = "Junior Software Engineer",
                Location = "Bangalore",
                StartDate = new DateOnly(2024, 4, 1),
                EndDate = new DateOnly(2024, 10, 31),
                Description = "Developed an application for communication between a drone and its Ground " +
                    "Control Station (GCS), which handled mission planning, aborting, and waypoint decisions. " +
                    "Built a Flight Logs application to maintain and retrieve flight data. Worked closely with " +
                    "the development team to identify and remove software bugs, and adapted existing software " +
                    "to newly implemented hardware and interfaces.",
                DisplayOrder = 3,
            },
            new Experience
            {
                CompanyName = "Aspire Systems",
                Role = "Software Development Trainee / Intern",
                Location = "Chennai",
                StartDate = new DateOnly(2022, 9, 1),
                EndDate = new DateOnly(2024, 2, 29),
                Description = "Gained hands-on experience in .NET, ASP.NET MVC, Web API, Angular, and SQL " +
                    "Server building full-stack web applications. Designed responsive UIs with Angular, " +
                    "Bootstrap, JavaScript, and HTML/CSS, and developed RESTful APIs for frontend-backend " +
                    "communication. Delivered projects including an Online Nursery Store, an E-Commerce " +
                    "Website, and an Identity Management System (IDM), following MVC architecture for " +
                    "modular, maintainable code.",
                DisplayOrder = 4,
            });

        await context.SaveChangesAsync();
    }

    private static async Task SeedProjectsAsync(ApplicationDbContext context)
    {
        if (context.Projects.Any())
        {
            return;
        }

        var technologies = new Dictionary<string, Technology>();

        Technology Tech(string name)
        {
            if (!technologies.TryGetValue(name, out var technology))
            {
                technology = new Technology { Name = name };
                technologies[name] = technology;
            }

            return technology;
        }

        context.Projects.AddRange(
            new Project
            {
                Title = "Portfolio Website",
                Slug = "portfolio-website",
                ShortDescription = "This website, built with .NET 10 and Angular 22.",
                Description = "A full-stack personal portfolio showcasing my projects, skills, and " +
                    "experience, with a JWT-secured admin area for managing content.",
                DisplayOrder = 1,
                IsFeatured = true,
                Technologies = [Tech(".NET"), Tech("Angular"), Tech("SQL Server"), Tech("Tailwind CSS")],
            },
            new Project
            {
                Title = "HealPros Medical Service Provider Platform",
                Slug = "healpros-medical-platform",
                ShortDescription = "Healthcare backend platform built with .NET Core microservices.",
                Description = "A microservices-based backend for a medical service provider platform, " +
                    "covering API design, business logic, and backend integrations, with PostgreSQL for " +
                    "data storage and AWS (Lambda, SQS, SNS, ECS, CloudWatch) for event-driven, scalable " +
                    "services.",
                DisplayOrder = 2,
                IsFeatured = true,
                Technologies = [Tech(".NET Core"), Tech("Microservices"), Tech("PostgreSQL"), Tech("AWS")],
            },
            new Project
            {
                Title = "Drone Ground Control Station Communication",
                Slug = "drone-gcs-communication",
                ShortDescription = "Communication layer between a drone and its Ground Control Station.",
                Description = "An application enabling communication between a drone and its Ground " +
                    "Control Station (GCS), supporting mission planning, mission aborting, and waypoint " +
                    "management.",
                DisplayOrder = 3,
                IsFeatured = false,
                Technologies = [Tech("C#"), Tech(".NET")],
            },
            new Project
            {
                Title = "Flight Logs Management App",
                Slug = "flight-logs-management",
                ShortDescription = "Application for maintaining and retrieving drone flight log data.",
                Description = "A companion application for maintaining flight logs so that mission data " +
                    "could be reliably retrieved and reviewed after a flight.",
                DisplayOrder = 4,
                IsFeatured = false,
                Technologies = [Tech(".NET"), Tech("SQL Server")],
            },
            new Project
            {
                Title = "E-Commerce Website",
                Slug = "e-commerce-website",
                ShortDescription = "Full-stack e-commerce web application.",
                Description = "A full-stack e-commerce website with responsive Angular UIs, RESTful " +
                    "Web APIs, and SQL Server-backed CRUD operations via Entity Framework.",
                DisplayOrder = 5,
                IsFeatured = false,
                Technologies = [Tech("ASP.NET MVC"), Tech("Angular"), Tech("Web API"), Tech("SQL Server")],
            },
            new Project
            {
                Title = "Identity Management System (IDM)",
                Slug = "identity-management-system",
                ShortDescription = "System for managing user identities and access.",
                Description = "An Identity Management System for administering user identities and " +
                    "access, built with ASP.NET Web API and an Angular front end.",
                DisplayOrder = 6,
                IsFeatured = false,
                Technologies = [Tech("ASP.NET Web API"), Tech("Angular"), Tech("SQL Server")],
            },
            new Project
            {
                Title = "Online Nursery Store",
                Slug = "online-nursery-store",
                ShortDescription = "E-commerce-style storefront for an online nursery.",
                Description = "An online storefront for a plant nursery business, built following MVC " +
                    "architecture with Angular on the front end and SQL Server for persistence.",
                DisplayOrder = 7,
                IsFeatured = false,
                Technologies = [Tech("ASP.NET MVC"), Tech("Angular"), Tech("Entity Framework"), Tech("SQL Server")],
            });

        await context.SaveChangesAsync();
    }
}
