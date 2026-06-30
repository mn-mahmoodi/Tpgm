namespace Application.Interfaces.Auth
{
    /// <summary>
    /// OAuth2 service interface for handling OAuth2 flows
    /// </summary>
    public interface IOAuth2Service
    {
        /// <summary>
        /// Generates an authorization code for authorization code flow
        /// </summary>
        Task<string> GenerateAuthorizationCodeAsync(
            string clientId,
            int userId,
            string redirectUri,
            string scopes,
            string? codeChallenge = null,
            string? codeChallengeMethod = null);

        /// <summary>
        /// Exchanges authorization code for access token
        /// </summary>
        Task<OAuth2TokenResponse> ExchangeAuthorizationCodeAsync(
            string code,
            string clientId,
            string? clientSecret,
            string redirectUri,
            string? codeVerifier = null);

        /// <summary>
        /// Issues access token for client credentials flow
        /// </summary>
        Task<OAuth2TokenResponse> IssueClientCredentialsTokenAsync(
            string clientId,
            string clientSecret,
            string scopes);

        /// <summary>
        /// Refreshes access token using refresh token
        /// </summary>
        Task<OAuth2TokenResponse> RefreshTokenAsync(
            string refreshToken,
            string clientId,
            string? clientSecret);

        /// <summary>
        /// Revokes a refresh token
        /// </summary>
        Task<bool> RevokeRefreshTokenAsync(string refreshToken);

        /// <summary>
        /// Issues access token for password grant (Resource Owner Password Credentials)
        /// </summary>
        Task<OAuth2TokenResponse> IssuePasswordTokenAsync(
            string clientId,
            string? clientSecret,
            string username,
            string password,
            string? scope = null);

        /// <summary>
        /// Validates client credentials
        /// </summary>
        Task<bool> ValidateClientAsync(string clientId, string? clientSecret = null);
    }

    /// <summary>
    /// OAuth2 token response model
    /// </summary>
    public class OAuth2TokenResponse
    {
        public string AccessToken { get; set; } = string.Empty;
        public string TokenType { get; set; } = "Bearer";
        public int ExpiresIn { get; set; }
        public string? RefreshToken { get; set; }
        public string? Scope { get; set; }
    }
}

