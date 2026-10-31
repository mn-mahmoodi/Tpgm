using System.Data;
using System.Reflection;
using System.Security.Claims;
using System.Text;
using Application.Interfaces.Auth;
using Application.Interfaces.Common;
using Application.Interfaces.Maintenance;
using Application.Interfaces.ActivityReport;
using Application.Interfaces.WorkOrder;
using Application.Services;
using Application.Services.Common;
using Application.Services.Maintenance;
using Application.Services.ActivityReport;
using Application.Services.WorkOrder;
using Core.Entities;
using Core.Interfaces;
using Core.Specifications;
using Infrastructure.Data;
using Infrastructure.Identity;
using Infrastructure.Repositories;
using Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;   // برای AddDbContextCheck
using Microsoft.IdentityModel.Tokens;
using Application.Services.Checklist;
//using HealthChecks.Uris;

namespace Infrastructure.Configuration;

public static class ServiceCollectionExtensions
{


    /// <summary>
    /// Adds database context
    /// </summary>
    public static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("AssetsDatabase")));
        return services;
    }

    /// <summary>
    /// Adds CORS policies
    /// </summary>
    public static IServiceCollection AddCustomCors(this IServiceCollection services, IConfiguration configuration)
    {
        var allowedOrigins = configuration.GetSection("AllowedOrigins").Get<string[]>()
                             ?? new[] { "http://localhost:4200", "https://localhost:4200" };

        services.AddCors(options =>
        {
            options.AddPolicy("AllowSpecific", policy =>
            {
                policy.WithOrigins(allowedOrigins)
                      .AllowAnyHeader()
                      .AllowAnyMethod()
                      .AllowCredentials();
            });
        });
        return services;
    }

    /// <summary>
    /// Adds repositories (Infrastructure layer)
    /// </summary>
    public static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        services.AddScoped(typeof(IRepository<,>), typeof(BaseRepository<,>));
        services.AddScoped<IAttachmentRepository, AttachmentRepository>();
        services.AddScoped<IOAuth2ClientRepository, OAuth2ClientRepository>();
        services.AddScoped<ISystemEnumRepository, SystemEnumRepository>();

        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }

    /// <summary>
    /// Adds application services (use cases, DTO mapping) - only services that belong to Application layer
    /// </summary>
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        // Generic services (CQRS pattern)
        services.AddScoped(typeof(IService<,,,>), typeof(BaseService<,,,>));

        // Specific application services (these should not directly depend on DbContext)
        services.AddScoped<IAttachmentService, AttachmentService>();
        services.AddScoped<IAttachmentInheritanceService, AttachmentInheritanceService>();
        services.AddScoped<ILdapAuthenticationService, LdapAuthenticationService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IOAuth2Service, OAuth2Service>();

        // IPermissionService is implemented in Application, but uses repositories
        services.AddScoped<IPermissionService, PermissionService>();

        // Maintenance services
        services.AddScoped<IChecklistService, ChecklistService>();
        services.AddScoped<IMaintenanceActivityService, MaintenanceActivityService>();
        services.AddScoped<IMaintenanceActivitySyncService, MaintenanceActivitySyncService>();

        // Maintenance result (polymorphic: Report / WorkOrder / DirectEntry)
        // IMaintenanceActivityResultService → ثبت در Program.cs (گام ۱۹)
        services.AddScoped<IWorkOrderService, WorkOrderService>();

        // Warehouse services (auto-register using reflection)
        RegisterWarehouseServices(services);

        // ActivityReport sub-services (Item, Visit, EquipmentStatus)
        RegisterActivityReportSubServices(services);

        // ActivityReport CQRS services (Query + Command)
        services.AddScoped<IActivityReportQueryService, ActivityReportQueryService>();
        services.AddScoped<IActivityReportCommandService, ActivityReportCommandService>();

        return services;
    }

    /// <summary>
    /// Registers all warehouse services using reflection (Open-Closed principle)
    /// </summary>
    private static void RegisterWarehouseServices(IServiceCollection services)
    {
        var warehouseInterfaceNamespace = "Application.Interfaces.Warehouse";
        var warehouseServiceNamespace = "Application.Services.Warehouse";

        var interfaceTypes = Assembly.Load("Application").GetTypes()
            .Where(t => t.IsInterface && t.Namespace == warehouseInterfaceNamespace && t.Name.StartsWith("I"))
            .ToList();

        var serviceTypes = Assembly.Load("Application").GetTypes()
            .Where(t => t.IsClass && !t.IsAbstract && t.Namespace == warehouseServiceNamespace)
            .ToList();

        foreach (var interfaceType in interfaceTypes)
        {
            var serviceType = serviceTypes.FirstOrDefault(s =>
                interfaceType.Name.Substring(1) == s.Name);
            if (serviceType != null)
                services.AddScoped(interfaceType, serviceType);
        }
    }

    /// <summary>
    /// Registers ActivityReport sub-services (Item, Visit, EquipmentStatus) using reflection
    /// </summary>
    private static void RegisterActivityReportSubServices(IServiceCollection services)
    {
        var interfaceNamespace = "Application.Interfaces.ActivityReport";
        var serviceNamespace = "Application.Services.ActivityReport";

        // Exclude CQRS interfaces (they are registered explicitly)
        var excludedInterfaces = new HashSet<string>
        {
            "IActivityReportQueryService",
            "IActivityReportCommandService"
        };

        var interfaceTypes = Assembly.Load("Application").GetTypes()
            .Where(t => t.IsInterface && t.Namespace == interfaceNamespace && t.Name.StartsWith("I")
                        && !excludedInterfaces.Contains(t.Name))
            .ToList();

        var serviceTypes = Assembly.Load("Application").GetTypes()
            .Where(t => t.IsClass && !t.IsAbstract && t.Namespace == serviceNamespace)
            .ToList();

        foreach (var interfaceType in interfaceTypes)
        {
            var serviceType = serviceTypes.FirstOrDefault(s =>
                interfaceType.Name.Substring(1) == s.Name);
            if (serviceType != null)
                services.AddScoped(interfaceType, serviceType);
        }
    }

    /// <summary>
    /// Adds health checks (requires package Microsoft.Extensions.Diagnostics.HealthChecks.EntityFrameworkCore)
    /// </summary>
    public static IServiceCollection AddCustomHealthChecks(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHealthChecks()
            .AddDbContextCheck<AppDbContext>("Database");
            //.AddUrlGroup(new Uri(configuration["JwtSettings:Issuer"] ?? "https://localhost"), "Identity Server");

        return services;
    }

    /// <summary>
    /// Adds infrastructure services (repositories, current user, cache, etc.)
    /// </summary>
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
    {
        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddScoped<IPeopleRepository, PeopleRepository>();
        services.AddScoped<IPermissionRepository, PermissionRepository>();   // فقط اینجا ثبت شود
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
        services.AddMemoryCache();
        services.AddScoped<ICaptchaService, CaptchaService>();
        return services;
    }

    /// <summary>
    /// Configures file upload limits
    /// </summary>
    public static IServiceCollection AddFileUploadLimits(this IServiceCollection services)
    {
        services.Configure<FormOptions>(options =>
        {
            options.MultipartBodyLengthLimit = 10 * 1024 * 1024; // 10MB
        });
        return services;
    }
}