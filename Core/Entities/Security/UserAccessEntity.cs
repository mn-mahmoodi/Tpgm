using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Core.Entities
{
    /// <summary>
    /// دسترسی‌های کاربر (نقش یا ادعای مستقیم)
    /// </summary>
    public class UserAccessEntity : BaseEntity
    {
        public int UserId { get; set; }

        /// <summary>نقش (فقط یکی از RoleId / SystemClaimId)</summary>
        public int? RoleId { get; set; }

        /// <summary>ادعای مستقیم (فقط یکی از RoleId / SystemClaimId)</summary>
        public int? SystemClaimId { get; set; }

        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }

        // ⭐ دامنه
        /// <summary>نوع دامنه. Global = بدون محدودیت</summary>
        public AccessScopeType ScopeType { get; set; } = AccessScopeType.Global;

        /// <summary>شناسهٔ دامنه؛ برای Global باید null باشد، برای بقیه الزامی</summary>
        public int? ScopeId { get; set; }

        /// <summary>فقط برای ScopeType = OrgUnit: زیرمجموعه‌های واحد هم شامل شوند</summary>
        public bool IncludeChildren { get; set; } = true;

        /// <summary>
        /// محدودکنندهٔ اختیاری «نوع دارایی» (SystemEnum از EntryType) برای تقاطع «واحد × نوع».
        /// مثال: مسئول IT واحد A → ScopeType=OrgUnit, ScopeId=A, EntryTypeId=1005 (اقلام اختصاصی).
        /// فقط با ScopeType ∈ {Global, OrgUnit, AssetCategory} معتبر است.
        /// </summary>
        public int? EntryTypeId { get; set; }

        public virtual UserEntity User { get; set; } = null!;
        public virtual RoleEntity? Role { get; set; }
        public virtual SystemClaimEntity? SystemClaim { get; set; }
        public virtual SystemEnumEntity? EntryType { get; set; }
    }

    /// <summary>
    /// نوع دامنهٔ یک سطر دسترسی (UserAccess). مقدار پیش‌فرض Global است تا ردیف‌های موجود سراسری بمانند.
    /// </summary>
    public enum AccessScopeType
    {
        /// <summary>سراسری (ScopeId باید null باشد)</summary>
        Global = 0,
        /// <summary>واحد سازمانی (ScopeId = OrganizationUnit.Id؛ با IncludeChildren زیرمجموعه‌ها هم شامل می‌شوند)</summary>
        OrgUnit = 1,
        /// <summary>نوع ورودی کاتالوگ (ScopeId = SystemEnum از EntryType، مثل 1005 = اقلام اختصاصی/IT)</summary>
        EntryType = 2,
        /// <summary>دستهٔ کاتالوگ (ScopeId = CatalogCategory.Id)</summary>
        AssetCategory = 3,
        /// <summary>یک دارایی مشخص (ScopeId = Asset.Id) — مناسب دسترسی موقت پیمانکار/تیم دیگر</summary>
        Asset = 4,
        /// <summary>یک انبار (ScopeId = Warehouse.Id)</summary>
        Warehouse = 5,
        /// <summary>یک نوع گزارش فعالیت (ScopeId = ActivityReportType.Id)</summary>
        ReportType = 6,
        /// <summary>یک آیتم کاتالوگ مشخص (ScopeId = Catalog.Id) — برای دیدن آیتم‌های Restricted</summary>
        Catalog = 7
    }
}
