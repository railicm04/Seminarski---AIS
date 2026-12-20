using System.Security.Cryptography;
using DigitalMarketingAgency.BLL.Common;
using DigitalMarketingAgency.DAL.Data;
using DigitalMarketingAgency.DAL.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace DigitalMarketingAgency.BLL.Extensions;

public static class DatabaseInitializer
{
    /// <summary>
    /// Applies migrations, then seeds roles, the initial administrator and a basic service catalogue.
    /// Admin credentials come from configuration (user secrets / environment variables):
    ///   Seed:AdminEmail, Seed:AdminPassword.
    /// In Development, when no password is configured, a random one is generated and written to the log once.
    /// Outside Development, no administrator is created unless a password is configured.
    /// </summary>
    public static async Task InitializeDatabaseAsync(this IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var sp = scope.ServiceProvider;

        var logger = sp.GetRequiredService<ILoggerFactory>().CreateLogger("DatabaseInitializer");
        var configuration = sp.GetRequiredService<IConfiguration>();
        var environment = sp.GetRequiredService<IHostEnvironment>();
        var db = sp.GetRequiredService<ApplicationDbContext>();

        // Use migrations when they exist; otherwise create the schema from the model.
        if (db.Database.GetMigrations().Any())
            await db.Database.MigrateAsync();
        else
            await db.Database.EnsureCreatedAsync();

        var roleManager = sp.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var role in new[] { AppRoles.Administrator, AppRoles.Specialist })
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        await SeedAdministratorAsync(sp, configuration, environment, logger);
        await SeedServicesAsync(db);
    }

    private static async Task SeedAdministratorAsync(IServiceProvider sp, IConfiguration configuration, IHostEnvironment environment, ILogger logger)
    {
        var userManager = sp.GetRequiredService<UserManager<ApplicationUser>>();

        var email = configuration["Seed:AdminEmail"];
        if (string.IsNullOrWhiteSpace(email)) email = "admin@agency.local";

        if (await userManager.FindByEmailAsync(email) != null) return;

        var password = configuration["Seed:AdminPassword"];
        var generated = false;
        if (string.IsNullOrWhiteSpace(password))
        {
            if (!environment.IsDevelopment())
            {
                logger.LogWarning("No administrator was created: set Seed:AdminPassword (user secrets or environment variable).");
                return;
            }
            password = Convert.ToHexString(RandomNumberGenerator.GetBytes(8)) + "aA1";
            generated = true;
        }

        var admin = new ApplicationUser
        {
            UserName = email,
            Email = email,
            FullName = "Administrator",
            EmailConfirmed = true
        };

        var result = await userManager.CreateAsync(admin, password);
        if (!result.Succeeded)
        {
            logger.LogError("Could not create the administrator: {Errors}", string.Join("; ", result.Errors.Select(e => e.Description)));
            return;
        }

        await userManager.AddToRoleAsync(admin, AppRoles.Administrator);

        if (generated)
            logger.LogWarning("Development administrator created. Email: {Email}  Password: {Password}  (shown once - change it)", email, password);
        else
            logger.LogInformation("Administrator account {Email} created.", email);
    }

    private static async Task SeedServicesAsync(ApplicationDbContext db)
    {
        if (await db.Services.AnyAsync()) return;

        db.Services.AddRange(
            new Service { Name = "Social Media Management", Description = "Content planning, posting and community management for social networks.", BasePrice = 600m },
            new Service { Name = "SEO Optimization", Description = "On-page and technical SEO, keyword research and monthly reporting.", BasePrice = 800m },
            new Service { Name = "PPC Advertising", Description = "Setup and management of paid campaigns on Google and social platforms.", BasePrice = 700m },
            new Service { Name = "Content Marketing", Description = "Blog articles, newsletters and content strategy.", BasePrice = 500m },
            new Service { Name = "Email Marketing", Description = "Email campaign design, automation and analytics.", BasePrice = 400m });

        await db.SaveChangesAsync();
    }
}
