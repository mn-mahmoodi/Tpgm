using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Core.Entities;
using Core.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class PermissionRepository : IPermissionRepository
    {
        private readonly AppDbContext _context;
        public PermissionRepository(AppDbContext context) => _context = context;

        public async Task<IEnumerable<SystemClaimEntity>> GetDirectUserClaimsAsync(int userId, DateTime now)
        {
            return await (from ua in _context.UserAccesses
                          where ua.UserId == userId && ua.SystemClaimId != null && !ua.IsDeleted
                                && (ua.FromDate == null || ua.FromDate <= now)
                                && (ua.ToDate == null || ua.ToDate >= now)
                          join sc in _context.SystemClaims on ua.SystemClaimId equals sc.Id
                          where !sc.IsDeleted
                          select sc).ToListAsync();
        }

        public async Task<IEnumerable<int>> GetUserRoleIdsAsync(int userId, DateTime now)
        {
            return await _context.UserAccesses
                .Where(ua => ua.UserId == userId && ua.RoleId != null && !ua.IsDeleted
                             && (ua.FromDate == null || ua.FromDate <= now)
                             && (ua.ToDate == null || ua.ToDate >= now))
                .Select(ua => ua.RoleId!.Value)
                .Distinct()
                .ToListAsync();
        }

        public async Task<IEnumerable<SystemClaimEntity>> GetRoleClaimsAsync(IEnumerable<int> roleIds, DateTime now)
        {
            if (!roleIds.Any()) return Enumerable.Empty<SystemClaimEntity>();
            return await (from rsc in _context.RoleSystemClaims
                          where roleIds.Contains(rsc.RoleId) && !rsc.IsDeleted
                          join sc in _context.SystemClaims on rsc.SystemClaimId equals sc.Id
                          where !sc.IsDeleted
                          select sc).Distinct().ToListAsync();
        }

        public async Task<UserAccessEntity?> GetUserDirectAccessAsync(int userId, int systemClaimId)
        {
            return await _context.UserAccesses
                .FirstOrDefaultAsync(ua => ua.UserId == userId && ua.SystemClaimId == systemClaimId
                                           && ua.RoleId == null && !ua.IsDeleted);
        }

        public async Task AddUserDirectAccessAsync(UserAccessEntity userAccess)
        {
            await _context.UserAccesses.AddAsync(userAccess);
        }

        public async Task UpdateUserDirectAccessAsync(UserAccessEntity userAccess)
        {
            _context.UserAccesses.Update(userAccess);
        }

        public async Task SoftDeleteUserDirectAccessAsync(UserAccessEntity userAccess)
        {
            userAccess.IsDeleted = true;
            userAccess.ModifyDate = DateTime.UtcNow;
            _context.UserAccesses.Update(userAccess);
            await Task.CompletedTask;
        }

        public async Task<RoleSystemClaimEntity?> GetRoleClaimAsync(int roleId, int systemClaimId)
        {
            return await _context.RoleSystemClaims
                .FirstOrDefaultAsync(rsc => rsc.RoleId == roleId && rsc.SystemClaimId == systemClaimId && !rsc.IsDeleted);
        }

        public async Task AddRoleClaimAsync(RoleSystemClaimEntity roleSystemClaim)
        {
            await _context.RoleSystemClaims.AddAsync(roleSystemClaim);
        }

        public async Task SoftDeleteRoleClaimAsync(RoleSystemClaimEntity roleSystemClaim)
        {
            roleSystemClaim.IsDeleted = true;
            roleSystemClaim.ModifyDate = DateTime.UtcNow;
            _context.RoleSystemClaims.Update(roleSystemClaim);
            await Task.CompletedTask;
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

    }
}