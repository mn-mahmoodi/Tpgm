using Core.Entities;
using Core.Interfaces;
using Infrastructure.Data;
using Infrastructure.Scripts;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Text;

namespace Infrastructure.Data;

public static class DbInitializer
{
    public static async Task SeedDefaultUserAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<UserEntity>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<RoleEntity>>();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

        try
        {
            // Create roles if not exist
            if (!await roleManager.RoleExistsAsync("Admin"))
                await roleManager.CreateAsync(new RoleEntity { Name = "Admin", Description = "Administrator" });
            if (!await roleManager.RoleExistsAsync("User"))
                await roleManager.CreateAsync(new RoleEntity { Name = "User", Description = "Regular user" });

            if (await userManager.FindByNameAsync("admin") == null)
            {
                await using var transaction = await context.Database.BeginTransactionAsync();
                try
                {
                    var people = new PeopleEntity
                    {
                        Name = "System",
                        LastName = "Administrator",
                        Email = "admin@tpgm.com",
                        CreatedBy = 0
                    };
                    context.People.Add(people);
                    await context.SaveChangesAsync();

                    var admin = new UserEntity
                    {
                        UserName = "admin",
                        Email = "admin@tpgm.com",
                        PeopleId = people.Id,
                        IsActive = true,
                        CreatedBy = 0
                    };
                    var result = await userManager.CreateAsync(admin, "Admin@123");
                    if (result.Succeeded)
                    {
                        await userManager.AddToRolesAsync(admin, new[] { "Admin", "User" });
                        await transaction.CommitAsync();
                        logger.LogInformation("Default admin user created: admin / Admin@123");
                    }
                    else
                    {
                        await transaction.RollbackAsync();
                        logger.LogError("Failed to create admin: {Errors}", string.Join(", ", result.Errors.Select(e => e.Description)));
                    }
                }
                catch
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error seeding default user");
        }
    }

    public static async Task SeedDefaultOAuth2ClientAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var repo = scope.ServiceProvider.GetRequiredService<IOAuth2ClientRepository>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

        try
        {
            if (await repo.GetByClientIdAsync("default_client") == null)
            {
                var clientSecret = "default_secret_123";
                using var sha256 = System.Security.Cryptography.SHA256.Create();
                var hash = Convert.ToBase64String(sha256.ComputeHash(Encoding.UTF8.GetBytes(clientSecret)));

                var client = new OAuth2ClientEntity
                {
                    ClientId = "default_client",
                    ClientSecretHash = hash,
                    Name = "Default OAuth2 Client",
                    Description = "For development",
                    RedirectUris = "http://localhost:4200/callback,https://localhost:4200/callback",
                    AllowedGrantTypes = "authorization_code,client_credentials,password,refresh_token",
                    AllowedScopes = "read write",
                    RequirePkce = false,
                    IsActive = true,
                    CreatedBy = 0
                };
                await repo.AddAsync(client);
                await repo.SaveChangesAsync();
                logger.LogInformation("Default OAuth2 client created: default_client / default_secret_123");
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error seeding OAuth2 client");
        }
    }
}