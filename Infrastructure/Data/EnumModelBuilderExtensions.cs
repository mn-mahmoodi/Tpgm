// ═══════════════════════════════════════════════════════════════════════════
//  Infrastructure/Data/EnumModelBuilderExtensions.cs
//
//  برای «همهٔ propertyهای enum» (غیر owned) در مدل EF، خودکار:
//   ۱) CHECK constraint (CK_{Table}_{Property}_Enum): فقط مقدارهای تعریف‌شدهٔ enum (برای Flags: فقط بیت‌های مجاز و غیرصفر)
//   ۲) ستون محاسباتی «غیرذخیره‌شده» {Property}Name (یا {Property}Names برای Flags) با نام انگلیسی عضو
//      → کوئری‌ها و داشبوردهای خارجی بدون تفسیر عدد قابل‌خواندن‌اند؛ حجمی اضافه نمی‌شود (stored: false).
//
//  استفاده: در AppDbContext.OnModelCreating «بعد از» همهٔ ApplyConfigurationها:
//      modelBuilder.ApplyEnumConventions();
//
//  نیازی به HasConversion نیست: چون enumها از نوع short هستند، EF ستون را smallint می‌سازد.
//  ⚠️ کامپایل‌نشده. اگر در EF شما HasCheckConstraint روی EntityTypeBuilder منسوخ است، همان ToTable(t => ...) استفاده شده.
// ═══════════════════════════════════════════════════════════════════════════

using Core.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Infrastructure.Data
{
    public static class EnumModelBuilderExtensions
    {
        public static ModelBuilder ApplyEnumConventions(this ModelBuilder modelBuilder, bool addNameColumns = true)
        {
            foreach (var et in modelBuilder.Model.GetEntityTypes().ToList())
            {
                if (et.IsOwned() || et.BaseType != null) continue;          // TPH مشتق: ستون‌ها در پایه تعریف می‌شوند
                var table = et.GetTableName();
                if (table == null) continue;                                   // keyless/view
                var store = StoreObjectIdentifier.Table(table, et.GetSchema());

                foreach (var p in et.GetDeclaredProperties().ToList())
                {
                    var clr = Nullable.GetUnderlyingType(p.ClrType) ?? p.ClrType;
                    if (!clr.IsEnum || p.IsShadowProperty()) continue;

                    var column = p.GetColumnName(store);
                    if (column == null) continue;
                    var nullable = p.IsNullable;
                    var isFlags = EnumCatalog.Get(clr).IsFlags;

                    // ۱) CHECK
                    var checkName = $"CK_{table}_{p.Name}_Enum";
                    var checkSql = EnumSql.CheckSql(column, clr, nullable);
                    modelBuilder.Entity(et.ClrType, b => b.ToTable(t => t.HasCheckConstraint(checkName, checkSql)));

                    // ۲) ستون محاسباتی نام
                    if (!addNameColumns) continue;
                    var nameProp = p.Name + (isFlags ? "Names" : "Name");
                    if (et.FindProperty(nameProp) != null) continue;           // با property موجود برخورد نکند
                    var sql = isFlags ? EnumSql.FlagsNamesSql(column, clr) : EnumSql.CaseSql(column, clr);

                    modelBuilder.Entity(et.ClrType)
                        .Property<string>(nameProp)
                        .HasMaxLength(isFlags ? 200 : 80)
                        .HasComputedColumnSql(sql, stored: false);
                }
            }
            return modelBuilder;
        }
    }
}