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
            new Skill { Name = "C#", Category = SkillCategory.Backend, ProficiencyLevel = 5, DisplayOrder = 1 },
            new Skill { Name = "ASP.NET Core", Category = SkillCategory.Backend, ProficiencyLevel = 5, DisplayOrder = 2 },
            new Skill { Name = "Angular", Category = SkillCategory.Frontend, ProficiencyLevel = 5, DisplayOrder = 1 },
            new Skill { Name = "TypeScript", Category = SkillCategory.Frontend, ProficiencyLevel = 5, DisplayOrder = 2 },
            new Skill { Name = "SQL Server", Category = SkillCategory.Database, ProficiencyLevel = 4, DisplayOrder = 1 },
            new Skill { Name = "Docker", Category = SkillCategory.DevOps, ProficiencyLevel = 3, DisplayOrder = 1 },
            new Skill { Name = "Git", Category = SkillCategory.Tools, ProficiencyLevel = 5, DisplayOrder = 1 });

        await context.SaveChangesAsync();
    }

    private static async Task SeedExperiencesAsync(ApplicationDbContext context)
    {
        if (context.Experiences.Any())
        {
            return;
        }

        context.Experiences.Add(new Experience
        {
            CompanyName = "Your Company",
            Role = "Software Developer",
            Location = "Remote",
            StartDate = new DateOnly(2023, 1, 1),
            Description = "Describe your responsibilities and achievements here.",
            DisplayOrder = 1,
        });

        await context.SaveChangesAsync();
    }

    private static async Task SeedProjectsAsync(ApplicationDbContext context)
    {
        if (context.Projects.Any())
        {
            return;
        }

        var dotnet = new Technology { Name = ".NET" };
        var angular = new Technology { Name = "Angular" };

        context.Projects.Add(new Project
        {
            Title = "Personal Portfolio",
            Slug = "personal-portfolio",
            ShortDescription = "This website, built with .NET and Angular.",
            Description = "A full-stack portfolio showcasing projects, skills and experience.",
            DisplayOrder = 1,
            IsFeatured = true,
            Technologies = [dotnet, angular],
        });

        await context.SaveChangesAsync();
    }
}
