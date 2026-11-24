using Application.Interfaces.ActivityReport;
using Application.Interfaces.Asset;
using Application.Interfaces.Auth;
using Application.Interfaces.Catalog;
using Application.Interfaces.Common;
using Application.Interfaces.Maintenance;
using Application.Interfaces.System;
using Application.Interfaces.Warehouse;
using Application.Interfaces.WorkOrder;
using Application.Services;
using Application.Services.ActivityReport;
using Application.Services.Asset;
using Application.Services.Auth;
using Application.Services.Catalog;
using Application.Services.Checklist;
using Application.Services.Common;
using Application.Services.Maintenance;
using Application.Services.System;
using Application.Services.Warehouse;
using Application.Services.WorkOrder;
using AutoMapper;
using Core.Entities;
using Core.Enums;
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
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.IdentityModel.Tokens;
using System.Data;
using System.Reflection;
using System.Security.Claims;
using System.Text;

namespace Infrastructure.Configuration;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("AssetsDatabase")));
        return services;
    }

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
    /// ثبت خودکار AutoMapper به همراه تزریق وابستگی درون Profileها
    /// </summary>
    public static IServiceCollection AddCustomAutoMapper(this IServiceCollection services, Assembly assembly)
    {
        services.AddSingleton<IMapper>(sp =>
        {
            var config = new MapperConfiguration(cfg =>
            {
                // پیدا کردن تمام کلاس‌های Profile و ساخت آن‌ها با DI
                var profiles = assembly.GetTypes()
                    .Where(t => typeof(Profile).IsAssignableFrom(t) && !t.IsAbstract)
                    .Select(t => (Profile)ActivatorUtilities.CreateInstance(sp, t))
                    .ToList();

                foreach (var profile in profiles)
                {
                    cfg.AddProfile(profile);
                }
            });

            return config.CreateMapper();
        });

        return services;
    }

    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        // Generic services (CQRS pattern)
        services.AddScoped(typeof(IService<,,,>), typeof(BaseService<,,,>));

        // Specific application services
        services.AddScoped<IAttachmentService, AttachmentService>();
        services.AddScoped<IAttachmentInheritanceService, AttachmentInheritanceService>();
        services.AddScoped<ILdapAuthenticationService, LdapAuthenticationService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IOAuth2Service, OAuth2Service>();
        services.AddScoped<IPermissionService, PermissionService>();

        // Maintenance services
        services.AddScoped<IChecklistService, ChecklistService>();
        services.AddScoped<IMaintenanceActivityService, MaintenanceActivityService>();
        services.AddScoped<IMaintenanceActivitySyncService, MaintenanceActivitySyncService>();
        services.AddScoped<IMaintenanceActivityResultService, MaintenanceActivityResultService>();
        services.AddScoped<IWorkOrderService, WorkOrderService>();

        // ActivityReport Services
        services.AddScoped<IActivityReportAttributeService, ActivityReportAttributeService>();
        services.AddScoped<IActivityReportTypeService, ActivityReportTypeService>();
        services.AddScoped<IActivityReportAttributeCommandService, ActivityReportAttributeCommandService>();
        services.AddScoped<IActivityReportAttributeQueryService, ActivityReportAttributeQueryService>();

        // Asset Services
        services.AddScoped<IAssetStatusService, AssetStatusService>();
        services.AddScoped<IAssetCommandService, AssetCommandService>();
        services.AddScoped<IAssetQueryService, AssetQueryService>();

        // Catalog Services
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<ICatalogItemService, CatalogService>();
        services.AddScoped<ICatalogQueryService, CatalogQueryService>();
        services.AddScoped<ICatalogCommandService, CatalogCommandService>();
        services.AddScoped<ICatalogOrchestrator, CatalogOrchestrator>();
        // SystemEnum Services
        services.AddScoped<ISystemEnumQueryService, SystemEnumQueryService>();
        services.AddScoped<ISystemEnumCommandService, SystemEnumCommandService>();

        // Warehouse services (auto-register using reflection)
        RegisterWarehouseServices(services);

        // ActivityReport sub-services (Item, Visit, EquipmentStatus)
        RegisterActivityReportSubServices(services);

        // ActivityReport CQRS services (Query + Command)
        services.AddScoped<IActivityReportQueryService, ActivityReportQueryService>();
        services.AddScoped<IActivityReportCommandService, ActivityReportCommandService>();
        //OrganizationUnits
        services.AddScoped<IOrganizationUnitService, OrganizationUnitService>();
        services.AddScoped<IUserOrganizationUnitService, UserOrganizationUnitService>();

        return services;
    }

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
            var serviceType = serviceTypes.FirstOrDefault(s => interfaceType.Name.Substring(1) == s.Name);
            if (serviceType != null)
                services.AddScoped(interfaceType, serviceType);
        }
    }

    private static void RegisterActivityReportSubServices(IServiceCollection services)
    {
        var interfaceNamespace = "Application.Interfaces.ActivityReport";
        var serviceNamespace = "Application.Services.ActivityReport";

        var excludedInterfaces = new HashSet<string>
        {
            "IActivityReportQueryService",
            "IActivityReportCommandService",
            "IActivityReportAttributeCommandService",
            "IActivityReportAttributeQueryService",
            "IActivityReportAttributeService",
            "IActivityReportTypeService"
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
            var serviceType = serviceTypes.FirstOrDefault(s => interfaceType.Name.Substring(1) == s.Name);
            if (serviceType != null)
                services.AddScoped(interfaceType, serviceType);
        }
    }

    public static IServiceCollection AddCustomHealthChecks(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHealthChecks()
            .AddDbContextCheck<AppDbContext>("Database");

        return services;
    }

    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
    {
        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddScoped<IPeopleRepository, PeopleRepository>();
        services.AddScoped<IPermissionRepository, PermissionRepository>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
        services.AddMemoryCache();
        services.AddScoped<ICaptchaService, CaptchaService>();

        // ⭐ انتقال IEnumLabelProvider به اینجا
        services.AddSingleton<IEnumLabelProvider, EnumLabelProvider>();

        return services;
    }

    public static IServiceCollection AddFileUploadLimits(this IServiceCollection services)
    {
        services.Configure<FormOptions>(options =>
        {
            options.MultipartBodyLengthLimit = 10 * 1024 * 1024; // 10MB
        });
        return services;
    }
}