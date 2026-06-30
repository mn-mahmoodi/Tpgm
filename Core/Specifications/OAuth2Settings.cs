namespace Core.Specifications
{
    /// <summary>
    /// Configuration settings for OAuth2 authorization server
    /// </summary>
    public class OAuth2Settings
    {
        /// <summary>
        /// Authorization server base URL
        /// </summary>
        public string AuthorizationServerUrl { get; set; } = string.Empty;

        /// <summary>
        /// Default access token expiration time in minutes
        /// </summary>
        public int AccessTokenExpirationMinutes { get; set; } = 60;

        /// <summary>
        /// Default refresh token expiration time in days
        /// </summary>
        public int RefreshTokenExpirationDays { get; set; } = 30;

        /// <summary>
        /// Authorization code expiration time in minutes
        /// </summary>
        public int AuthorizationCodeExpirationMinutes { get; set; } = 10;

        /// <summary>
        /// Whether to require PKCE (Proof Key for Code Exchange) for authorization code flow
        /// </summary>
        public bool RequirePkce { get; set; } = true;

        /// <summary>
        /// Allowed redirect URIs (comma-separated) - used for validation
        /// </summary>
        public string AllowedRedirectUris { get; set; } = string.Empty;

        /// <summary>
        /// Default scopes available in the system
        /// </summary>
        public string DefaultScopes { get; set; } = "read write";
    }
}

