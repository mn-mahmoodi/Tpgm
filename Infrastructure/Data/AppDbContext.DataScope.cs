using System.Reflection;
using Application.Interfaces.Common;
using Core.Entities;
using Core.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

// ⚠️ باید فیلد _scope در سازنده‌ی AppDbContext مقدار بگیرد و کلاس AppDbContext هم partial شود (APPLY_PROMPT.md)
public partial class AppDbContext
{
    private readonly IDataScope _scope = default!;   // در سازنده‌ی اصلی مقداردهی می‌شود

    /// <summary>جایگزین حلقه‌ی soft-delete: حذف‌نرم + دسترسی سطح داده برای IOwnedByUnit / IShareable</summary>
    private void ApplyDataScopeFilters(ModelBuilder mb)
    {
        const BindingFlags F = BindingFlags.NonPublic | BindingFlags.Instance;
        foreach (var et in mb.Model.GetEntityTypes().Where(t => t.BaseType == null && !t.IsOwned()).ToList())
        {
            var clr = et.ClrType;
            if (clr == typeof(IdentityUserRole<int>) || clr == typeof(IdentityUserLogin<int>)
                || clr == typeof(IdentityUserToken<int>) || !typeof(ISoftDelete).IsAssignableFrom(clr))
                continue;

            var name = typeof(IShareable).IsAssignableFrom(clr) ? nameof(ShareableFilter)
                     : typeof(IOwnedByUnit).IsAssignableFrom(clr) ? nameof(OwnedFilter)
                     : nameof(SoftDeleteOnly);
            typeof(AppDbContext).GetMethod(name, F)!.MakeGenericMethod(clr).Invoke(this, new object[] { mb });
        }
    }

    private void SoftDeleteOnly<T>(ModelBuilder mb) where T : class, ISoftDelete
        => mb.Entity<T>().HasQueryFilter(e => !e.IsDeleted);

    private void OwnedFilter<T>(ModelBuilder mb) where T : class, ISoftDelete, IOwnedByUnit
        => mb.Entity<T>().HasQueryFilter(e => !e.IsDeleted &&
              (_scope.BypassFilters || _scope.VisibleUnitIds.Contains(e.OwnerOrgUnitId)));

    private void ShareableFilter<T>(ModelBuilder mb) where T : class, ISoftDelete, IShareable
        => mb.Entity<T>().HasQueryFilter(e => !e.IsDeleted &&
              (_scope.BypassFilters
               || e.Visibility == VisibilityLevel.Organization
               || (e.Visibility == VisibilityLevel.Unit && _scope.VisibleUnitIds.Contains(e.OwnerOrgUnitId))
               || (e.Visibility == VisibilityLevel.Restricted && _scope.DirectUnitIds.Contains(e.OwnerOrgUnitId))));
}
