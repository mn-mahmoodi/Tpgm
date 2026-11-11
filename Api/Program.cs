using Api.Configuration;
using Application.Interfaces.ActivityReport;
using Application.Interfaces.Asset;
using Application.Interfaces.System;
using Application.Mappings;
using Application.Services.ActivityReport;
using Application.Services.Asset;
using Application.Services.Maintenance;
using Application.Services.System;
using Core.Entities;
using Core.Enums;
using Core.Interfaces;
using Infrastructure.Configuration;
using Infrastructure.Configurations;
using Infrastructure.Data;
using Infrastructure.Data.Seed;
using Infrastructure.Middleware;
using Infrastructure.Services;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.FileProviders;
using NLog;
using NLog.Extensions.Logging;
using System.Data;
using System.Reflection;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// ========== 1. Logging during startup ==========
LogManager.LoadConfiguration("nlog.config");
var logger = LogManager.GetCurrentClassLogger();

try
{
    // Log startup URLs
    var urls = builder.Configuration["ASPNETCORE_URLS"] ?? builder.Configuration["urls"] ?? "http://localhost:5000";
    logger.Info("═══════════════════════════════════════════════════════════");
    logger.Info("🚀 TPGM API Server (Improved Architecture)");
    logger.Info("═══════════════════════════════════════════════════════════");
    foreach (var url in urls.Split(';').Select(u => u.Trim()).Where(u => !string.IsNullOrEmpty(u)))
        if (Uri.TryCreate(url, UriKind.Absolute, out var uri))
            logger.Info($"   {uri.Scheme.ToUpper()}: {url} (Port: {uri.Port})");
    logger.Info("═══════════════════════════════════════════════════════════");

    // ========== 2. Register services using extension methods ==========
    builder.Services.AddControllers();
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(SwaggerConfiguration.Configure);

    builder.Services.AddDatabase(builder.Configuration);
    builder.Services.AddCustomCors(builder.Configuration);
    builder.Services.AddCustomIdentity(builder.Configuration);
    builder.Services.AddJwtAuthentication(builder.Configuration);
    builder.Services.AddOAuth2Configuration(builder.Configuration);
    builder.Services.AddInfrastructureServices();  // ICurrentUserService, memory cache
    builder.Services.AddRepositories();
    builder.Services.AddApplicationServices();     // auto-registers warehouse services
    builder.Services.AddCustomHealthChecks(builder.Configuration);
    builder.Services.AddFileUploadLimits();

    // AutoMapper
    builder.Services.AddAutoMapper(typeof(MappingProfile));

    // در متد AddInfrastructureServices
    builder.Services.AddSingleton<IEnumLabelProvider, EnumLabelProvider>();


    // Operation Report Services
    builder.Services.AddScoped<IActivityReportAttributeService, ActivityReportAttributeService>();
    builder.Services.AddScoped<IActivityReportTypeService, ActivityReportTypeService>();

    // Maintenance Services
    builder.Services.AddScoped<IMaintenanceActivityResultService, MaintenanceActivityResultService>();
    // در Program.cs یا DependencyInjection
    builder.Services.AddScoped<IActivityReportAttributeCommandService, ActivityReportAttributeCommandService>();
    builder.Services.AddScoped<IActivityReportAttributeQueryService, ActivityReportAttributeQueryService>();
    // Asset Services
    builder.Services.AddScoped<IAssetStatusService, AssetStatusService>();
    builder.Services.AddScoped<IAssetCommandService, AssetCommandService>();
    builder.Services.AddScoped<IAssetQueryService, AssetQueryService>();

    // SystemEnum Management Services (CQRS)
    builder.Services.AddScoped<ISystemEnumQueryService, SystemEnumQueryService>();
    builder.Services.AddScoped<ISystemEnumCommandService, SystemEnumCommandService>();

    builder.Services.Configure<QuerySettings>(builder.Configuration.GetSection("QuerySettings"));
    builder.Services.Configure<FileStorageSettings>(builder.Configuration.GetSection("FileStorageSettings"));

    builder.Services.Configure<LdapSettings>(builder.Configuration.GetSection("LdapSettings"));
    // Logging
    builder.Logging.ClearProviders();
    builder.Logging.AddNLog();

    // ========== 3. Build app ==========
    var app = builder.Build();

    // ========== 4. Middleware pipeline ==========
    app.UseMiddleware<ExceptionHandlingMiddleware>();
    app.UseMiddleware<RequestLoggingMiddleware>();

    // Swagger only in development
    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }

    // Static files for uploads (secure configuration)
    var storageSettings = app.Configuration.GetSection("FileStorageSettings").Get<FileStorageSettings>()
                          ?? new FileStorageSettings();
    var uploadsPath = Path.Combine(app.Environment.ContentRootPath, storageSettings.BaseUploadPath);
    EnsureUploadDirectoriesExist(uploadsPath, storageSettings, logger);

    // در متد Configure برنامه (پس از Migrate و Seed دیتابیس):
    var labelProvider = app.Services.GetRequiredService<IEnumLabelProvider>();
    await labelProvider.ReloadAsync(); // بارگذاری اولیه کش


    app.UseStaticFiles(); // default wwwroot
    app.UseStaticFiles(new StaticFileOptions
    {
        FileProvider = new PhysicalFileProvider(uploadsPath),
        RequestPath = $"/{storageSettings.BaseUploadPath}",
        ServeUnknownFileTypes = true,
        OnPrepareResponse = ctx =>
        {
            // No per-file logging to reduce log volume
            ctx.Context.Response.Headers.Append("Cache-Control", "public,max-age=600");
        }
    });

    app.UseRouting();
    app.UseCors("AllowSpecific");
    app.UseAuthentication();
    app.UseAuthorization();

    // Health check endpoint
    app.MapHealthChecks("health", new HealthCheckOptions
    {
        ResponseWriter = async (context, report) =>
        {
            context.Response.ContentType = "application/json";
            var result = new
            {
                status = report.Status.ToString(),
                checks = report.Entries.Select(e => new { name = e.Key, status = e.Value.Status.ToString() }),
                duration = report.TotalDuration
            };
            await context.Response.WriteAsync(System.Text.Json.JsonSerializer.Serialize(result));
        }
    });

    app.MapControllers();
    // هدایت درخواست‌های مسیرهای Angular به index.html
    app.MapFallbackToFile("index.html");

    // ========== 5. Seeding data (development only) ==========
    if (app.Environment.IsDevelopment())
    {
        await DbInitializer.SeedDefaultUserAsync(app.Services);
        await DbInitializer.SeedDefaultOAuth2ClientAsync(app.Services);

        using (var scope = app.Services.CreateScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            await SystemEnumSeeder.SeedReportSystemEnumsAsync(dbContext);
        }
    }

    logger.Info("Application started successfully");
    app.Run();
}
catch (Exception ex)
{
    logger.Fatal(ex, "Application terminated unexpectedly");
    throw;
}
finally
{
    LogManager.Shutdown();
}

// ========== Helper Methods ==========
void EnsureUploadDirectoriesExist(string basePath, FileStorageSettings settings, NLog.Logger log)
{
    try
    {
        Directory.CreateDirectory(basePath);
        Directory.CreateDirectory(Path.Combine(basePath, settings.CatalogItemsPath));
        Directory.CreateDirectory(Path.Combine(basePath, settings.AttachmentsPath));
        Directory.CreateDirectory(Path.Combine(basePath, settings.DocumentsPath));
        Directory.CreateDirectory(Path.Combine(basePath, settings.TempPath));
        log.Info($"Upload directories created at {basePath}");
    }
    catch (Exception ex)
    {
        log.Error(ex, "Failed to create upload directories");
    }
}