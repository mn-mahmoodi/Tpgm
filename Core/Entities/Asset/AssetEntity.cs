
using Core.Attributes;
using Core.Entities.Asset;
using System.Security.Cryptography.X509Certificates;

namespace Core.Entities
{
    /// <summary>
    /// دارایی فیزیکی (یک نسخه از یک آیتم کاتالوگ)
    /// </summary>
    public class AssetEntity : BaseEntity
    {
        // شناسه
        public int CatalogId { get; set; }
        [AllowSort]
        public string AssetNumber { get; set; } = string.Empty;
        [AllowSort] 
        public string Title { get; set; } = string.Empty;
        [AllowSort] 
        public string? SerialNumber { get; set; }
        public string? LocationBasedCode { get; set; }
        public string? Barcode { get; set; }
        public string? RFID { get; set; }
        public string? QRCode { get; set; }

        // موقعیت
        public int? LocationId { get; set; }
        public int? CurrentHolderId { get; set; }

        // وضعیت و شرایط
        public int StatusId { get; set; }          // SystemEnumTypes.AssetStatus
        public int? ConditionId { get; set; }       // SystemEnumTypes.Condition
        public DateTime? AcquisitionDate { get; set; }
        public decimal? AcquisitionCost { get; set; }
        public string? Supplier { get; set; }
        public string? PurchaseOrderNumber { get; set; }

        // کتابخانه‌ای
        public string? CallNumber { get; set; }
        public string? DeweyDecimal { get; set; }
        public string? Edition { get; set; }
        public string? Volume { get; set; }
        public string? CopyNumber { get; set; }
        public bool IsReferenceCopy { get; set; }
        public DateTime? LastInventoryDate { get; set; }

        // نگهداری عمومی
        public DateTime? LastMaintenanceDate { get; set; }
        public DateTime? NextMaintenanceDate { get; set; }
        public string? MaintenanceNotes { get; set; }

        // تجهیزات IT
        public decimal? PurchasePrice { get; set; }
        public DateTime? WarrantyExpiry { get; set; }
        public string? TechnicalSpecs { get; set; }

        // ===== فیلدهای زمان‌بندی سرویس =====
        public DateTime? LastServiceDate { get; set; }
        public DateTime? NextScheduledServiceDate { get; set; }
        public decimal? OperatingHours { get; set; }      // ساعت کارکرد
        public decimal? OperatingCycles { get; set; }     // تعداد سیکل‌ها
        public int? ServiceCounter { get; set; }          // تعداد دفعات سرویس

        // ===== شناسنامهٔ تجهیزات =====
        public string? Manufacturer { get; set; }             // سازنده
        public string? Model { get; set; }                    // مدل / تیپ
        public DateTime? InstallationDate { get; set; }       // تاریخ نصب
        public string? CountryOfOrigin { get; set; }          // کشور مبدأ
        public int? DepartmentId { get; set; }                // دپارتمان بهره‌بردار
        public string? RoomNumber { get; set; }               // شمارهٔ اتاق / محل استقرار
        public DateTime? WarrantyStartDate { get; set; }      // شروع گارانتی
        public DateTime? WarrantyEndDate { get; set; }        // پایان گارانتی
        public int? ServiceIntervalDays { get; set; }         // دورهٔ سرویس (روز)
        public string? TechnicalSpecsJson { get; set; }       // مشخصات فنی (JSON)
        public string? IdentityCardImageUrl { get; set; }     // تصویر شناسنامهٔ تجهیز
        public string? ManualDocumentUrl { get; set; }        // دفترچهٔ راهنما (PDF)
        public string? Description { get; set; }

        // ===== نشانهٔ دادهٔ پیش‌فرض سیستم =====
        public bool IsSystemDefault { get; set; }

        // ===== روابط =====
        public virtual CatalogEntity Catalog { get; set; } = null!;
        public virtual LocationEntity? Location { get; set; }
        public virtual MemberEntity? CurrentHolder { get; set; }
        public virtual SystemEnumEntity Status { get; set; } = null!;
        public virtual SystemEnumEntity Condition { get; set; } = null!;
        public virtual SystemEnumEntity? Department { get; set; }
        public virtual ICollection<AssetLocationHistoryEntity> LocationHistory { get; set; } = new List<AssetLocationHistoryEntity>();
        public virtual ICollection<MaintenanceActivityAssignmentEntity> MaintenanceActivities { get; set; }
            = new List<MaintenanceActivityAssignmentEntity>();

        public virtual ICollection<AssetTransactionEntity> Transactions { get; set; } = new List<AssetTransactionEntity>();
        public virtual ICollection<ReservationEntity> Reservations { get; set; } = new List<ReservationEntity>();
        public virtual ICollection<WorkOrderEntity> MaintenanceRecords { get; set; } = new List<WorkOrderEntity>();
        public virtual ICollection<AssetTaggingEntity> Taggings { get; set; } = new List<AssetTaggingEntity>();

        // روابط جدید برای سرویس‌ها
        public virtual ICollection<MaintenanceScheduleAssetEntity> MaintenanceSchedules { get; set; } = new List<MaintenanceScheduleAssetEntity>();

        // ویژگی‌های پویا (AssetAttribute)
        public virtual ICollection<AssetAttributeEntity> Attributes { get; set; } = new List<AssetAttributeEntity>();

        /// <summary>
        /// تاریخچه تغییرات وضعیت
        /// </summary>
        public virtual ICollection<AssetStatusEntity> StatusHistory { get; set; }
            = new List<AssetStatusEntity>();
        public virtual ICollection<MaintenanceChecklistAssignmentEntity> ChecklistAssignments { get; set; }
            = new List<MaintenanceChecklistAssignmentEntity>();
        // ⭐ مجموعه قطعات این دارایی
        public virtual ICollection<AssetComponentEntity> Components { get; set; }
            = new List<AssetComponentEntity>();
    }


}