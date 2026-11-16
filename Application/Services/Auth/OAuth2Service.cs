using Application.DTOs.Auth;
using Application.Interfaces.Auth;
using Core.Entities;
using Core.Interfaces;
using Core.Specifications;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;          // اضافه شد
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services.Auth
{
    public class OAuth2Service : IOAuth2Service
    {
        private readonly IOAuth2ClientRepository _clientRepository;
        private readonly IRepository<OAuth2AuthorizationCodeEntity, int> _authCodeRepository;
        private readonly IRefreshTokenRepository _refreshTokenRepository;
        private readonly UserManager<UserEntity> _userManager;
        private readonly IPermissionService _permissionService;
        private readonly IPeopleRepository _peopleRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly JwtSettings _jwtSettings;
        private readonly OAuth2Settings _oauth2Settings;
        private readonly ILogger<OAuth2Service> _logger;

        public IRepository<UserOrganizationUnitEntity, int> _userOrgUnitRepository { get; }

        public OAuth2Service(
            IOAuth2ClientRepository clientRepository,
            IRepository<OAuth2AuthorizationCodeEntity, int> authCodeRepository,
            IRefreshTokenRepository refreshTokenRepository,
            UserManager<UserEntity> userManager,
            IPermissionService permissionService,
            IPeopleRepository peopleRepository,
            IRepository<UserOrganizationUnitEntity, int> userOrgUnitRepository,
            IHttpContextAccessor httpContextAccessor,
            IOptions<JwtSettings> jwtSettings,
            IOptions<OAuth2Settings> oauth2Settings,
            ILogger<OAuth2Service> logger)
        {
            _clientRepository = clientRepository;
            _authCodeRepository = authCodeRepository;
            _refreshTokenRepository = refreshTokenRepository;
            _userManager = userManager;
            _permissionService = permissionService;
            _peopleRepository = peopleRepository;
            _userOrgUnitRepository = userOrgUnitRepository;
            _httpContextAccessor = httpContextAccessor;
            _jwtSettings = jwtSettings.Value;
            _oauth2Settings = oauth2Settings.Value;
            _logger = logger;
        }

        public async Task<string> GenerateAuthorizationCodeAsync(
            string clientId,
            int userId,
            string redirectUri,
            string scopes,
            string? codeChallenge = null,
            string? codeChallengeMethod = null)
        {
            var client = await _clientRepository.GetByClientIdAsync(clientId);
            if (client == null || !client.IsActive)
                throw new UnauthorizedAccessException("Invalid client");

            if (!IsValidRedirectUri(client.RedirectUris, redirectUri))
                throw new UnauthorizedAccessException("Invalid redirect URI");

            var code = GenerateRandomString(32);
            var expiresAt = DateTime.UtcNow.AddMinutes(_oauth2Settings.AuthorizationCodeExpirationMinutes);

            var authCode = new OAuth2AuthorizationCodeEntity
            {
                Code = code,
                ClientId = clientId,
                UserId = userId,
                RedirectUri = redirectUri,
                Scopes = scopes,
                CodeChallenge = codeChallenge,
                CodeChallengeMethod = codeChallengeMethod,
                ExpiresAt = expiresAt,
                IsUsed = false
            };

            await _authCodeRepository.AddAsync(authCode);
            await _authCodeRepository.SaveChangesAsync();

            _logger.LogInformation("Authorization code generated for client: {ClientId}, user: {UserId}", clientId, userId);
            return code;
        }

        public async Task<OAuth2TokenResponse> ExchangeAuthorizationCodeAsync(
            string code,
            string clientId,
            string? clientSecret,
            string redirectUri,
            string? codeVerifier = null)
        {
            var authCode = await _authCodeRepository.Query()
                .FirstOrDefaultAsync(c => c.Code == code && !c.IsUsed);

            if (authCode == null || authCode.ExpiresAt < DateTime.UtcNow)
                throw new UnauthorizedAccessException("Invalid or expired authorization code");

            var client = await _clientRepository.GetByClientIdAsync(clientId);
            if (client == null || !client.IsActive || authCode.ClientId != clientId)
                throw new UnauthorizedAccessException("Invalid client");

            if (!string.IsNullOrEmpty(clientSecret))
            {
                var isValid = await _clientRepository.ValidateClientSecretAsync(clientId, clientSecret);
                if (!isValid)
                    throw new UnauthorizedAccessException("Invalid client credentials");
            }

            if (authCode.RedirectUri != redirectUri)
                throw new UnauthorizedAccessException("Invalid redirect URI");

            if (client.RequirePkce && !string.IsNullOrEmpty(authCode.CodeChallenge))
            {
                if (string.IsNullOrEmpty(codeVerifier))
                    throw new UnauthorizedAccessException("Code verifier is required");

                if (!ValidatePkce(codeVerifier, authCode.CodeChallenge, authCode.CodeChallengeMethod))
                    throw new UnauthorizedAccessException("Invalid code verifier");
            }

            authCode.IsUsed = true;
            authCode.UsedAt = DateTime.UtcNow;
            _authCodeRepository.Update(authCode);

            var user = await _userManager.FindByIdAsync(authCode.UserId.ToString());
            if (user == null || !user.IsActive)
                throw new UnauthorizedAccessException("User not found or inactive");

            var tokenLifetime = client.AccessTokenLifetimeMinutes ?? _oauth2Settings.AccessTokenExpirationMinutes;
            var accessToken = await GenerateAccessTokenAsync(user, clientId, authCode.Scopes, tokenLifetime);
            var refreshToken = await GenerateRefreshTokenAsync(clientId, authCode.UserId, authCode.Scopes, _httpContextAccessor.HttpContext);

            await _authCodeRepository.SaveChangesAsync();

            _logger.LogInformation("Authorization code exchanged for tokens. Client: {ClientId}, User: {UserId}", clientId, authCode.UserId);

            return new OAuth2TokenResponse
            {
                AccessToken = accessToken,
                TokenType = "Bearer",
                ExpiresIn = tokenLifetime * 60,
                RefreshToken = refreshToken,
                Scope = authCode.Scopes
            };
        }

        public async Task<OAuth2TokenResponse> IssueClientCredentialsTokenAsync(
            string clientId,
            string clientSecret,
            string scopes)
        {
            var client = await _clientRepository.GetByClientIdAsync(clientId);
            if (client == null || !client.IsActive)
                throw new UnauthorizedAccessException("Invalid client");

            var isValid = await _clientRepository.ValidateClientSecretAsync(clientId, clientSecret);
            if (!isValid)
                throw new UnauthorizedAccessException("Invalid client credentials");

            if (!client.AllowedGrantTypes.Contains("client_credentials"))
                throw new UnauthorizedAccessException("Client credentials grant not allowed for this client");

            if (!AreScopesValid(client.AllowedScopes, scopes))
                throw new UnauthorizedAccessException("Invalid scopes");

            var tokenLifetime = client.AccessTokenLifetimeMinutes ?? _oauth2Settings.AccessTokenExpirationMinutes;
            var accessToken = GenerateClientCredentialsToken(clientId, scopes, tokenLifetime);

            _logger.LogInformation("Client credentials token issued for client: {ClientId}", clientId);

            return new OAuth2TokenResponse
            {
                AccessToken = accessToken,
                TokenType = "Bearer",
                ExpiresIn = tokenLifetime * 60,
                Scope = scopes
            };
        }

        public async Task<OAuth2TokenResponse> RefreshTokenAsync(
            string refreshToken,
            string clientId,
            string? clientSecret)
        {
            var tokenHash = HashToken(refreshToken);
            var storedToken = await _refreshTokenRepository.Query()
                .FirstOrDefaultAsync(t => t.TokenHash == tokenHash && !t.IsRevoked);

            if (storedToken == null || storedToken.ExpiresAt < DateTime.UtcNow)
                throw new UnauthorizedAccessException("Invalid or expired refresh token");

            if (storedToken.ClientId != clientId)
                throw new UnauthorizedAccessException("Invalid client for refresh token");

            if (!string.IsNullOrEmpty(clientSecret))
            {
                var isValid = await _clientRepository.ValidateClientSecretAsync(clientId, clientSecret);
                if (!isValid)
                    throw new UnauthorizedAccessException("Invalid client credentials");
            }

            UserEntity? user = null;
            if (storedToken.UserId.HasValue)
            {
                user = await _userManager.FindByIdAsync(storedToken.UserId.Value.ToString());
                if (user == null || !user.IsActive)
                    throw new UnauthorizedAccessException("User not found or inactive");
            }

            var client = await _clientRepository.GetByClientIdAsync(clientId);
            var tokenLifetime = client?.AccessTokenLifetimeMinutes ?? _oauth2Settings.AccessTokenExpirationMinutes;

            string newAccessToken;
            if (user != null)
                newAccessToken = await GenerateAccessTokenAsync(user, clientId, storedToken.Scopes, tokenLifetime);
            else
                newAccessToken = GenerateClientCredentialsToken(clientId, storedToken.Scopes, tokenLifetime);

            var newRefreshToken = await GenerateRefreshTokenAsync(clientId, storedToken.UserId, storedToken.Scopes, _httpContextAccessor.HttpContext);

            storedToken.LastUsedAt = DateTime.UtcNow;
            storedToken.IsRevoked = true;
            storedToken.RevokedAt = DateTime.UtcNow;
            _refreshTokenRepository.Update(storedToken);
            await _refreshTokenRepository.SaveChangesAsync();

            _logger.LogInformation("Refresh token used. Client: {ClientId}, User: {UserId}", clientId, storedToken.UserId);

            return new OAuth2TokenResponse
            {
                AccessToken = newAccessToken,
                TokenType = "Bearer",
                ExpiresIn = tokenLifetime * 60,
                RefreshToken = newRefreshToken,
                Scope = storedToken.Scopes
            };
        }

        public async Task<OAuth2TokenResponse> IssuePasswordTokenAsync(
            string clientId,
            string? clientSecret,
            string username,
            string password,
            string? scope = null)
        {
            var client = await _clientRepository.GetByClientIdAsync(clientId);
            if (client == null || !client.IsActive)
                throw new UnauthorizedAccessException("Invalid client");

            if (!string.IsNullOrEmpty(clientSecret))
            {
                var isValid = await _clientRepository.ValidateClientSecretAsync(clientId, clientSecret);
                if (!isValid)
                    throw new UnauthorizedAccessException("Invalid client credentials");
            }

            if (!client.AllowedGrantTypes.Contains("password"))
                throw new UnauthorizedAccessException("Password grant not allowed for this client");

            var requestedScopes = scope ?? client.AllowedScopes;
            if (!AreScopesValid(client.AllowedScopes, requestedScopes))
                throw new UnauthorizedAccessException("Invalid scopes");

            var user = await _userManager.FindByNameAsync(username);
            if (user == null || !await _userManager.CheckPasswordAsync(user, password))
                throw new UnauthorizedAccessException("Invalid username or password");

            if (!user.IsActive)
                throw new UnauthorizedAccessException("User account is inactive");

            user.LastLogin = DateTime.UtcNow;
            await _userManager.UpdateAsync(user);

            var tokenLifetime = client.AccessTokenLifetimeMinutes ?? _oauth2Settings.AccessTokenExpirationMinutes;
            var accessToken = await GenerateAccessTokenAsync(user, clientId, requestedScopes, tokenLifetime);
            var refreshToken = await GenerateRefreshTokenAsync(clientId, user.Id, requestedScopes, _httpContextAccessor.HttpContext);

            _logger.LogInformation("Password grant token issued. Client: {ClientId}, User: {UserId}", clientId, user.Id);

            return new OAuth2TokenResponse
            {
                AccessToken = accessToken,
                TokenType = "Bearer",
                ExpiresIn = tokenLifetime * 60,
                RefreshToken = refreshToken,
                Scope = requestedScopes
            };
        }

        public async Task<bool> RevokeRefreshTokenAsync(string refreshToken)
        {
            var tokenHash = HashToken(refreshToken);
            var storedToken = await _refreshTokenRepository.Query()
                .FirstOrDefaultAsync(t => t.TokenHash == tokenHash && !t.IsRevoked);

            if (storedToken == null)
                return false;

            storedToken.IsRevoked = true;
            storedToken.RevokedAt = DateTime.UtcNow;
            _refreshTokenRepository.Update(storedToken);
            await _refreshTokenRepository.SaveChangesAsync();

            _logger.LogInformation("Refresh token revoked. Client: {ClientId}", storedToken.ClientId);
            return true;
        }

        public async Task<bool> ValidateClientAsync(string clientId, string? clientSecret = null)
        {
            var client = await _clientRepository.GetByClientIdAsync(clientId);
            if (client == null || !client.IsActive)
                return false;

            if (!string.IsNullOrEmpty(clientSecret))
                return await _clientRepository.ValidateClientSecretAsync(clientId, clientSecret);

            return true;
        }

        #region Private Helper Methods

        private async Task<string> GenerateAccessTokenAsync(UserEntity user, string clientId, string scopes, int expirationMinutes)
        {
            var roles = await _userManager.GetRolesAsync(user);
            var systemClaims = await _permissionService.GetAllUserClaimsAsync(user.Id);
            var people = await _peopleRepository.GetPeopleByUserIdAsync(user.Id);
            var fullName = people != null ? $"{people.Name} {people.LastName}" : "";

            // ⭐ دریافت واحد سازمانی اصلی کاربر
            var primaryOrgUnitId = await _userOrgUnitRepository.Query()
                .Where(u => u.UserId == user.Id && u.IsPrimary && !u.IsDeleted)
                .Select(u => (int?)u.OrganizationUnitId)
                .FirstOrDefaultAsync();

            var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.UserName ?? ""),
            new Claim(ClaimTypes.Email, user.Email ?? ""),
            new Claim("fullName", fullName),
            new Claim("client_id", clientId),
            new Claim("scope", scopes)
        };

            // ⭐ افزودن Claim واحد سازمانی (در صورت وجود)
            if (primaryOrgUnitId.HasValue)
            {
                claims.Add(new Claim("PrimaryOrgUnitId", primaryOrgUnitId.Value.ToString()));
            }

            foreach (var role in roles)
                claims.Add(new Claim(ClaimTypes.Role, role));
            foreach (var claim in systemClaims)
                claims.Add(new Claim("Claim", claim.Code.ToString()));

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Secret));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(
                issuer: _jwtSettings.Issuer,
                audience: _jwtSettings.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(expirationMinutes),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private string GenerateClientCredentialsToken(string clientId, string scopes, int expirationMinutes)
        {
            var claims = new List<Claim>
            {
                new Claim("client_id", clientId),
                new Claim("scope", scopes),
                new Claim("grant_type", "client_credentials")
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Secret));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(
                issuer: _jwtSettings.Issuer,
                audience: _jwtSettings.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(expirationMinutes),
                signingCredentials: creds);
            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private async Task<string> GenerateRefreshTokenAsync(string clientId, int? userId, string scopes, HttpContext? httpContext)
        {
            var token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
            var tokenHash = HashToken(token);
            var expiresAt = DateTime.UtcNow.AddDays(_oauth2Settings.RefreshTokenExpirationDays);

            // دریافت اطلاعات از HttpContext بدون استفاده از UserAgentParser
            var userAgent = httpContext?.Request.Headers["User-Agent"].ToString();
            var ipAddress = httpContext?.Connection.RemoteIpAddress?.ToString();
            var platform = ExtractPlatform(userAgent);
            var browser = ExtractBrowser(userAgent);
            var deviceType = ExtractDeviceType(userAgent);

            var refreshToken = new OAuth2RefreshTokenEntity
            {
                TokenHash = tokenHash,
                ClientId = clientId,
                UserId = userId,
                Scopes = scopes,
                ExpiresAt = expiresAt,
                IsRevoked = false,
                IpAddress = ipAddress,
                UserAgent = userAgent,
                Platform = platform,
                Browser = browser,
                DeviceType = deviceType
            };

            await _refreshTokenRepository.AddAsync(refreshToken);
            await _refreshTokenRepository.SaveChangesAsync();
            return token;
        }

        // متدهای کمکی ساده برای استخراج اطلاعات از User-Agent (بدون وابستگی خارجی)
        private static string ExtractPlatform(string? userAgent)
        {
            if (string.IsNullOrEmpty(userAgent)) return "Unknown";
            if (userAgent.Contains("Windows")) return "Windows";
            if (userAgent.Contains("Mac")) return "Mac";
            if (userAgent.Contains("Linux")) return "Linux";
            if (userAgent.Contains("Android")) return "Android";
            if (userAgent.Contains("iOS")) return "iOS";
            return "Other";
        }

        private static string ExtractBrowser(string? userAgent)
        {
            if (string.IsNullOrEmpty(userAgent)) return "Unknown";
            if (userAgent.Contains("Edg")) return "Edge";
            if (userAgent.Contains("Chrome")) return "Chrome";
            if (userAgent.Contains("Firefox")) return "Firefox";
            if (userAgent.Contains("Safari")) return "Safari";
            if (userAgent.Contains("Opera")) return "Opera";
            return "Other";
        }

        private static string ExtractDeviceType(string? userAgent)
        {
            if (string.IsNullOrEmpty(userAgent)) return "Desktop";
            if (userAgent.Contains("Mobile")) return "Mobile";
            if (userAgent.Contains("Tablet")) return "Tablet";
            return "Desktop";
        }

        private string GenerateRandomString(int length)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789-._~";
            var random = new Random();
            return new string(Enumerable.Repeat(chars, length)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        private string HashToken(string token)
        {
            using var sha256 = SHA256.Create();
            return Convert.ToBase64String(sha256.ComputeHash(Encoding.UTF8.GetBytes(token)));
        }

        private bool IsValidRedirectUri(string allowedUris, string redirectUri)
        {
            if (string.IsNullOrWhiteSpace(allowedUris))
                return false;

            var uris = allowedUris.Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(u => u.Trim())
                .ToList();
            return uris.Contains(redirectUri);
        }

        private bool AreScopesValid(string allowedScopes, string requestedScopes)
        {
            if (string.IsNullOrWhiteSpace(requestedScopes))
                return true;

            var allowed = allowedScopes.Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(s => s.Trim())
                .ToHashSet();

            var requested = requestedScopes.Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(s => s.Trim())
                .ToList();

            return requested.All(s => allowed.Contains(s));
        }

        private bool ValidatePkce(string codeVerifier, string codeChallenge, string? codeChallengeMethod)
        {
            if (string.IsNullOrEmpty(codeChallenge) || string.IsNullOrEmpty(codeVerifier))
                return false;

            if (codeChallengeMethod == "S256")
            {
                using var sha256 = SHA256.Create();
                var verifierBytes = Encoding.UTF8.GetBytes(codeVerifier);
                var hashBytes = sha256.ComputeHash(verifierBytes);
                var base64Hash = Convert.ToBase64String(hashBytes)
                    .TrimEnd('=')
                    .Replace('+', '-')
                    .Replace('/', '_');
                return base64Hash == codeChallenge;
            }
            else if (codeChallengeMethod == "plain")
            {
                return codeVerifier == codeChallenge;
            }
            return false;
        }

        #endregion
    }
}