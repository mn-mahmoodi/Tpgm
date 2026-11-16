using Application.DTOs.Auth;
using Application.Interfaces.Auth;
using AutoMapper;
using Core.Entities;
using Core.Enums;
using Core.Exceptions;
using Core.Interfaces;
using Core.Specifications;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;          // ✅ اضافه شد برای FirstOrDefaultAsync و ToListAsync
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
    public class AuthService : IAuthService
    {
        private readonly UserManager<UserEntity> _userManager;
        private readonly SignInManager<UserEntity> _signInManager;
        private readonly IPermissionService _permissionService;
        private readonly IRefreshTokenRepository _refreshTokenRepository;
        private readonly IPeopleRepository _peopleRepository;
        private readonly JwtSettings _jwtSettings;
        private readonly ILogger<AuthService> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IMapper _mapper;
        private const string DEFAULT_CLIENT_ID = "internal";
        private readonly ILdapAuthenticationService _ldapAuthService;

        public IRepository<UserOrganizationUnitEntity, int> _userOrgUnitRepository { get; }

        public AuthService(
            UserManager<UserEntity> userManager,
            SignInManager<UserEntity> signInManager,
            IPermissionService permissionService,
            IRefreshTokenRepository refreshTokenRepository,
            IPeopleRepository peopleRepository,
            IRepository<UserOrganizationUnitEntity, int> userOrgUnitRepository,
            IOptions<JwtSettings> jwtSettings,
            IMapper mapper,
            ILdapAuthenticationService ldapAuthService,
            ILogger<AuthService> logger,
            IHttpContextAccessor httpContextAccessor)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _permissionService = permissionService;
            _refreshTokenRepository = refreshTokenRepository;
            _peopleRepository = peopleRepository;
            _userOrgUnitRepository = userOrgUnitRepository;
            _jwtSettings = jwtSettings.Value;
            _mapper = mapper;
            _ldapAuthService = ldapAuthService;
            _logger = logger;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<LoginResponseDto> LoginAsync(LoginRequestDto loginRequest)
        {
            var user = await _userManager.FindByNameAsync(loginRequest.Username);
            if (user == null)
                throw new BadRequestException("Invalid username or password.");
            if (!user.IsActive)
                throw new BadRequestException("Account is deactivated");

            bool isPasswordValid = false;
            if (user.AuthenticationType == AuthenticationType.LDAP)
            {
                // احراز هویت از طریق LDAP
                isPasswordValid = await _ldapAuthService.ValidateCredentialsAsync(loginRequest.Username, loginRequest.Password);
                if (!isPasswordValid)
                {
                    _logger.LogWarning("LDAP authentication failed for user: {Username}", loginRequest.Username);
                    throw new BadRequestException("Invalid username or password.");
                }
            }
            else
            {
                // احراز هویت داخلی (دیتابیس)
                isPasswordValid = await _userManager.CheckPasswordAsync(user, loginRequest.Password);
                if (!isPasswordValid)
                    throw new BadRequestException("Invalid username or password.");
            }

            user.LastLogin = DateTime.UtcNow;
            await _userManager.UpdateAsync(user);

            var token = await GenerateJwtTokenAsync(user);
            var refreshToken = await GenerateAndStoreRefreshTokenAsync(user.Id, DEFAULT_CLIENT_ID);
            var roles = await _userManager.GetRolesAsync(user);
            var allClaims = await _permissionService.GetAllUserClaimsAsync(user.Id);
            var permissions = allClaims.Select(c => c.Name).Distinct().ToList();
            var people = await _peopleRepository.GetPeopleByUserIdAsync(user.Id);

            var userDto = new UserDto
            {
                Id = user.Id,
                UserName = user.UserName!,
                Email = user.Email!,
                FirstName = people?.Name ?? "",
                LastName = people?.LastName ?? "",
                Roles = string.Join(",", roles),
                Permissions = permissions
            };

            return new LoginResponseDto
            {
                Token = token,
                RefreshToken = refreshToken,
                Expiration = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationMinutes),
                User = userDto
            };
        }

        public async Task<LoginResponseDto> RefreshTokenAsync(RefreshTokenRequestDto refreshTokenRequest)
        {
            var principal = GetPrincipalFromExpiredToken(refreshTokenRequest.Token);
            var username = principal.Identity?.Name;
            if (string.IsNullOrEmpty(username))
                throw new BadRequestException("Invalid token");

            var user = await _userManager.FindByNameAsync(username);
            if (user == null)
                throw new BadRequestException("Invalid refresh token");

            var tokenHash = HashRefreshToken(refreshTokenRequest.RefreshToken);
            var storedToken = await _refreshTokenRepository.Query()
                .FirstOrDefaultAsync(t => t.TokenHash == tokenHash &&
                                         t.UserId == user.Id &&
                                         t.ClientId == DEFAULT_CLIENT_ID &&
                                         !t.IsRevoked &&
                                         t.ExpiresAt > DateTime.UtcNow);

            if (storedToken == null)
                throw new BadRequestException("Invalid refresh token");

            storedToken.LastUsedAt = DateTime.UtcNow;
            storedToken.IsRevoked = true;
            storedToken.RevokedAt = DateTime.UtcNow;
            _refreshTokenRepository.Update(storedToken);

            var newToken = await GenerateJwtTokenAsync(user);
            var newRefreshToken = await GenerateAndStoreRefreshTokenAsync(user.Id, DEFAULT_CLIENT_ID);
            await _refreshTokenRepository.SaveChangesAsync();

            var roles = await _userManager.GetRolesAsync(user);
            var allClaims = await _permissionService.GetAllUserClaimsAsync(user.Id);
            var permissions = allClaims.Select(c => c.Name).Distinct().ToList();
            var people = await _peopleRepository.GetPeopleByUserIdAsync(user.Id);

            var userDto = new UserDto
            {
                Id = user.Id,
                UserName = user.UserName!,
                Email = user.Email!,
                FirstName = people?.Name ?? "",
                LastName = people?.LastName ?? "",
                Roles = string.Join(",", roles),
                Permissions = permissions
            };

            return new LoginResponseDto
            {
                Token = newToken,
                RefreshToken = newRefreshToken,
                Expiration = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationMinutes),
                User = userDto
            };
        }

        public async Task<bool> LogoutAsync(int userId)
        {
            var tokens = await _refreshTokenRepository.Query()
                .Where(t => t.UserId == userId && t.ClientId == DEFAULT_CLIENT_ID && !t.IsRevoked)
                .ToListAsync();

            foreach (var token in tokens)
            {
                token.IsRevoked = true;
                token.RevokedAt = DateTime.UtcNow;
                _refreshTokenRepository.Update(token);
            }
            await _refreshTokenRepository.SaveChangesAsync();

            _logger.LogInformation("User logged out: {UserId}. Revoked {Count} refresh tokens.", userId, tokens.Count);
            return true;
        }

        public async Task<UserDto> RegisterAsync(UserRegisterDto registerRequest)
        {
            if (registerRequest.Password != registerRequest.ConfirmPassword)
                throw new BadRequestException("Passwords do not match");
            if (await _userManager.FindByNameAsync(registerRequest.UserName) != null)
                throw new BadRequestException("Username already exists");
            if (await _userManager.FindByEmailAsync(registerRequest.Email) != null)
                throw new BadRequestException("Email already exists");

            var people = new PeopleEntity
            {
                Name = registerRequest.FirstName,
                LastName = registerRequest.LastName,
                Email = registerRequest.Email,
                CreatedById = 0
            };
            var createdPeople = await _peopleRepository.CreatePeopleAsync(people);

            var user = new UserEntity
            {
                UserName = registerRequest.UserName,
                Email = registerRequest.Email,
                PeopleId = createdPeople.Id,
                IsActive = true,
                CreatedById = 0
            };

            var result = await _userManager.CreateAsync(user, registerRequest.Password);
            if (!result.Succeeded)
            {
                await _peopleRepository.DeletePeopleAsync(createdPeople);
                throw new BadRequestException($"User creation failed: {string.Join(", ", result.Errors.Select(e => e.Description))}");
            }

            await _userManager.AddToRoleAsync(user, "User");
            var roles = await _userManager.GetRolesAsync(user);
            return new UserDto
            {
                Id = user.Id,
                UserName = user.UserName!,
                Email = user.Email!,
                FirstName = registerRequest.FirstName,
                LastName = registerRequest.LastName,
                Roles = string.Join(",", roles)
            };
        }

        public async Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null)
                throw new NotFoundException($"User with id '{userId}' was not found.");

            var result = await _userManager.ChangePasswordAsync(user, currentPassword, newPassword);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                throw new BadRequestException($"Password change failed: {errors}");
            }

            _logger.LogInformation("Password changed for user: {UserId}", userId);
            return true;
        }

        public Task<bool> ValidateTokenAsync(string token)
        {
            try
            {
                var tokenHandler = new JwtSecurityTokenHandler();
                var signingKey = Encoding.UTF8.GetBytes(_jwtSettings.Secret);

                var validationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(signingKey),
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidIssuer = _jwtSettings.Issuer,
                    ValidAudience = _jwtSettings.Audience,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero
                };

                if (!string.IsNullOrWhiteSpace(_jwtSettings.EncryptKey))
                {
                    var encryptionKey = GetEncryptionKeyBytes(_jwtSettings.EncryptKey);
                    validationParameters.TokenDecryptionKey = new SymmetricSecurityKey(encryptionKey);
                }

                tokenHandler.ValidateToken(token, validationParameters, out _);
                return Task.FromResult(true);
            }
            catch
            {
                return Task.FromResult(false);
            }
        }

        public async Task<IEnumerable<SessionDto>> GetActiveSessionsAsync(int userId, string? currentRefreshToken = null)
        {
            var sessions = await _refreshTokenRepository.Query()
                .Where(t => t.UserId == userId && !t.IsDeleted)
                .OrderByDescending(t => t.CreateDate)
                .ToListAsync();

            string? currentTokenHash = null;
            if (!string.IsNullOrEmpty(currentRefreshToken))
                currentTokenHash = HashRefreshToken(currentRefreshToken);

            return sessions.Select(t => new SessionDto
            {
                Id = t.Id,
                ClientId = t.ClientId,
                ClientName = GetClientDisplayName(t.ClientId),
                Scopes = t.Scopes,
                CreatedAt = t.CreateDate,
                ExpiresAt = t.ExpiresAt,
                IsRevoked = t.IsRevoked,
                RevokedAt = t.RevokedAt,
                IsCurrentSession = currentTokenHash != null && t.TokenHash == currentTokenHash,
                IpAddress = t.IpAddress,
                UserAgent = t.UserAgent,
                Platform = t.Platform,
                Browser = t.Browser,
                DeviceType = t.DeviceType,
                LastUsedAt = t.LastUsedAt
            });
        }

        public async Task<bool> RevokeSessionAsync(int userId, int sessionId)
        {
            var session = await _refreshTokenRepository.Query()
                .FirstOrDefaultAsync(t => t.Id == sessionId && t.UserId == userId && !t.IsDeleted);

            if (session == null)
            {
                _logger.LogWarning("Session not found or doesn't belong to user. SessionId: {SessionId}, UserId: {UserId}", sessionId, userId);
                return false;
            }

            if (session.IsRevoked)
            {
                _logger.LogInformation("Session already revoked. SessionId: {SessionId}", sessionId);
                return true;
            }

            session.IsRevoked = true;
            session.RevokedAt = DateTime.UtcNow;
            _refreshTokenRepository.Update(session);
            await _refreshTokenRepository.SaveChangesAsync();
            _logger.LogInformation("Session revoked. SessionId: {SessionId}, UserId: {UserId}", sessionId, userId);
            return true;
        }

        public async Task<int> RevokeAllOtherSessionsAsync(int userId, string currentRefreshToken)
        {
            var currentTokenHash = HashRefreshToken(currentRefreshToken);

            var sessionsToRevoke = await _refreshTokenRepository.Query()
                .Where(t => t.UserId == userId &&
                            t.TokenHash != currentTokenHash &&
                            !t.IsRevoked &&
                            !t.IsDeleted &&
                            t.ExpiresAt > DateTime.UtcNow)
                .ToListAsync();

            foreach (var session in sessionsToRevoke)
            {
                session.IsRevoked = true;
                session.RevokedAt = DateTime.UtcNow;
                _refreshTokenRepository.Update(session);
            }
            await _refreshTokenRepository.SaveChangesAsync();

            _logger.LogInformation("Revoked {Count} other sessions for user: {UserId}", sessionsToRevoke.Count, userId);
            return sessionsToRevoke.Count;
        }

        public async Task<List<string>> GetUserPermissionsAsync(int userId)
        {
            var systemClaims = await _permissionService.GetAllUserClaimsAsync(userId);
            return systemClaims.Select(c => c.Name).Distinct().OrderBy(p => p).ToList();
        }


        private async Task<string> GenerateJwtTokenAsync(UserEntity user)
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
            new Claim("userId", user.Id.ToString())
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
                expires: DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationMinutes),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private async Task<string> GenerateAndStoreRefreshTokenAsync(int userId, string clientId)
        {
            var token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
            var tokenHash = HashRefreshToken(token);
            var httpContext = _httpContextAccessor.HttpContext;
            var userAgent = httpContext?.Request.Headers["User-Agent"].ToString();
            var ipAddress = httpContext?.Connection.RemoteIpAddress?.ToString();

            var refreshToken = new OAuth2RefreshTokenEntity
            {
                TokenHash = tokenHash,
                ClientId = clientId,
                UserId = userId,
                Scopes = "read write",
                ExpiresAt = DateTime.UtcNow.AddDays(7),
                IsRevoked = false,
                IpAddress = ipAddress,
                UserAgent = userAgent
            };
            await _refreshTokenRepository.AddAsync(refreshToken);
            await _refreshTokenRepository.SaveChangesAsync();
            return token;
        }

        private string HashRefreshToken(string token)
        {
            using var sha256 = SHA256.Create();
            return Convert.ToBase64String(sha256.ComputeHash(Encoding.UTF8.GetBytes(token)));
        }

        private ClaimsPrincipal GetPrincipalFromExpiredToken(string token)
        {
            var signingKey = Encoding.UTF8.GetBytes(_jwtSettings.Secret);
            var tokenValidationParameters = new TokenValidationParameters
            {
                ValidateAudience = false,
                ValidateIssuer = false,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(signingKey),
                ValidateLifetime = false
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out var securityToken);
            if (securityToken is not JwtSecurityToken jwtSecurityToken ||
                !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
                throw new SecurityTokenException("Invalid token");
            return principal;
        }

        private byte[] GetEncryptionKeyBytes(string encryptKey)
        {
            using var sha256 = SHA256.Create();
            return sha256.ComputeHash(Encoding.UTF8.GetBytes(encryptKey));
        }

        private string? GetClientDisplayName(string clientId) => clientId switch
        {
            "internal" => "Web Application",
            "default_client" => "Default Client",
            _ => clientId
        };
    }
}