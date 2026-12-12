using Application.Helpers;
using Application.Interfaces.Auth;
using Application.Interfaces.Common;
using Application.Mappings;
using Application.Services;
using Application.Services.Auth;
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
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using System.Reflection;
using System.Security.Claims;
using System.Text;

namespace Infrastructure.Configuration;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration configuration)
    {
        var cs = configuration.GetConnectionString("AssetsDatabase")
             ?? throw new InvalidOperationException("Connection string 'AssetsDatabase' not found.");

        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(cs, sql =>
            {
                sql.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery);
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
                // ساخت همه‌ی Profileها با DI
                var profiles = assembly.GetTypes()
                    .Where(t => typeof(Profile).IsAssignableFrom(t) && !t.IsAbstract)
                    .Select(t => (Profile)ActivatorUtilities.CreateInstance(sp, t))
                    .ToList();

                foreach (var profile in profiles)
                    cfg.AddProfile(profile);

                // پر کردن XxxName بعد از هر map
                cfg.Internal().ForAllMaps((_, map) =>
                    map.AfterMap((_, dest) => EnumNameFiller.Fill(dest, labels)));
            }, loggerFactory);

            return config.CreateMapper();
        });

        return services;
    }

    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        // ثبت پایه‌های open-generic
        services.TryAddScoped(typeof(IService<,,,>), typeof(BaseService<,,,>));
        services.TryAddScoped(typeof(IReadService<,,,>), typeof(BaseReadService<,,,>));
        services.TryAddScoped(typeof(IWriteService<,,,,>), typeof(BaseWriteService<,,,,>));

        // اسکن خودکار سرویس‌ها از Application assembly
        var applicationAssembly = typeof(BaseService<,,,>).Assembly;
        
        foreach (var implementationType in applicationAssembly.GetTypes()
            .Where(t => t.IsClass && !t.IsAbstract && !t.IsGenericTypeDefinition)
            .Where(t => t.Name.EndsWith("Service", StringComparison.Ordinal)))
        {
            var interfaces = implementationType.GetInterfaces()
                .Where(i => !i.IsGenericType || !i.GetGenericTypeDefinition().Name.StartsWith("IService") 
                         && !i.GetGenericTypeDefinition().Name.StartsWith("IReadService") 
                         && !i.GetGenericTypeDefinition().Name.StartsWith("IWriteService"))
                .ToArray();

            // پیدا کردن interface با نام I + ClassName
            var conventionalInterface = interfaces.FirstOrDefault(i => i.Name == "I" + implementationType.Name);

            if (conventionalInterface != null)
            {
                services.TryAddScoped(conventionalInterface, implementationType);
            }
        }

        // ثبت سرویس‌های خاص
        services.TryAddScoped<ILdapAuthenticationService, LdapAuthenticationService>();

        return services;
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
        services.AddScoped<IDataScope, DataScope>();
        services.AddSingleton<IEnumLabelProvider, EnumLabelProvider>();
        //services.AddScoped<IFileStorageService, FileStorageService>();
        //services.AddScoped<IEmailService, EmailService>();
        //services.AddScoped<ISmsService, SmsService>();
        //services.AddScoped<IImageProcessingService, ImageProcessingService>();

        return services;
    }

    public static IServiceCollection AddCustomIdentity(this IServiceCollection services, IConfiguration configuration)
    {
        var identitySettings = configuration.GetSection("IdentitySettings");

        services.AddIdentityCore<UserEntity>(options =>
        {
            options.Password.RequireDigit = identitySettings.GetValue<bool>("PasswordRequireDigit");
            options.Password.RequiredLength = identitySettings.GetValue<int>("PasswordRequiredLength");
            options.Password.RequireNonAlphanumeric = identitySettings.GetValue<bool>("PasswordRequireNonAlphanumeric");
            options.Password.RequireUppercase = identitySettings.GetValue<bool>("PasswordRequireUppercase");
            options.Password.RequireLowercase = identitySettings.GetValue<bool>("PasswordRequireLowercase");
            options.User.RequireUniqueEmail = identitySettings.GetValue<bool>("RequireUniqueEmail");
            options.SignIn.RequireConfirmedEmail = identitySettings.GetValue<bool>("RequireConfirmedEmail");
            options.SignIn.RequireConfirmedPhoneNumber = identitySettings.GetValue<bool>("RequireConfirmedPhoneNumber");
            options.Lockout.MaxFailedAccessAttempts = identitySettings.GetValue<int>("MaxFailedAccessAttempts");
            options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(identitySettings.GetValue<int>("DefaultLockoutTimeSpanMinutes"));
        })
        .AddRoles<RoleEntity>()
        .AddEntityFrameworkStores<AppDbContext>()
        .AddDefaultTokenProviders();

        return services;
    }

    public static IServiceCollection AddJwtAuthentication(this IServiceCollection services, IConfiguration configuration)
    {
        var jwtSettings = configuration.GetSection("JwtSettings");
        var secret = jwtSettings["Secret"] ?? throw new InvalidOperationException("JWT Secret not configured");
        var key = Encoding.UTF8.GetBytes(secret);

        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.RequireHttpsMetadata = false;
            options.SaveToken = true;
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = true,
                ValidIssuer = jwtSettings["Issuer"],
                ValidateAudience = true,
                ValidAudience = jwtSettings["Audience"],
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            };

            options.Events = new JwtBearerEvents
            {
                OnTokenValidated = context =>
                {
                    // برای client credentials بدون بررسی بیشتر بازگشت
                    var grantType = context.Principal?.FindFirst("grant_type")?.Value;
                    if (grantType == "client_credentials")
                    {
                        return Task.CompletedTask;
                    }

                    var userService = context.HttpContext.RequestServices.GetRequiredService<ICurrentUserService>();
                    var userId = context.Principal?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                    if (string.IsNullOrEmpty(userId))
                    {
                        context.Fail("Invalid token: User ID not found");
                        return Task.CompletedTask;
                    }

                    return Task.CompletedTask;
                }
            };
        });

        return services;
    }

    public static IServiceCollection AddOAuth2Configuration(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<OAuth2Settings>(configuration.GetSection("OAuth2Settings"));
        services.AddScoped<IOAuth2Service, OAuth2Service>();
        return services;
    }

    public static IServiceCollection AddFileUploadLimits(this IServiceCollection services)
    {
        services.Configure<FormOptions>(options =>
        {
            options.MultipartBodyLengthLimit = 100 * 1024 * 1024; // 100 MB
        });

        return services;
    }
}
