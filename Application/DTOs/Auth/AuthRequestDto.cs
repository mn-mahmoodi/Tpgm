namespace Application.DTOs.Auth
{
    public class ChangePasswordRequestDto
    {
        public string CurrentPassword { get; set; } = string.Empty;
        public string NewPassword { get; set; } = string.Empty;
    }

    public class ValidateTokenRequestDto
    {
        public string Token { get; set; } = string.Empty;
    }

    public class RevokeOtherSessionsRequestDto
    {
        public string CurrentRefreshToken { get; set; } = string.Empty;
    }


}
