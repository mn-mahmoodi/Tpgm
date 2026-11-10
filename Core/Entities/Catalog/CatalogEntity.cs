
using Core.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities
{


    /// <summary>
    /// کاتالوگ مرکزی تمام اقلام (کالا، کتاب، سند، تجهیزات)
    /// </summary>
    public class CatalogEntity : BaseEntity, IShareable
    {
        // کلیدهای خارجی به SystemEnum
        public CatalogType Type { get; set; } = CatalogType.Materials;
        public CirculationMode CirculationMode { get; set; } = CirculationMode.Consumable;   // ⭐ enum (CirculationMode) — smallint؛ جایگزین CirculationModeId + navigation
        public int CategoryId { get; set; }
        public int? SubCategoryId { get; set; }

        // شناسه
        public string Code { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? AlternateCodes { get; set; }

        // مشخصات عمومی
        public decimal? Weight { get; set; }
        public decimal? Volume { get; set; }
        public string? Dimensions { get; set; }
        public string? Color { get; set; }
        public string? Material { get; set; }

        // کنترل موجودی
        public bool TrackIndividualUnits { get; set; }
        public bool TrackSerialNumbers { get; set; }
        public bool TrackBatchNumbers { get; set; }
        public bool TrackExpiryDates { get; set; }

        // مدیریت انبار
        public int? PrimaryWarehouseId { get; set; }
        public int? MinStockLevel { get; set; }
        public int? MaxStockLevel { get; set; }
        public int? ReorderPoint { get; set; }
        public int? LeadTimeDays { get; set; }
        public decimal? UnitCost { get; set; }
        public decimal? RetailPrice { get; set; }

        // وضعیت
        public bool IsActive { get; set; } = true;
        public bool IsObsolete { get; set; }
        public DateTime? ObsoleteDate { get; set; }
        public string? ReplacementCode { get; set; }
        public bool IsSystemDefault { get; set; }
        // متادیتای فراتخصصی به صورت JSON
        //[Column(TypeName = "jsonb")]
        [Column(TypeName = "nvarchar(max)")]
        public string? ExtendedMetadataJson { get; set; }

        // ===== مالکیت و دید (IShareable) =====
        /// <summary>
        /// واحد مالک/نگهدارنده. برای Visibility ≠ Organization الزامی است (CK_{Table}_Visibility).
        /// برای سازمانی می‌تواند خالی (مرکزی) یا واحد مبدأ باشد.
        /// </summary>
        public int? OwnerOrgUnitId { get; set; }

        /// <summary>
        /// سازمانی (Organization) / اختصاصی واحد (Unit) / محدود (Restricted).
        /// تعریف یا تغییر به/از Organization فقط با claim «{Resource}.ManageShared».
        /// </summary>
        public VisibilityLevel Visibility { get; set; } = VisibilityLevel.Organization;

        /// <summary>آخرین تغییر سطح دید (ارتقا/تنزل) — برای حسابرسی</summary>
        public DateTime? VisibilityChangedDate { get; set; }
        public int? VisibilityChangedById { get; set; }
        // روابط
        //public virtual SystemEnumEntity EntryType { get; set; } = null!;
        public virtual CatalogCategoryEntity Category { get; set; } = null!;
        public virtual CatalogCategoryEntity? SubCategory { get; set; }
        public virtual WarehouseEntity? PrimaryWarehouse { get; set; }
        public virtual OrganizationUnitEntity? OwnerOrgUnit { get; set; }
        public virtual UserEntity? VisibilityChangedBy { get; set; }

        public virtual ICollection<CatalogAttributeValueEntity> AttributeValues { get; set; } = new List<CatalogAttributeValueEntity>();
        public virtual ICollection<AttachmentEntity> Attachments { get; set; } = new List<AttachmentEntity>();
        public virtual ICollection<AssetEntity> Assets { get; set; } = new List<AssetEntity>();
        public virtual ICollection<InventoryBalanceEntity> InventoryBalances { get; set; } = new List<InventoryBalanceEntity>();
        public virtual ICollection<BorrowingPolicyEntity> BorrowingPolicies { get; set; } = new List<BorrowingPolicyEntity>();
        public virtual ICollection<MaintenanceChecklistAssignmentEntity> ChecklistAssignments { get; set; }
            = new List<MaintenanceChecklistAssignmentEntity>();
        public virtual ICollection<MaintenanceActivityEntity> MaintenanceActivities { get; set; } = new List<MaintenanceActivityEntity>();
    }

    /// <summary>حالت گردش. مقدارها = Code رکوردهای SystemEnums (ریشهٔ «CirculationMode»)؛ در دیتابیس به‌صورت smallint ذخیره می‌شود.</summary>
    [SystemEnumFamily("CirculationMode", Title = "حالت گردش", Description = "مشخص می‌کند کالا مصرفی، برگشت‌پذیر یا مرجع است")]
    public enum CirculationMode : short
    {
        [EnumMeta("مصرفی", Description = "کالاهای مصرفی که پس از استفاده از بین می‌روند")]
        Consumable = 110,
        [EnumMeta("برگشت‌پذیر", Description = "کالاهای قابل امانت و بازگشت")]
        Returnable = 111,
        [EnumMeta("مرجع", Description = "فقط قابل مشاهده در محل")]
        ReferenceOnly = 112,
    }


    /// <summary>
    /// نوع ورودی کاتالوگ — «بیت‌مسک» (می‌تواند همزمان چند مقدار داشته باشد؛ مثلاً کالای انبار + تجهیز تولید = 1 + 2 = 3).
    /// مقدارها با Code رکوردهای SystemEnums (ریشهٔ EntryType) یکی است و آن جدول فقط «منبع برچسب» است (بدون کلید خارجی).
    /// </summary>
    [Flags]
    public enum CatalogType : short
    {
        [EnumMeta("نامشخص")]
        None = 0,
        [EnumMeta("کدینگ کالا")]
        Materials = 1,            // کالاهای انبار
        [EnumMeta("کدینگ تجهیزات")]
        GenerationAssets = 2,     // تجهیزات تولید
        [EnumMeta("اموال")]
        OrganizationAssets = 4,   // اموال سازمانی
        [EnumMeta("ابزار")]
        Tools = 8,                // ابزار کار
        [EnumMeta("اسناد")]
        Documents = 16            // مستندات
    }


}