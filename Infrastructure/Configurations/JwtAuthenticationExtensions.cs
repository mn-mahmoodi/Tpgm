using Core.Entities;
using Core.Exceptions;
using Core.Specifications;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using System.Linq;
using System.Net;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace Infrastructure.Configurations
{
    public static class JwtAuthenticationExtensions
    {
        /// <summary>
        /// Adds JWT authentication configuration to the service collection.
        /// </summary>
        /// <param name="services">The service collection.</param>
        /// <param name="configuration">The configuration instance.</param>
        /// <param name="configurationSectionName">The name of the configuration section (default: "JwtSettings").</param>
        /// <returns>The service collection for chaining.</returns>
        /// <exception cref="InvalidOperationException">Thrown when JWT settings are missing or invalid.</exception>
        public static IServiceCollection AddJwtAuthentication(
            this IServiceCollection services,
            IConfiguration configuration,
            string configurationSectionName = "JwtSettings")
        {
            if (services == null)
                throw new ArgumentNullException(nameof(services));
            if (configuration == null)
                throw new ArgumentNullException(nameof(configuration));

            // Get and validate JWT settings section
            var jwtSettingsSection = configuration.GetSection(configurationSectionName);
            if (!jwtSettingsSection.Exists())
            {
                throw new InvalidOperationException(
                    $"JWT configuration section '{configurationSectionName}' is missing from appsettings.json");
            }

            // Configure JWT settings as options
            services.Configure<JwtSettings>(jwtSettingsSection);

            // Get JWT settings instance for validation
            var jwtSettings = jwtSettingsSection.Get<JwtSettings>();
            if (jwtSettings == null)
            {
                throw new InvalidOperationException(
                    $"Failed to bind JWT settings from configuration section '{configurationSectionName}'");
            }

            // Validate required JWT settings
            ValidateJwtSettings(jwtSettings);

            // Configure authentication
            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                var secretKey = Encoding.UTF8.GetBytes(jwtSettings.Secret);
                
                // NOTE: JWT encryption disabled - tokens are now standard signed JWTs
                // This allows the frontend to decode the token payload directly

                var validationParameters = new TokenValidationParameters
                {
                    ClockSkew = TimeSpan.Zero, // Remove delay for token expiration
                    RequireSignedTokens = true,

                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(secretKey),

                    RequireExpirationTime = true,
                    ValidateLifetime = true,

                    ValidateAudience = true,
                    ValidAudience = jwtSettings.Audience,

                    ValidateIssuer = true,
                    ValidIssuer = jwtSettings.Issuer
                };

                options.RequireHttpsMetadata = false;
                options.SaveToken = true;
                options.TokenValidationParameters = validationParameters;

                // Configure JWT Bearer events
                options.Events = new JwtBearerEvents
                {
                    OnAuthenticationFailed = context =>
                    {
                        var logger = context.HttpContext.RequestServices.GetRequiredService<ILoggerFactory>()
                            .CreateLogger("JwtAuthentication");
                        
                        if (context.Exception != null)
                        {
                            logger.LogError(context.Exception, 
                                "JWT authentication failed. Exception: {ExceptionType}, Message: {Message}, StackTrace: {StackTrace}",
                                context.Exception.GetType().Name,
                                context.Exception.Message,
                                context.Exception.StackTrace);
                            
                            // Log inner exception if present
                            if (context.Exception.InnerException != null)
                            {
                                logger.LogError(context.Exception.InnerException,
                                    "JWT authentication failed - Inner Exception: {ExceptionType}, Message: {Message}",
                                    context.Exception.InnerException.GetType().Name,
                                    context.Exception.InnerException.Message);
                            }
                            
                            context.Fail("Authentication failed.");
                        }
                        else
                        {
                            logger.LogWarning("JWT authentication failed but no exception was provided");
                        }

                        return Task.CompletedTask;
                    },

                    OnTokenValidated = async context =>
                    {
                        var logger = context.HttpContext.RequestServices.GetRequiredService<ILoggerFactory>()
                            .CreateLogger("JwtAuthentication");
                        
                        try
                        {
                            var userManager = context.HttpContext.RequestServices.GetRequiredService<UserManager<UserEntity>>();

                            var claimsIdentity = context.Principal?.Identity as ClaimsIdentity;
                            if (claimsIdentity?.Claims?.Any() != true)
                            {
                                logger.LogWarning("Token validation failed: Token has no claims");
                                context.Fail("This token has no claims.");
                                return;
                            }

                            // Log all claims for debugging
                            var allClaims = claimsIdentity.Claims.Select(c => $"{c.Type}={c.Value}").ToList();
                            logger.LogDebug("Token claims: {Claims}", string.Join(", ", allClaims));

                            // Get user ID from claims using extension method
                            var userIdClaim = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier);
                            if (userIdClaim == null || string.IsNullOrWhiteSpace(userIdClaim.Value))
                            {
                                logger.LogWarning("Token validation failed: NameIdentifier claim not found. Available claims: {Claims}", string.Join(", ", allClaims));
                                context.Fail("Invalid user identifier in token.");
                                return;
                            }

                            if (!int.TryParse(userIdClaim.Value, out var userId) || userId == 0)
                            {
                                logger.LogWarning("Token validation failed: Invalid user identifier '{UserId}' in token", userIdClaim.Value);
                                context.Fail("Invalid user identifier in token.");
                                return;
                            }

                            logger.LogDebug("Token validation: Looking up user {UserId}", userId);

                            // Get user from database using Identity
                            // Use AsNoTracking query to avoid entity tracking issues
                            var dbContext = context.HttpContext.RequestServices.GetRequiredService<Infrastructure.Data.AppDbContext>();
                            var user = await dbContext.Users
                                .AsNoTracking()  // ✅ Don't track to avoid concurrency issues
                                .FirstOrDefaultAsync(u => u.Id == userId);
                            
                            if (user == null)
                            {
                                logger.LogWarning("Token validation failed: User {UserId} not found in database", userId);
                                context.Fail("User not found.");
                                return;
                            }

                            // Validate user is active
                            if (!user.IsActive)
                            {
                                logger.LogWarning("Token validation failed: User {UserId} is not active", userId);
                                context.Fail("User is not active.");
                                return;
                            }

                            // ✅ REMOVED: Don't update LastLogin on every request
                            // LastLogin should only be updated during actual login
                            // Updating on every request causes:
                            // 1. Performance issues (database write per request)
                            // 2. Concurrency exceptions with tracked entities
                            // 3. Unnecessary database load
                            
                            logger.LogDebug("Token validation successful for user {UserId}", userId);
                        }
                        catch (Exception ex)
                        {
                            logger.LogError(ex, "Token validation error occurred: {Message}", ex.Message);
                            context.Fail($"Token validation error: {ex.Message}");
                        }
                    },

                    OnChallenge = context =>
                    {
                        if (context.AuthenticateFailure != null)
                        {
                            var logger = context.HttpContext.RequestServices.GetRequiredService<ILoggerFactory>()
                                .CreateLogger("JwtAuthentication");
                            logger.LogWarning(context.AuthenticateFailure, "JWT authentication challenge failed");
                        }

                        // Let the pipeline return 401 without throwing
                        return Task.CompletedTask;
                    },

                    OnMessageReceived = context =>
                    {
                        // Handle token extraction from query string (useful for SignalR/WebSocket scenarios)
                        var accessToken = context.Request.Query["access_token"];
                        var path = context.HttpContext.Request.Path;

                        if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/api"))
                        {
                            context.Token = accessToken;
                        }

                        return Task.CompletedTask;
                    }
                };
            });

            return services;
        }

        /// <summary>
        /// Validates that all required JWT settings are present and valid.
        /// </summary>
        /// <param name="settings">The JWT settings to validate.</param>
        /// <exception cref="InvalidOperationException">Thrown when settings are invalid.</exception>
        private static void ValidateJwtSettings(JwtSettings settings)
        {
            if (string.IsNullOrWhiteSpace(settings.Secret))
            {
                throw new InvalidOperationException(
                    "JWT Secret is required and cannot be empty. Please configure it in appsettings.json");
            }

            if (settings.Secret.Length < 32)
            {
                throw new InvalidOperationException(
                    "JWT Secret must be at least 32 characters long for security purposes.");
            }

            if (string.IsNullOrWhiteSpace(settings.Issuer))
            {
                throw new InvalidOperationException(
                    "JWT Issuer is required and cannot be empty. Please configure it in appsettings.json");
            }

            if (string.IsNullOrWhiteSpace(settings.Audience))
            {
                throw new InvalidOperationException(
                    "JWT Audience is required and cannot be empty. Please configure it in appsettings.json");
            }

            if (settings.ExpirationMinutes <= 0)
            {
                throw new InvalidOperationException(
                    "JWT ExpirationMinutes must be greater than 0. Please configure it in appsettings.json");
            }

            // Validate encryption key length if provided
            if (!string.IsNullOrWhiteSpace(settings.EncryptKey) && settings.EncryptKey.Length < 32)
            {
                throw new InvalidOperationException(
                    "JWT EncryptKey must be at least 32 characters long if provided.");
            }
        }
    }
}

