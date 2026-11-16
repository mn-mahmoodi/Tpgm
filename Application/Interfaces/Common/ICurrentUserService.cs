namespace Application.Interfaces.Common
{
    public interface ICurrentUserService
    {
        int UserId { get; }
        string? Username { get; }
        int? PrimaryOrgUnitId { get; }
        int? SelectedOrgUnitId { get; }
        bool IsAuthenticated { get; }

        /// <summary>
        /// کدهای مجوزهای کاربر (از Claimهای نوع "Claim" در توکن JWT)
        /// </summary>
        List<string>? Permissions { get; }

        /// <summary>
        /// آیا کاربر جاری نقش Admin دارد؟ (برای bypass فیلتر مجوزها)
        /// </summary>
        bool IsAdmin { get; }
    }
}
