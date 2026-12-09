using Core.Entities;
using Core.Interfaces;
using Infrastructure.Data.Seed;
using Infrastructure.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Text;

namespace Infrastructure.Data;

public static class DbInitializer
{
    /// <summary>
    /// راه‌اندازی جامع دیتابیس:
    /// ۰. کاربر سیستم با ID=0 (برای ارضای کلیدهای خارجی CreatedById)
    /// ۱. SystemEnums (باید قبل از هر چیز دیگر باشد)
    /// ۲. داده‌های پایه (FiscalYear, OrgUnit, Warehouse, ...)
    /// ۳. نقش‌ها و کاربر ادمین
    /// ۴. کلاینت OAuth2 پیش‌فرض
    /// </summary>
    public static async Task InitializeAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var loggerFactory = services.GetRequiredService<ILoggerFactory>();
        var logger = loggerFactory.CreateLogger("DbInitializer"); 

        try
        {
            // ۰) ایجاد کاربر سیستم (System User) با Id = 0
            await SeedSystemUserAsync(context, logger);

            // ۱) SystemEnums — پایهٔ همه‌چیز
            await SystemEnumSynchronizer.SyncAsync(context);
            await EnumConsistencyChecker.CheckAsync(context, logger);
            logger.LogInformation("SystemEnums seed completed.");

            // ۲) داده‌های پایه غیر-enum
            await BasicDataSeeder.SeedAsync(context);
            logger.LogInformation("Basic data seed completed.");

            // ۳) نقش‌ها و کاربر ادمین
            await SeedRolesAndAdminAsync(scope.ServiceProvider, logger);

            // ۴) کلاینت OAuth2 پیش‌فرض
            await SeedDefaultOAuth2ClientAsync(scope.ServiceProvider, logger);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error during database initialization");
            throw;
        }
    }

    // ==================== System User (Id = 0) ====================
    private static async Task SeedSystemUserAsync(AppDbContext context, ILogger logger)
    {
        if (await context.Users.IgnoreQueryFilters().AnyAsync(u => u.Id == 0))
            return;

        await using var tx = await context.Database.BeginTransactionAsync();
        try
        {
            // ۲. ایجاد User با Id = 0
            await context.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT [Users] ON;");

            var systemUser = new UserEntity
            {
                Id = 0,
                UserName = "system",
                NormalizedUserName = "SYSTEM",
                Email = "system@tpgm.com",
                NormalizedEmail = "SYSTEM@TPGM.COM",
                EmailConfirmed = true,
                IsActive = true,
                SecurityStamp = Guid.NewGuid().ToString(),
                CreatedById = 0
            };
            context.Users.Add(systemUser);

            // ⭐ به EF Core می‌گوییم که این Id موقتی نیست و باید دقیقاً 0 ارسال شود
            context.Entry(systemUser).Property(u => u.Id).IsTemporary = false;

            await context.SaveChangesAsync();
            await context.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT [Users] OFF;");

            await tx.CommitAsync();
            logger.LogInformation("System user with ID=0 created successfully.");
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync();
            logger.LogError(ex, "Error creating system user with ID=0.");
            throw;
        }
    }

    // ==================== Admin / Roles ====================
    private static async Task SeedRolesAndAdminAsync(IServiceProvider sp, ILogger logger)
    {
        var userManager = sp.GetRequiredService<UserManager<UserEntity>>();
        var roleManager = sp.GetRequiredService<RoleManager<RoleEntity>>();
        var context = sp.GetRequiredService<AppDbContext>();

        if (!await roleManager.RoleExistsAsync("Admin"))
            await roleManager.CreateAsync(new RoleEntity { Name = "Admin", Description = "Administrator", CreatedById = 0 });
        if (!await roleManager.RoleExistsAsync("User"))
            await roleManager.CreateAsync(new RoleEntity { Name = "User", Description = "Regular user",   CreatedById = 0 });

        if (await userManager.FindByNameAsync("admin") != null) return;

        await using var tx = await context.Database.BeginTransactionAsync();
        try
        {
            var people = new PeopleEntity { Name = "System", LastName = "Administrator", Email = "admin@tpgm.com", CreatedById = 0 };
            context.People.Add(people);
            await context.SaveChangesAsync();

            var admin = new UserEntity
            {
                UserName = "admin",
                Email = "admin@tpgm.com",
                PeopleId = people.Id,
                IsActive = true,
                CreatedById = 0,
            };
            var result = await userManager.CreateAsync(admin, "Admin@123");
            if (!result.Succeeded)
            {
                await tx.RollbackAsync();
                logger.LogError("Failed to create admin: {Errors}", string.Join(", ", result.Errors.Select(e => e.Description)));
                return;
            }

            await userManager.AddToRolesAsync(admin, new[] { "Admin", "User" });
            await tx.CommitAsync();
            logger.LogInformation("Default admin user created: admin / Admin@123");
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    // ==================== OAuth2 Client ====================
    private static async Task SeedDefaultOAuth2ClientAsync(IServiceProvider sp, ILogger logger)
    {
        var repo = sp.GetRequiredService<IOAuth2ClientRepository>();
        if (await repo.GetByClientIdAsync("default_client") != null) return;

        try
        {
            const string clientSecret = "default_secret_123";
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
                CreatedById = 0,
            };
            await repo.AddAsync(client);
            await repo.SaveChangesAsync();
            logger.LogInformation("Default OAuth2 client created: default_client / default_secret_123");
        }
        catch (Exception ex) { logger.LogError(ex, "Error seeding OAuth2 client"); }
    }
}