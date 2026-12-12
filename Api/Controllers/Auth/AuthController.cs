using Api.Configurations;
using Application.DTOs.Auth;
using Application.Interfaces.Auth;
using Application.Interfaces.Common;
using Core.Specifications;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.Auth;

[ApiController]
[Route("api/auth")]
[ApiResultFilter]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly ICurrentUserService _currentUserService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(
        IAuthService authService,
        ICurrentUserService currentUserService,
        ILogger<AuthController> logger)
    {
        _authService = authService;
        _currentUserService = currentUserService;
        _logger = logger;
    }

    /// <summary>
    /// ورود با نام‌کاربری و رمزعبور
    /// </summary>
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<LoginResponseDto>> Login([FromBody] LoginRequestDto request)
    {
        var result = await _authService.LoginAsync(request);
        return Ok(result);
    }

    /// <summary>
    /// تازه‌سازی توکن
    /// </summary>
    [HttpPost("refresh-token")]
    [AllowAnonymous]
    public async Task<ActionResult<LoginResponseDto>> RefreshToken([FromBody] RefreshTokenRequestDto request)
    {
        var result = await _authService.RefreshTokenAsync(request);
        return Ok(result);
    }

    /// <summary>
    /// خروج (بطل‌کردن توکن)
    /// </summary>
    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        var userId = _currentUserService.UserId;
        await _authService.LogoutAsync(userId);
        return Ok(new { message = "خروج موفق" });
    }

    /// <summary>
    /// ثبت‌نام کاربر جدید
    /// </summary>
    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<ActionResult<UserDto>> Register([FromBody] UserRegisterDto request)
    {
        var result = await _authService.RegisterAsync(request);
        return Ok(result);
    }

    /// <summary>
    /// تغییر رمزعبور
    /// </summary>
    [Authorize]
    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequestDto request)
    {
        var userId = _currentUserService.UserId;
        var result = await _authService.ChangePasswordAsync(userId, request.CurrentPassword, request.NewPassword);
        
        if (!result)
            return BadRequest(new { message = "تغییر رمزعبور ناموفق بود" });

        return Ok(new { message = "رمزعبور با موفقیت تغییر کرد" });
    }

    /// <summary>
    /// اعتبارسنجی توکن
    /// </summary>
    [HttpPost("validate-token")]
    [AllowAnonymous]
    public async Task<ActionResult<bool>> ValidateToken([FromBody] ValidateTokenRequestDto request)
    {
        var result = await _authService.ValidateTokenAsync(request.Token);
        return Ok(new { isValid = result });
    }

    /// <summary>
    /// دریافت نشست‌های فعال کاربر
    /// </summary>
    [Authorize]
    [HttpGet("sessions")]
    public async Task<ActionResult<IEnumerable<SessionDto>>> GetActiveSessions()
    {
        var userId = _currentUserService.UserId;
        var sessions = await _authService.GetActiveSessionsAsync(userId);
        return Ok(sessions);
    }

    /// <summary>
    /// لغو یک نشست خاص
    /// </summary>
    [Authorize]
    [HttpDelete("sessions/{sessionId}")]
    public async Task<IActionResult> RevokeSession(int sessionId)
    {
        var userId = _currentUserService.UserId;
        var result = await _authService.RevokeSessionAsync(userId, sessionId);
        
        if (!result)
            return NotFound(new { message = "نشست یافت نشد" });

        return Ok(new { message = "نشست لغو شد" });
    }

    /// <summary>
    /// لغو تمام نشست‌ها به جز نشست جاری
    /// </summary>
    [Authorize]
    [HttpPost("sessions/revoke-others")]
    public async Task<IActionResult> RevokeAllOtherSessions([FromBody] RevokeOtherSessionsRequestDto request)
    {
        var userId = _currentUserService.UserId;
        var count = await _authService.RevokeAllOtherSessionsAsync(userId, request.CurrentRefreshToken);
        
        return Ok(new { message = $"{count} نشست لغو شد" });
    }

    /// <summary>
    /// دریافت دسترسی‌های کاربر جاری
    /// </summary>
    [Authorize]
    [HttpGet("permissions")]
    public async Task<ActionResult<List<string>>> GetUserPermissions()
    {
        var userId = _currentUserService.UserId;
        var permissions = await _authService.GetUserPermissionsAsync(userId);
        return Ok(permissions);
    }
}

// ===== Request/Response DTOs =====

public class LoginRequest
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class LDAPLoginRequest
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class RefreshTokenRequest
{
    public string RefreshToken { get; set; } = string.Empty;
}

public class ForgotPasswordRequest
{
    public string Email { get; set; } = string.Empty;
}

public class ResetPasswordRequest
{
    public string Email { get; set; } = string.Empty;
    public string Token { get; set; } = string.Empty;
    public string NewPassword { get; set; } = string.Empty;
}

public class ChangePasswordRequest
{
    public string CurrentPassword { get; set; } = string.Empty;
    public string NewPassword { get; set; } = string.Empty;
}

public class CheckAccessRequest
{
    public string Resource { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
}
