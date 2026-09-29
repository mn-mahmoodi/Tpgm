namespace Application.Interfaces.Common
{
    public interface ICurrentUserService
    {
        int UserId { get; }
        string? Username { get; }
        bool IsAuthenticated { get; }

        /// <summary>
        /// کدهای مجوزهای کاربر (از Claimهای نوع "Claim" در توکن JWT)
        /// </summary>
        List<string>? Permissions { get; }
    }
}
