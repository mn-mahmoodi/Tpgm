using Core.Entities;
using Core.Entities.Common;
using Core.Enums;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data.Seed;

public static class SystemEnumSynchronizer
{
    public static async Task SyncAsync(AppDbContext ctx)
    {
        var all = await ctx.SystemEnums.IgnoreQueryFilters().ToListAsync();
        var order = 0;
        foreach (var fam in EnumCatalog.Families())
        {
            var root = all.FirstOrDefault(e => e.ParentId == null && e.Name == fam.Family);
            if (root == null)
            {
                root = new SystemEnumEntity
                {
                    Name = fam.Family,
                    Code = 0,
                    Title = fam.Title ?? fam.Family,
                    Description = fam.Description,
                    DisplayOrder = ++order,
                    IsSystem = true
                };
                ctx.SystemEnums.Add(root); await ctx.SaveChangesAsync(); all.Add(root);
            }
            var i = 0;
            foreach (var it in fam.Items)
            {
                var child = all.FirstOrDefault(e => e.ParentId == root.Id && e.Name == it.Name);
                if (child == null)
                {
                    child = new SystemEnumEntity { ParentId = root.Id, Name = it.Name };
                    ctx.SystemEnums.Add(child); all.Add(child);
                }
                child.Code = it.Code; child.Title = it.Title; child.Description = it.Description;
                child.Color = it.Color; child.Icon = it.Icon;
                child.DisplayOrder = ++i; child.IsActive = true; child.IsSystem = true;
            }
        }
        await ctx.SaveChangesAsync();
    }
}
