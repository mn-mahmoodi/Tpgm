using Core.Specifications;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Configurations
{
    /// <summary>
    /// Extension methods for configuring OAuth2 services
    /// </summary>
    public static class OAuth2ConfigurationExtensions
    {
        /// <summary>
        /// Adds OAuth2 configuration to the service collection
        /// </summary>
        /// <param name="services">The service collection</param>
        /// <param name="configuration">The configuration instance</param>
        /// <param name="configurationSectionName">The name of the configuration section (default: "OAuth2Settings")</param>
        /// <returns>The service collection for chaining</returns>
        public static IServiceCollection AddOAuth2Configuration(
            this IServiceCollection services,
            IConfiguration configuration,
            string configurationSectionName = "OAuth2Settings")
        {
            if (services == null)
                throw new ArgumentNullException(nameof(services));
            if (configuration == null)
                throw new ArgumentNullException(nameof(configuration));

            // Get OAuth2 settings from configuration
            var oauth2SettingsSection = configuration.GetSection(configurationSectionName);
            var oauth2Settings = oauth2SettingsSection.Exists()
                ? oauth2SettingsSection.Get<OAuth2Settings>() ?? new OAuth2Settings()
                : new OAuth2Settings();

            // Configure OAuth2 settings as options
            services.Configure<OAuth2Settings>(oauth2SettingsSection);

            // If AuthorizationServerUrl is not set, try to infer from current request
            if (string.IsNullOrWhiteSpace(oauth2Settings.AuthorizationServerUrl))
            {
                // This will be set at runtime if needed
                oauth2Settings.AuthorizationServerUrl = "https://localhost:5001"; // Default fallback
            }

            return services;
        }
    }
}

