using Core.Entities;
using Core.Entities.Maintenance;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data.Seed
{
    /// <summary>
    /// سید داده‌های پایه غیر-enum: سال مالی، واحد سازمانی، انبار اصلی، دسته‌بندی کاتالوگ، مکان،
    /// مرکز هزینه، ادعاهای سیستم (SystemClaims) و انواع رویداد نگهداری.
    /// </summary>
    public static class BasicDataSeeder
    {
        public static async Task SeedAsync(AppDbContext context)
        {
            await SeedFiscalYearAsync(context);

            // ⭐ دریافت شناسه واحد سازمانی ایجاد شده
            int ownerOrgUnitId = await SeedOrganizationUnitAsync(context);

            // ⭐ پاس دادن شناسه به انبار
            await SeedWarehouseAsync(context, ownerOrgUnitId);

            await SeedLocationAsync(context);
            await SeedCostCenterAsync(context);
            await SeedCatalogCategoryAsync(context);
            await SeedSystemClaimsAsync(context);
            await SeedMaintenanceEventTypesAsync(context);

            await context.SaveChangesAsync();
        }

        // ─────────── FiscalYear ───────────
        private static async Task SeedFiscalYearAsync(AppDbContext ctx)
        {
            if (await ctx.FiscalYears.AnyAsync()) return;
            var year = DateTime.UtcNow.Year;
            var start = new DateTime(year, 3, 21, 0, 0, 0, DateTimeKind.Utc);
            var end = new DateTime(year + 1, 3, 20, 23, 59, 59, DateTimeKind.Utc);

            ctx.FiscalYears.Add(new FiscalYearEntity
            {
                Year = year,
                StartDate = start,
                EndDate = end,
                IsActive = true,
                IsClosed = false,
                Description = $"سال مالی {year}",
                CreatedById = 0 // ⭐
            });
        }

        // ─────────── OrganizationUnit (ریشه) ───────────
        private static async Task<int> SeedOrganizationUnitAsync(AppDbContext ctx)
        {
            // اگر وجود دارد، شناسه آن را برگردان
            var existing = await ctx.OrganizationUnits.FirstOrDefaultAsync();
            if (existing != null) return existing.Id;

            var orgUnit = new OrganizationUnitEntity
            {
                Code = "ROOT",
                Name = "سازمان مرکزی",
                ParentId = null,
                Path = "/",
                Depth = 0,
                IsActive = true,
                CreatedById = 0 // ⭐
            };

            ctx.OrganizationUnits.Add(orgUnit);

            // ⭐ ذخیره فوری برای دریافت Id تولید شده
            await ctx.SaveChangesAsync();

            return orgUnit.Id;
        }

        // ─────────── Warehouse (اصلی) ───────────
        private static async Task SeedWarehouseAsync(AppDbContext ctx, int ownerOrgUnitId)
        {
            if (await ctx.Warehouses.AnyAsync()) return;

            ctx.Warehouses.Add(new WarehouseEntity
            {
                Code = "WH-MAIN",
                Name = "انبار مرکزی",
                Description = "انبار اصلی سازمان",
                WarehouseType = WarehouseType.Main,
                Visibility = VisibilityLevel.Organization,
                IsActive = true,
                TotalCapacity = 0,
                UsedCapacity = 0,
                OwnerOrgUnitId = ownerOrgUnitId, // ⭐ تخصیص شناسه واحد سازمانی
                CreatedById = 0 // ⭐
            });
        }

        // ─────────── Location (ریشه) ───────────
        private static async Task SeedLocationAsync(AppDbContext ctx)
        {
            if (await ctx.Locations.AnyAsync()) return;
            ctx.Locations.Add(new LocationEntity
            {
                Code = "LOC-ROOT",
                Name = "محل مرکزی",
                Type = LocationType.Zone,
                IsActive = true,
                CreatedById = 0 // ⭐
            });
        }

        // ─────────── CostCenter (ریشه) ───────────
        private static async Task SeedCostCenterAsync(AppDbContext ctx)
        {
            if (await ctx.CostCenters.AnyAsync()) return;
            ctx.CostCenters.Add(new CostCenterEntity
            {
                Code = "CC-ROOT",
                Name = "مرکز هزینه مرکزی",
                Type = CostCenterType.Department,
                IsActive = true,
                CreatedById = 0 // ⭐
            });
        }

        // ─────────── CatalogCategory (درخت پیش‌فرض) ───────────
        private static async Task SeedCatalogCategoryAsync(AppDbContext ctx)
        {
            if (await ctx.CatalogCategories.AnyAsync()) return;
            var root = new CatalogCategoryEntity
            {
                Code = 1,
                Name = "عمومی",
                Title = "دسته‌بندی عمومی",
                DisplayOrder = 1,
                IsActive = true,
                ParentId = null,
                CreatedById = 0 // ⭐
            };
            ctx.CatalogCategories.Add(root);
            await ctx.SaveChangesAsync();    // برای دریافت Id ریشه

            ctx.CatalogCategories.AddRange(
                new CatalogCategoryEntity { Code = 10, Name = "قطعات-یدکی", Title = "قطعات یدکی", DisplayOrder = 1, IsActive = true, ParentId = root.Id, CreatedById = 0 },
                new CatalogCategoryEntity { Code = 11, Name = "مصرفی", Title = "مواد مصرفی", DisplayOrder = 2, IsActive = true, ParentId = root.Id, CreatedById = 0 },
                new CatalogCategoryEntity { Code = 12, Name = "ابزار", Title = "ابزار", DisplayOrder = 3, IsActive = true, ParentId = root.Id, CreatedById = 0 }
            );
        }

        // ─────────── SystemClaims (ادعاهای پایه) ───────────
        private static async Task SeedSystemClaimsAsync(AppDbContext ctx)
        {
            if (await ctx.SystemClaims.AnyAsync()) return;
            ctx.SystemClaims.AddRange(
                new SystemClaimEntity { Code = 1001, Name = "ViewAll", Title = "مشاهده همه", CreatedById = 0 },
                new SystemClaimEntity { Code = 1002, Name = "ManageUsers", Title = "مدیریت کاربران", CreatedById = 0 },
                new SystemClaimEntity { Code = 1003, Name = "ManageAssets", Title = "مدیریت دارایی‌ها", CreatedById = 0 },
                new SystemClaimEntity { Code = 1004, Name = "ManageWarehouse", Title = "مدیریت انبار", CreatedById = 0 },
                new SystemClaimEntity { Code = 1005, Name = "ManageMaintenance", Title = "مدیریت نگهداری", CreatedById = 0 },
                new SystemClaimEntity { Code = 1006, Name = "ManageHSE", Title = "مدیریت HSE", CreatedById = 0 },
                new SystemClaimEntity { Code = 1007, Name = "ApproveReports", Title = "تأیید گزارش‌ها", CreatedById = 0 },
                new SystemClaimEntity { Code = 1008, Name = "ManageSystemEnums", Title = "مدیریت کاتالوگ سیستم", CreatedById = 0 }
            );
        }

        // ─────────── MaintenanceEventTypes (انواع رویداد نگهداری) ───────────
        private static async Task SeedMaintenanceEventTypesAsync(AppDbContext ctx)
        {
            if (await ctx.MaintenanceEventTypes.AnyAsync()) return;
            ctx.MaintenanceEventTypes.AddRange(
                new MaintenanceEventTypeEntity { Code = "FAIL-MECH", Title = "خرابی مکانیکی", IsFailure = true, IsActive = true, CreatedById = 0 },
                new MaintenanceEventTypeEntity { Code = "FAIL-ELEC", Title = "خرابی الکتریکی", IsFailure = true, IsActive = true, CreatedById = 0 },
                new MaintenanceEventTypeEntity { Code = "FAIL-INST", Title = "خرابی ابزار دقیق", IsFailure = true, IsActive = true, CreatedById = 0 },
                new MaintenanceEventTypeEntity { Code = "FAIL-PROC", Title = "خرابی فرآیندی", IsFailure = true, IsActive = true, CreatedById = 0 },
                new MaintenanceEventTypeEntity { Code = "COND-ABN", Title = "شرایط غیرعادی", IsFailure = false, IsActive = true, CreatedById = 0 },
                new MaintenanceEventTypeEntity { Code = "INSP-REQ", Title = "درخواست بازرسی", IsFailure = false, IsActive = true, CreatedById = 0 }
            );
        }
    }
}