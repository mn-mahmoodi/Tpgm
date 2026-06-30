using Api.Controllers;
using Application.DTOs.Auth;
using Application.Interfaces.Auth;
using Application.Interfaces.Common;
using Core.Entities;
using Core.Exceptions;
using Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IOAuth2Service _oauth2Service;
        private readonly ICurrentUserService _currentUserService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(
            IAuthService authService,
            IOAuth2Service oauth2Service,
            ICurrentUserService currentUserService,
            ILogger<AuthController> logger)
        {
            _authService = authService;
            _oauth2Service = oauth2Service;
            _currentUserService = currentUserService;
            _logger = logger;
        }

        /// <summary>
        /// Traditional login endpoint (backward compatible)
        /// POST /api/auth/login
        /// </summary>
        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<ActionResult<LoginResponseDto>> Login([FromBody] LoginRequestDto loginRequest)
        {
            try
            {
                if (string.IsNullOrEmpty(loginRequest.Username) || string.IsNullOrEmpty(loginRequest.Password))
                {
                    return BadRequest(new { error = "Username and password are required" });
                }

                var result = await _authService.LoginAsync(loginRequest);
                return Ok(result);
            }
            catch (BadRequestException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during login for user: {Username}", loginRequest.Username);
                return StatusCode(500, new { error = "An error occurred during login" });
            }
        }

        /// <summary>
        /// OAuth2 Token Endpoint - Supports multiple grant types
        /// POST /api/auth/token
        /// Supports: authorization_code, client_credentials, password, refresh_token
        /// </summary>
        [HttpPost("token")]
        [AllowAnonymous]
        public async Task<IActionResult> Token([FromForm] OAuth2TokenRequest request)
        {
            try
            {
                if (string.IsNullOrEmpty(request.grant_type))
                {
                    return BadRequest(new { error = "invalid_request", error_description = "grant_type is required" });
                }

                OAuth2TokenResponse tokenResponse;

                switch (request.grant_type)
                {
                    case "authorization_code":
                        if (string.IsNullOrEmpty(request.code) || string.IsNullOrEmpty(request.client_id) || string.IsNullOrEmpty(request.redirect_uri))
                        {
                            return BadRequest(new { error = "invalid_request", error_description = "code, client_id, and redirect_uri are required" });
                        }

                        tokenResponse = await _oauth2Service.ExchangeAuthorizationCodeAsync(
                            request.code,
                            request.client_id,
                            request.client_secret,
                            request.redirect_uri,
                            request.code_verifier);

                        break;

                    case "client_credentials":
                        if (string.IsNullOrEmpty(request.client_id) || string.IsNullOrEmpty(request.client_secret))
                        {
                            return BadRequest(new { error = "invalid_request", error_description = "client_id and client_secret are required" });
                        }

                        tokenResponse = await _oauth2Service.IssueClientCredentialsTokenAsync(
                            request.client_id,
                            request.client_secret,
                            request.scope ?? "read write");

                        break;

                    case "password":
                        // OAuth2 Resource Owner Password Credentials Grant
                        if (string.IsNullOrEmpty(request.username) || string.IsNullOrEmpty(request.password) || string.IsNullOrEmpty(request.client_id))
                        {
                            return BadRequest(new { error = "invalid_request", error_description = "username, password, and client_id are required" });
                        }

                        tokenResponse = await _oauth2Service.IssuePasswordTokenAsync(
                            request.client_id,
                            request.client_secret,
                            request.username,
                            request.password,
                            request.scope);

                        break;

                    case "refresh_token":
                        if (string.IsNullOrEmpty(request.refresh_token) || string.IsNullOrEmpty(request.client_id))
                        {
                            return BadRequest(new { error = "invalid_request", error_description = "refresh_token and client_id are required" });
                        }

                        tokenResponse = await _oauth2Service.RefreshTokenAsync(
                            request.refresh_token,
                            request.client_id,
                            request.client_secret);

                        break;

                    default:
                        return BadRequest(new { error = "unsupported_grant_type", error_description = $"Grant type '{request.grant_type}' is not supported" });
                }

                return Ok(tokenResponse);
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogWarning(ex, "Unauthorized token request");
                return Unauthorized(new { error = "invalid_grant", error_description = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in token endpoint");
                return BadRequest(new { error = "server_error", error_description = "An error occurred during token issuance" });
            }
        }

        /// <summary>
        /// OAuth2 Authorization Endpoint
        /// GET /api/auth/authorize
        /// </summary>
        [HttpGet("authorize")]
        [Authorize]
        public async Task<IActionResult> Authorize(
            [FromQuery] string response_type,
            [FromQuery] string client_id,
            [FromQuery] string redirect_uri,
            [FromQuery] string? scope = null,
            [FromQuery] string? state = null,
            [FromQuery] string? code_challenge = null,
            [FromQuery] string? code_challenge_method = null)
        {
            try
            {
                // Validate response_type
                if (response_type != "code")
                {
                    return BadRequest(new { error = "unsupported_response_type", error_description = "Only 'code' response type is supported" });
                }

                // Validate client
                var isValidClient = await _oauth2Service.ValidateClientAsync(client_id);
                if (!isValidClient)
                {
                    return BadRequest(new { error = "invalid_client", error_description = "Invalid client_id" });
                }

                // Get current user
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
                if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var userId))
                {
                    return Unauthorized(new { error = "unauthorized", error_description = "User not authenticated" });
                }

                // Generate authorization code
                var code = await _oauth2Service.GenerateAuthorizationCodeAsync(
                    client_id,
                    userId,
                    redirect_uri,
                    scope ?? "read write",
                    code_challenge,
                    code_challenge_method);

                // Build redirect URI with authorization code
                var redirectUrl = $"{redirect_uri}?code={code}";
                if (!string.IsNullOrEmpty(state))
                {
                    redirectUrl += $"&state={state}";
                }

                _logger.LogInformation("Authorization code generated for client: {ClientId}, user: {UserId}", client_id, userId);

                return Redirect(redirectUrl);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in authorization endpoint");
                return BadRequest(new { error = "server_error", error_description = "An error occurred during authorization" });
            }
        }

        /// <summary>
        /// OAuth2 Token Revocation Endpoint
        /// POST /api/auth/revoke
        /// </summary>
        [HttpPost("revoke")]
        [AllowAnonymous]
        public async Task<IActionResult> Revoke([FromForm] OAuth2RevokeRequest request)
        {
            try
            {
                if (string.IsNullOrEmpty(request.token))
                {
                    return BadRequest(new { error = "invalid_request", error_description = "token is required" });
                }

                var revoked = await _oauth2Service.RevokeRefreshTokenAsync(request.token);
                
                if (revoked)
                {
                    return Ok(new { message = "Token revoked successfully" });
                }
                else
                {
                    return BadRequest(new { error = "invalid_token", error_description = "Token not found or already revoked" });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in revoke endpoint");
                return BadRequest(new { error = "server_error", error_description = "An error occurred during token revocation" });
            }
        }

        
        [HttpPost("register")]
        public async Task<ActionResult<UserDto>> Register([FromBody] UserRegisterDto registerRequest)
        {

            try
            {
                var result = await _authService.RegisterAsync(registerRequest);
                return Ok(result);
            }
            catch (BadRequestException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during registration for user: {Username}", registerRequest.UserName);
                return StatusCode(500, new { error = "An error occurred during registration" });
            }

        }

        [HttpPost("refresh-token")]
        public async Task<ActionResult<LoginResponseDto>> RefreshToken([FromBody] RefreshTokenRequestDto refreshTokenRequest)
        {
            try
            {
                var result = await _authService.RefreshTokenAsync(refreshTokenRequest);
                return Ok(result);
            }
            catch (BadRequestException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during token refresh");
                return StatusCode(500, new { error = "An error occurred during token refresh" });
            }
        }

        [HttpPost("logout")]
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            try
            {
                var id = _currentUserService.UserId;
                if (id > 0)
                {
                    await _authService.LogoutAsync(id);
                }

                return Ok(new { message = "Logged out successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during logout");
                return StatusCode(500, new { error = "An error occurred during logout" });
            }
        }

        [HttpPost("change-password")]
        [Authorize]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequestDto changePasswordRequest)
        {
            try
            {
                var id = _currentUserService.UserId;
                if (id <= 0)
                {
                    return Unauthorized();
                }

                await _authService.ChangePasswordAsync(id, changePasswordRequest.CurrentPassword, changePasswordRequest.NewPassword);
                return Ok(new { message = "Password changed successfully" });
            }
            catch (BadRequestException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error changing password for user");
                return StatusCode(500, new { error = "An error occurred while changing password" });
            }
        }

        [HttpGet("validate")]
        [Authorize]
        public IActionResult Validate()
        {
            // If the request reaches here, the token is valid (thanks to [Authorize] attribute)
            var id = _currentUserService.UserId;
            var username = _currentUserService.Username;

            return Ok(new
            {
                message = "Token is valid",
                userId = id,
                username = username
            });
        }

        /// <summary>
        /// Get current user's permissions
        /// GET /api/auth/permissions
        /// </summary>
        [HttpGet("permissions")]
        [Authorize]
        public async Task<IActionResult> GetPermissions()
        {
            try
            {
                var id = _currentUserService.UserId;
                if (id <= 0)
                {
                    return Unauthorized(new { error = "Invalid user" });
                }

                var permissions = await _authService.GetUserPermissionsAsync(id);
                
                return Ok(new
                {
                    userId = id,
                    username = _currentUserService.Username,
                    permissions = permissions
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting permissions for user");
                return StatusCode(500, new { error = "An error occurred while getting permissions" });
            }
        }

        /// <summary>
        /// Get all active sessions for the current user
        /// GET /api/auth/sessions
        /// Optional header: X-Refresh-Token to identify the current session
        /// </summary>
        [HttpGet("sessions")]
        [Authorize]
        public async Task<ActionResult<IEnumerable<SessionDto>>> GetActiveSessions()
        {
            try
            {
                var id = _currentUserService.UserId;
                if (id <= 0)
                {
                    return Unauthorized();
                }

                // Get current refresh token from header if provided
                var refreshToken = Request.Headers["X-Refresh-Token"].FirstOrDefault();

                var sessions = await _authService.GetActiveSessionsAsync(id, refreshToken);

                return Ok(sessions);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting active sessions");
                return StatusCode(500, new { error = "An error occurred while getting active sessions" });
            }
        }

        /// <summary>
        /// Revoke a specific session
        /// DELETE /api/auth/sessions/{sessionId}
        /// </summary>
        [HttpDelete("sessions/{sessionId}")]
        [Authorize]
        public async Task<IActionResult> RevokeSession(int sessionId)
        {
            try
            {
                var id = _currentUserService.UserId;
                if (id <= 0)
                {
                    return Unauthorized();
                }

                var result = await _authService.RevokeSessionAsync(id, sessionId);
                
                if (result)
                {
                    return Ok(new { message = "Session revoked successfully" });
                }
                else
                {
                    return NotFound(new { error = "Session not found or already revoked" });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error revoking session: {SessionId}", sessionId);
                return StatusCode(500, new { error = "An error occurred while revoking the session" });
            }
        }

        /// <summary>
        /// Revoke all other sessions (except the current one)
        /// POST /api/auth/sessions/revoke-others
        /// </summary>
        [HttpPost("sessions/revoke-others")]
        [Authorize]
        public async Task<IActionResult> RevokeAllOtherSessions([FromBody] RevokeOtherSessionsRequest request)
        {
            try
            {
                var id = _currentUserService.UserId;
                if (id <= 0)
                {
                    return Unauthorized();
                }

                if (string.IsNullOrEmpty(request.CurrentRefreshToken))
                {
                    return BadRequest(new { error = "Current refresh token is required" });
                }

                var revokedCount = await _authService.RevokeAllOtherSessionsAsync(id, request.CurrentRefreshToken);
                
                return Ok(new { 
                    message = $"Revoked {revokedCount} other session(s)",
                    revokedCount = revokedCount
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error revoking other sessions");
                return StatusCode(500, new { error = "An error occurred while revoking other sessions" });
            }
        }

        private string HashRefreshToken(string token)
        {
            using var sha256 = System.Security.Cryptography.SHA256.Create();
            var bytes = System.Text.Encoding.UTF8.GetBytes(token);
            var hash = sha256.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }
    }

    public class ChangePasswordRequestDto
    {
        public string CurrentPassword { get; set; } = string.Empty;
        public string NewPassword { get; set; } = string.Empty;
        public string ConfirmNewPassword { get; set; } = string.Empty;
    }

    /// <summary>
    /// OAuth2 token request model
    /// </summary>
    public class OAuth2TokenRequest
    {
        public string grant_type { get; set; } = string.Empty;
        public string? code { get; set; }
        public string? client_id { get; set; }
        public string? client_secret { get; set; }
        public string? redirect_uri { get; set; }
        public string? code_verifier { get; set; }
        public string? scope { get; set; }
        public string? refresh_token { get; set; }
        public string? username { get; set; }
        public string? password { get; set; }
    }

    /// <summary>
    /// OAuth2 token revocation request model
    /// </summary>
    public class OAuth2RevokeRequest
    {
        public string token { get; set; } = string.Empty;
        public string? token_type_hint { get; set; }
    }

    /// <summary>
    /// Request model for revoking other sessions
    /// </summary>
    public class RevokeOtherSessionsRequest
    {
        public string CurrentRefreshToken { get; set; } = string.Empty;
    }
}