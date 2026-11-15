using Core.Entities;
using Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Identity
{
    /// <summary>
    /// Custom user store that writes role membership into UserAccess instead of the default UserRoles table.
    /// </summary>
    public class UserAccessUserStore : UserStore<UserEntity, RoleEntity, AppDbContext, int>
    {
        public UserAccessUserStore(AppDbContext context, IdentityErrorDescriber? describer = null)
            : base(context, describer)
        {
        }

        private AppDbContext AppContext => (AppDbContext)Context;

        public override async Task AddToRoleAsync(UserEntity user, string normalizedRoleName, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            ThrowIfDisposed();

            if (user is null) throw new ArgumentNullException(nameof(user));
            if (string.IsNullOrWhiteSpace(normalizedRoleName)) throw new ArgumentException("Value cannot be null or empty.", nameof(normalizedRoleName));

            var role = await AppContext.Roles.FirstOrDefaultAsync(r => r.NormalizedName == normalizedRoleName, cancellationToken);
            if (role is null)
                throw new InvalidOperationException($"Role '{normalizedRoleName}' not found.");

            var exists = await AppContext.UserAccesses
                .AnyAsync(ua => ua.UserId == user.Id && ua.RoleId == role.Id && !ua.IsDeleted, cancellationToken);

            if (!exists)
            {
                var userAccess = new UserAccessEntity
                {
                    UserId = user.Id,
                    RoleId = role.Id,
                    CreatedById = 0
                };

                await AppContext.UserAccesses.AddAsync(userAccess, cancellationToken);
            }
        }

        public override async Task RemoveFromRoleAsync(UserEntity user, string normalizedRoleName, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            ThrowIfDisposed();

            if (user is null) throw new ArgumentNullException(nameof(user));
            if (string.IsNullOrWhiteSpace(normalizedRoleName)) throw new ArgumentException("Value cannot be null or empty.", nameof(normalizedRoleName));

            var role = await AppContext.Roles.FirstOrDefaultAsync(r => r.NormalizedName == normalizedRoleName, cancellationToken);
            if (role is null) return;

            var userAccess = await AppContext.UserAccesses
                .FirstOrDefaultAsync(ua => ua.UserId == user.Id && ua.RoleId == role.Id && !ua.IsDeleted, cancellationToken);

            if (userAccess != null)
            {
                userAccess.IsDeleted = true;
                userAccess.ModifyDate = DateTime.UtcNow;
                userAccess.ModifiedById = 0;
                AppContext.UserAccesses.Update(userAccess);
            }
        }

        public override async Task<IList<string>> GetRolesAsync(UserEntity user, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            ThrowIfDisposed();

            if (user is null) throw new ArgumentNullException(nameof(user));

            var roles = await (from ua in AppContext.UserAccesses
                               join r in AppContext.Roles on ua.RoleId equals r.Id
                               where ua.UserId == user.Id && ua.RoleId != null && !ua.IsDeleted
                               select r.Name)
                               .Where(n => n != null)
                               .ToListAsync(cancellationToken);

            return roles!;
        }

        public override async Task<bool> IsInRoleAsync(UserEntity user, string normalizedRoleName, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            ThrowIfDisposed();

            if (user is null) throw new ArgumentNullException(nameof(user));
            if (string.IsNullOrWhiteSpace(normalizedRoleName)) throw new ArgumentException("Value cannot be null or empty.", nameof(normalizedRoleName));

            var roleId = await AppContext.Roles
                .Where(r => r.NormalizedName == normalizedRoleName)
                .Select(r => (int?)r.Id)
                .FirstOrDefaultAsync(cancellationToken);

            if (roleId == null) return false;

            return await AppContext.UserAccesses
                .AnyAsync(ua => ua.UserId == user.Id && ua.RoleId == roleId && !ua.IsDeleted, cancellationToken);
        }

        public override async Task<IList<UserEntity>> GetUsersInRoleAsync(string normalizedRoleName, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            ThrowIfDisposed();

            if (string.IsNullOrWhiteSpace(normalizedRoleName)) throw new ArgumentException("Value cannot be null or empty.", nameof(normalizedRoleName));

            var roleId = await AppContext.Roles
                .Where(r => r.NormalizedName == normalizedRoleName)
                .Select(r => (int?)r.Id)
                .FirstOrDefaultAsync(cancellationToken);

            if (roleId == null) return new List<UserEntity>();

            var userIds = await AppContext.UserAccesses
                .Where(ua => ua.RoleId == roleId && !ua.IsDeleted)
                .Select(ua => ua.UserId)
                .ToListAsync(cancellationToken);

            return await AppContext.Users
                .Where(u => userIds.Contains(u.Id))
                .ToListAsync(cancellationToken);
        }
    }
}

