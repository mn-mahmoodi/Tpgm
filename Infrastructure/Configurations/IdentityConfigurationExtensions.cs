using Core.Entities;
using Core.Specifications;
using Infrastructure.Data;
using Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Configurations
{
    public static class IdentityConfigurationExtensions
    {
        /// <summary>
        /// Adds ASP.NET Core Identity configuration to the service collection.
        /// </summary>
        /// <param name="services">The service collection.</param>
        /// <param name="configuration">The configuration instance.</param>
        /// <param name="configurationSectionName">The name of the configuration section (default: "IdentitySettings").</param>
        /// <returns>The service collection for chaining.</returns>
        public static IServiceCollection AddCustomIdentity(
            this IServiceCollection services,
            IConfiguration configuration,
            string configurationSectionName = "IdentitySettings")
        {
            if (services == null)
                throw new ArgumentNullException(nameof(services));
            if (configuration == null)
                throw new ArgumentNullException(nameof(configuration));

            // Get Identity settings from configuration (optional)
            var identitySettingsSection = configuration.GetSection(configurationSectionName);
            var identitySettings = identitySettingsSection.Exists()
                ? identitySettingsSection.Get<IdentitySettings>() ?? new IdentitySettings()
                : new IdentitySettings();

            // Configure Identity settings as options
            services.Configure<IdentitySettings>(identitySettingsSection);

            // Add Identity services
            services.AddIdentity<UserEntity, RoleEntity>(identityOptions =>
            {
                // Password Settings
                identityOptions.Password.RequireDigit = identitySettings.PasswordRequireDigit;
                identityOptions.Password.RequiredLength = identitySettings.PasswordRequiredLength;
                identityOptions.Password.RequireNonAlphanumeric = identitySettings.PasswordRequireNonAlphanumeric;
                identityOptions.Password.RequireUppercase = identitySettings.PasswordRequireUppercase;
                identityOptions.Password.RequireLowercase = identitySettings.PasswordRequireLowercase;

                // User Settings
                identityOptions.User.RequireUniqueEmail = identitySettings.RequireUniqueEmail;

                // SignIn Settings
                identityOptions.SignIn.RequireConfirmedEmail = identitySettings.RequireConfirmedEmail;
                identityOptions.SignIn.RequireConfirmedPhoneNumber = identitySettings.RequireConfirmedPhoneNumber;

                // Lockout Settings
                identityOptions.Lockout.MaxFailedAccessAttempts = identitySettings.MaxFailedAccessAttempts;
                identityOptions.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(identitySettings.DefaultLockoutTimeSpanMinutes);
                identityOptions.Lockout.AllowedForNewUsers = identitySettings.AllowedForNewUsers;
            })
            .AddUserStore<UserAccessUserStore>()
            .AddRoleStore<RoleStore<RoleEntity, AppDbContext, int>>()
            .AddDefaultTokenProviders();

            return services;
        }
    }
}

