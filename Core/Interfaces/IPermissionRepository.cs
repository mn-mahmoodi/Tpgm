using Core.Entities;

namespace Core.Interfaces
{
    /// <summary>
    /// ریپازیتوری ویژه برای دسترسی به داده‌های مربوط به دسترسی‌ها (UserAccess, SystemClaim, RoleSystemClaim)
    /// </summary>
    public interface IPermissionRepository
    {
        Task<IEnumerable<SystemClaimEntity>> GetDirectUserClaimsAsync(int userId, DateTime now);
        Task<IEnumerable<int>> GetUserRoleIdsAsync(int userId, DateTime now);
        Task<IEnumerable<SystemClaimEntity>> GetRoleClaimsAsync(IEnumerable<int> roleIds, DateTime now);

        // متدهای مدیریت انتساب مستقیم دسترسی به کاربر
        Task<UserAccessEntity?> GetUserDirectAccessAsync(int userId, int systemClaimId);
        Task AddUserDirectAccessAsync(UserAccessEntity userAccess);
        Task UpdateUserDirectAccessAsync(UserAccessEntity userAccess);
        Task SoftDeleteUserDirectAccessAsync(UserAccessEntity userAccess);

        // متدهای مدیریت انتساب دسترسی به نقش
        Task<RoleSystemClaimEntity?> GetRoleClaimAsync(int roleId, int systemClaimId);
        Task AddRoleClaimAsync(RoleSystemClaimEntity roleSystemClaim);
        Task SoftDeleteRoleClaimAsync(RoleSystemClaimEntity roleSystemClaim);

        Task SaveChangesAsync();
    }
}