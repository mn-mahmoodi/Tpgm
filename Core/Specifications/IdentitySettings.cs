namespace Core.Specifications
{
    /// <summary>
    /// Configuration settings for ASP.NET Core Identity
    /// </summary>
    public class IdentitySettings
    {
        // Password Settings
        public bool PasswordRequireDigit { get; set; } = true;
        public int PasswordRequiredLength { get; set; } = 6;
        public bool PasswordRequireNonAlphanumeric { get; set; } = false;
        public bool PasswordRequireUppercase { get; set; } = false;
        public bool PasswordRequireLowercase { get; set; } = false;

        // User Settings
        public bool RequireUniqueEmail { get; set; } = true;

        // SignIn Settings
        public bool RequireConfirmedEmail { get; set; } = false;
        public bool RequireConfirmedPhoneNumber { get; set; } = false;

        // Lockout Settings
        public int MaxFailedAccessAttempts { get; set; } = 5;
        public int DefaultLockoutTimeSpanMinutes { get; set; } = 5;
        public bool AllowedForNewUsers { get; set; } = true;
    }
}

