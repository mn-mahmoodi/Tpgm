using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Core.Entities;
using Core.Interfaces;
using Microsoft.Extensions.Logging;

namespace Application.Services.Auth
{
    public class PermissionService : IPermissionService
    {
        private readonly IPermissionRepository _permissionRepository;
        private readonly ILogger<PermissionService> _logger;

        public PermissionService(IPermissionRepository permissionRepository, ILogger<PermissionService> logger)
        {
            _permissionRepository = permissionRepository;
            _logger = logger;
        }

        public async Task<IEnumerable<SystemClaimEntity>> GetAllUserClaimsAsync(int userId)
        {
            var now = DateTime.UtcNow;
            var directClaims = await _permissionRepository.GetDirectUserClaimsAsync(userId, now);
            var roleIds = await _permissionRepository.GetUserRoleIdsAsync(userId, now);
            var roleClaims = await _permissionRepository.GetRoleClaimsAsync(roleIds, now);
            return directClaims.Union(roleClaims).DistinctBy(c => c.Id);
        }

        /// <summary>
        /// Gets all active claims for a user (considering date ranges)
        /// </summary>
        public async Task<IEnumerable<SystemClaimEntity>> GetActiveUserClaimsAsync(int userId)
        {
            return await GetAllUserClaimsAsync(userId);
        }

        public async Task<bool> UserHasClaimAsync(int userId, int claimCode)
        {
            var claims = await GetAllUserClaimsAsync(userId);
            return claims.Any(c => c.Code == claimCode);
        }

        public async Task<bool> UserHasClaimAsync(int userId, string claimName)
        {
            var claims = await GetAllUserClaimsAsync(userId);
            return claims.Any(c => c.Name == claimName);
        }

        public async Task AssignClaimToUserAsync(int userId, int systemClaimId, DateTime? fromDate = null, DateTime? toDate = null)
        {
            var existing = await _permissionRepository.GetUserDirectAccessAsync(userId, systemClaimId);
            if (existing != null)
            {
                existing.FromDate = fromDate;
                existing.ToDate = toDate;
                existing.ModifyDate = DateTime.UtcNow;
                _permissionRepository.UpdateUserDirectAccessAsync(existing);
            }
            else
            {
                var userAccess = new UserAccessEntity
                {
                    UserId = userId,
                    SystemClaimId = systemClaimId,
                    RoleId = null,
                    FromDate = fromDate,
                    ToDate = toDate,
                    CreatedById = 0
                };
                await _permissionRepository.AddUserDirectAccessAsync(userAccess);
            }
            await _permissionRepository.SaveChangesAsync();
        }

        public async Task RemoveClaimFromUserAsync(int userId, int systemClaimId)
        {
            var userAccess = await _permissionRepository.GetUserDirectAccessAsync(userId, systemClaimId);
            if (userAccess != null)
            {
                await _permissionRepository.SoftDeleteUserDirectAccessAsync(userAccess);
                await _permissionRepository.SaveChangesAsync();
            }
        }

        public async Task AssignClaimToRoleAsync(int roleId, int systemClaimId)
        {
            var existing = await _permissionRepository.GetRoleClaimAsync(roleId, systemClaimId);
            if (existing == null)
            {
                var roleSystemClaim = new RoleSystemClaimEntity
                {
                    RoleId = roleId,
                    SystemClaimId = systemClaimId,
                    CreatedById = 0
                };
                await _permissionRepository.AddRoleClaimAsync(roleSystemClaim);
                await _permissionRepository.SaveChangesAsync();
            }
        }

        public async Task RemoveClaimFromRoleAsync(int roleId, int systemClaimId)
        {
            var roleSystemClaim = await _permissionRepository.GetRoleClaimAsync(roleId, systemClaimId);
            if (roleSystemClaim != null)
            {
                await _permissionRepository.SoftDeleteRoleClaimAsync(roleSystemClaim);
                await _permissionRepository.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<SystemClaimEntity>> GetRoleClaimsAsync(int roleId)
        {
            var roleClaims = await _permissionRepository.GetRoleClaimsAsync(new[] { roleId }, DateTime.UtcNow);
            return roleClaims;
        }
    }
}