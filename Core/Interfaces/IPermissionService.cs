using Core.Entities;

namespace Core.Interfaces
{
    /// <summary>
    /// Service interface for claims/permissions management
    /// </summary>
    public interface IPermissionService
    {
        /// <summary>
        /// Gets all system claims for a user (combining direct user claims and role claims)
        /// Equivalent to: Get user's direct claims + all claims from user's roles
        /// </summary>
        Task<IEnumerable<SystemClaimEntity>> GetAllUserClaimsAsync(int userId);

        /// <summary>
        /// Checks if a user has a specific claim (by claim code or name)
        /// </summary>
        Task<bool> UserHasClaimAsync(int userId, int claimCode);
        Task<bool> UserHasClaimAsync(int userId, string claimName);

        /// <summary>
        /// Gets all active claims for a user (considering date ranges)
        /// </summary>
        Task<IEnumerable<SystemClaimEntity>> GetActiveUserClaimsAsync(int userId);

        /// <summary>
        /// Assigns a system claim directly to a user
        /// </summary>
        Task AssignClaimToUserAsync(int userId, int systemClaimId, DateTime? fromDate = null, DateTime? toDate = null);

        /// <summary>
        /// Removes a system claim from a user
        /// </summary>
        Task RemoveClaimFromUserAsync(int userId, int systemClaimId);

        /// <summary>
        /// Assigns a system claim to a role
        /// </summary>
        Task AssignClaimToRoleAsync(int roleId, int systemClaimId);

        /// <summary>
        /// Removes a system claim from a role
        /// </summary>
        Task RemoveClaimFromRoleAsync(int roleId, int systemClaimId);

        /// <summary>
        /// Gets all system claims that belong to a role
        /// </summary>
        Task<IEnumerable<SystemClaimEntity>> GetRoleClaimsAsync(int roleId);
    }
}

