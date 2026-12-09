using Application.Helpers;
using Application.Interfaces.ActivityReport;
using Application.Interfaces.Asset;
using Application.Interfaces.Auth;
using Application.Interfaces.Catalog;
using Application.Interfaces.Common;
using Application.Interfaces.Maintenance;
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
using Application.Services.Warehouse;
using Application.Services.WorkOrder;
using AutoMapper;
using AutoMapper.Internal;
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
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Logging;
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
        //services.AddDbContext<AppDbContext>(options => options.UseSqlServer(configuration.GetConnectionString("AssetsDatabase")));


        var cs = configuration.GetConnectionString("AssetsDatabase")
             ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(cs, sql =>
            {
                sql.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery);
                // اختیاری ولی مفید:
                sql.EnableRetryOnFailure(maxRetryCount: 3, maxRetryDelay: TimeSpan.FromSeconds(5), errorNumbersToAdd: null);
                sql.CommandTimeout(60);
            }));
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
            var labels = sp.GetRequiredService<IEnumLabelProvider>();
            var loggerFactory = sp.GetRequiredService<ILoggerFactory>();
            var config = new MapperConfiguration(cfg =>
            {
                // ۱. ساخت همه‌ی Profileها با DI (همان منطق قبلی)
                var profiles = assembly.GetTypes()
                    .Where(t => typeof(Profile).IsAssignableFrom(t) && !t.IsAbstract)
                    .Select(t => (Profile)ActivatorUtilities.CreateInstance(sp, t))
                    .ToList();

                foreach (var profile in profiles)
                    cfg.AddProfile(profile);

                // ۲. بعد از هر map، XxxNameهایی که null هستند را پر کن
                cfg.Internal().ForAllMaps((_, map) =>
                    map.AfterMap((_, dest) => EnumNameFiller.Fill(dest, labels)));
            }, loggerFactory);

            return config.CreateMapper();
        });

        return services;
    }

    public static IServiceCollection AddApplicationServices111111(this IServiceCollection services)
    {
        // ─── ۱. ثبت پایه‌های open-generic ────────────────────────────────
        // این‌ها را EF/DI نمی‌تواند خودکار resolve کند چون generic definition هستند.
        services.TryAddScoped(typeof(IService<,,,>), typeof(BaseService<,,,>));
        services.TryAddScoped(typeof(IReadService<,,,>), typeof(BaseReadService<,,,>));
        services.TryAddScoped(typeof(IWriteService<,,,,>), typeof(BaseWriteService<,,,,>));

        // ─── ۲. اسکن اسمبلی‌های Application (و اختیاری: Core) ────────────
        var assemblies = new[]
        {
            typeof(BaseService<,,,>).Assembly,                 // Application
            typeof(BaseReadService<,,,>).Assembly,             // Application (همان)
            typeof(IReadService<,,,>).Assembly,                // Application/Interfaces
                    }.Distinct().ToArray();

        foreach (var asm in assemblies)
            RegisterConventionalServices(services, asm);

        services.AddScoped<ILdapAuthenticationService, LdapAuthenticationService>();

        return services;
    }

    private static void RegisterConventionalServices(IServiceCollection services, Assembly asm)
    {
        foreach (var impl in asm.GetTypes()
            .Where(t => t is { IsClass: true, IsAbstract: false, IsGenericTypeDefinition: false })
            .Where(IsServiceLike))
        {
            var interfaces = impl.GetInterfaces();

            // interface با نام دقیق I + className
            var conventional = interfaces.FirstOrDefault(i =>
                !i.IsGenericType && i.Name == "I" + impl.Name);

            if (conventional != null)
            {
                services.TryAddScoped(conventional, impl);
                continue;   // یکی کافی است
            }

            // fallback: اگر فقط یک interface غیرخالی و غیر Base دارد، همان را بگیر
            var domainInterfaces = interfaces
                .Where(i => !i.IsGenericType)
                .Where(i => !IsBaseMarker(i))    // IReadService, IWriteService, IService را نادیده بگیر
                .ToArray();

            if (domainInterfaces.Length == 1)
                services.TryAddScoped(domainInterfaces[0], impl);

        }
    }

    private static bool IsServiceLike(Type t) =>
        t.Name.EndsWith("Service", StringComparison.Ordinal)
        || t.Name.EndsWith("Orchestrator", StringComparison.Ordinal)
        || t.Name.EndsWith("Handler", StringComparison.Ordinal);

    private static bool IsBaseMarker(Type i)
    {
        var n = i.Name;
        return n == "IService" || n.StartsWith("IReadService") || n.StartsWith("IWriteService");
    }

    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped(typeof(IService<,,,>), typeof(BaseService<,,,>));
        var asm = typeof(BaseService<,,,>).Assembly;
        foreach (var impl in asm.GetTypes()
            .Where(t => t is { IsClass: true, IsAbstract: false, IsGenericTypeDefinition: false }
                        && t.Name.EndsWith("Service")))
        {
            var itf = impl.GetInterfaces().FirstOrDefault(i => i.Name == "I" + impl.Name);
            if (itf != null) services.TryAddScoped(itf, impl);
        }
        services.AddScoped<ICatalogOrchestratorService, CatalogOrchestratorService>();
        services.AddScoped<ILdapAuthenticationService, LdapAuthenticationService>();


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
        services.AddScoped<ICatalogOrchestratorService, CatalogOrchestratorService>();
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