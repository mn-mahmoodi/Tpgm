using Application.DTOs.Auth;

namespace Application.Interfaces.Auth
{
    public interface IAuthService
    {
        Task<LoginResponseDto> LoginAsync(LoginRequestDto loginRequest);
        Task<LoginResponseDto> RefreshTokenAsync(RefreshTokenRequestDto refreshTokenRequest);
        Task<bool> LogoutAsync(int userId);
        Task<UserDto> RegisterAsync(UserRegisterDto registerRequest);
        Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword);
        Task<bool> ValidateTokenAsync(string token);
        
        /// <summary>
        /// Gets all active sessions (refresh tokens) for a user
        /// </summary>
        /// <param name="userId">The user ID</param>
        /// <param name="currentRefreshToken">Optional: Current refresh token to identify the current session</param>
        Task<IEnumerable<SessionDto>> GetActiveSessionsAsync(int userId, string? currentRefreshToken = null);
        
        /// <summary>
        /// Revokes a specific session by session ID
        /// </summary>
        Task<bool> RevokeSessionAsync(int userId, int sessionId);
        
        /// <summary>
        /// Revokes all sessions except the current one for a user
        /// </summary>
        Task<int> RevokeAllOtherSessionsAsync(int userId, string currentRefreshToken);
        
        /// <summary>
        /// Gets all permissions for a user (from direct claims and roles)
        /// </summary>
        Task<List<string>> GetUserPermissionsAsync(int userId);
    }
}

