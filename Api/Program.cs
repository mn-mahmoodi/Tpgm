using Api.Configuration;
using Application.Interfaces.Common;
using Application.Mappings;
using Core.Enums;
using Infrastructure.Configuration;
using Infrastructure.Configurations;
using Infrastructure.Data;
using Infrastructure.Middleware;
using Infrastructure.Services;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.FileProviders;
using NLog;
using NLog.Extensions.Logging;

var builder = WebApplication.CreateBuilder(args);

LogManager.LoadConfiguration("nlog.config");
var logger = LogManager.GetCurrentClassLogger();

try
{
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

    builder.Services.AddInfrastructureServices();
    builder.Services.AddRepositories();
    builder.Services.AddApplicationServices();
    builder.Services.AddCustomHealthChecks(builder.Configuration);
    builder.Services.AddFileUploadLimits();

    // ⭐ استفاده از متد جدید AutoMapper با پشتیبانی از DI درون Profileها
    builder.Services.AddCustomAutoMapper(typeof(MappingProfile).Assembly);

    // تنظیمات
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

    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }


    var storageSettings = app.Configuration.GetSection("FileStorageSettings").Get<FileStorageSettings>()
                          ?? new FileStorageSettings();
    var uploadsPath = Path.Combine(app.Environment.ContentRootPath, storageSettings.BaseUploadPath);
    EnsureUploadDirectoriesExist(uploadsPath, storageSettings, logger);

    await app.Services.GetRequiredService<IEnumLabelProvider>().ReloadAsync();

    app.UseStaticFiles();
    app.UseStaticFiles(new StaticFileOptions
    {
        FileProvider = new PhysicalFileProvider(uploadsPath),
        RequestPath = $"/{storageSettings.BaseUploadPath}",
        ServeUnknownFileTypes = true,
        OnPrepareResponse = ctx =>
        {
            ctx.Context.Response.Headers.Append("Cache-Control", "public,max-age=600");
        }
    });

    app.UseRouting();
    app.UseCors("AllowSpecific");
    app.UseAuthentication();
    app.UseAuthorization();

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
    app.MapFallbackToFile("index.html");

    if (app.Environment.IsDevelopment() || app.Configuration.GetValue<bool>("Database:InitializeOnStartup"))
        await DbInitializer.InitializeAsync(app.Services);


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