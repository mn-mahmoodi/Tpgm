
using Core.Attributes;
using Core.Entities.Asset;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Security.Cryptography.X509Certificates;

namespace Core.Entities
{
    /// <summary>
    /// دارایی فیزیکی (یک نسخه از یک آیتم کاتالوگ).
    /// منبع حقیقت برای وضعیت چرخه عمر، مالکیت، و شناسایی.
    /// فیلدهای KPI (LastPMDate, MTBF, ...) denormalized هستند و توسط
    /// AssetKpiDenormalizationJob پر می‌شوند — نه ورودی دستی.
    /// </summary>
    public class AssetEntity : BaseEntity, IShareable
    {
        // ===== شناسایی =====
        public int CatalogId { get; set; }

        /// <summary>شناسه سیستمی/حسابداری — unique.</summary>
        [Required, MaxLength(50)]
        public string AssetNumber { get; set; } = string.Empty;

        /// <summary>شناسه عملیاتی/مهندسی (ISA-5.1) — مثل P-101A. unique (با filter).</summary>
        [MaxLength(50)]
        public string? TagNumber { get; set; }

        [Required, MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? SerialNumber { get; set; }

        [MaxLength(100)]
        public string? LocationBasedCode { get; set; }

        [MaxLength(100)]
        public string? Barcode { get; set; }

        [MaxLength(100)]
        public string? RFID { get; set; }

        [MaxLength(200)]
        public string? QRCode { get; set; }

        // ===== سلسله‌مراتب =====
        /// <summary>والد در سلسله‌مراتب تجهیزات (تک‌والدی).</summary>
        public int? ParentAssetId { get; set; }

        // ===== موقعیت و متصدی =====
        public int? LocationId { get; set; }
        public int? CurrentHolderId { get; set; }

        // ===== طبقه‌بندی =====
        /// <summary>بحرانیت بر اساس FMEA/RCM (SystemEnumTypes.MaintenanceCriticality).</summary>
        public int? CriticalityId { get; set; }

        public bool IsSafetyCritical { get; set; }

        // ===== وضعیت و شرایط =====
        public int StatusId { get; set; }             // SystemEnumTypes.AssetStatus
        public int? ConditionId { get; set; }          // SystemEnumTypes.Condition

        /// <summary>وضعیت چرخه عمر (SystemEnumTypes.LifecycleState: Planned/Installed/Idle/Retired/Disposed).</summary>
        public int? LifecycleStateId { get; set; }

        // ===== خرید و تأمین =====
        [MaxLength(200)]
        public string? Supplier { get; set; }          // در فاز بعد به SupplierId تبدیل می‌شود

        [MaxLength(100)]
        public string? PurchaseOrderNumber { get; set; }

        public decimal? PurchasePrice { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public DateTime? InstallationDate { get; set; }

        /// <summary>راه‌اندازی — جدا از Purchase/Installation.</summary>
        public DateTime? CommissioningDate { get; set; }

        /// <summary>خارج از سرویس.</summary>
        public DateTime? DecommissionDate { get; set; }

        /// <summary>اسقاط.</summary>
        public DateTime? DisposalDate { get; set; }

        public DateTime? WarrantyStartDate { get; set; }
        public DateTime? WarrantyEndDate { get; set; }

        // ===== شناسنامهٔ تجهیزات =====
        /// <summary>مشخصات فنی (JSON).</summary>
        public string? TechnicalSpecs { get; set; }

        [MaxLength(200)]
        public string? Manufacturer { get; set; }

        [MaxLength(200)]
        public string? Model { get; set; }

        public string? Description { get; set; }

        // ===== کالیبراسیون =====
        public bool IsCalibrationRequired { get; set; }
        public int? CalibrationIntervalDays { get; set; }

        // ===== نشانهٔ دادهٔ پیش‌فرض سیستم =====
        public bool IsSystemDefault { get; set; }

        // ===== مالکیت و دید (IShareable) =====
        public int? OwnerOrgUnitId { get; set; }
        public AssetOrigin Origin { get; set; } = AssetOrigin.Unknown;
        public VisibilityLevel Visibility { get; set; } = VisibilityLevel.Organization;
        public DateTime? VisibilityChangedDate { get; set; }
        public int? VisibilityChangedById { get; set; }

        // ===== Denormalized KPI (توسط AssetKpiDenormalizationJob) =====
        public DateTime? LastPMDate { get; set; }
        public DateTime? NextPMDate { get; set; }
        public DateTime? LastCorrectiveDate { get; set; }
        public DateTime? LastFailureDate { get; set; }
        public decimal? CurrentOperatingHours { get; set; }
        public decimal? CurrentOperatingCycles { get; set; }
        public decimal? TotalOperatingHours { get; set; }
        public int? TotalFailureCount { get; set; }
        public decimal? MTBFHours { get; set; }
        public decimal? MTTRHours { get; set; }
        public decimal? AvailabilityPercent { get; set; }
        public decimal? TotalMaintenanceCost { get; set; }
        public int? OpenWorkOrderCount { get; set; }
        public DateTime? LastCalibrationDate { get; set; }
        public DateTime? NextCalibrationDate { get; set; }
        public DateTime? KpiLastUpdated { get; set; }

        // ===== Computed Column (DB) — همیشه به‌روز و queryable =====
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public bool IsUnderWarranty { get; private set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public int? AgeInDays { get; private set; }

        // ===== NotMapped — فقط نمایش =====
        [NotMapped]
        public string DisplayName => $"{AssetNumber} - {Title}";

        [NotMapped]
        public string WarrantyStatusText => IsUnderWarranty ? "Under Warranty" : "Out of Warranty";

        // ===== کنترل همزمانی =====
        [Timestamp]
        public byte[]? RowVersion { get; set; }

        // ===== روابط =====
        public virtual CatalogEntity Catalog { get; set; } = null!;
        public virtual AssetEntity? ParentAsset { get; set; }
        public virtual ICollection<AssetEntity> ChildAssets { get; set; } = new List<AssetEntity>();
        public virtual LocationEntity? Location { get; set; }
        public virtual MemberEntity? CurrentHolder { get; set; }
        public virtual SystemEnumEntity Status { get; set; } = null!;
        public virtual SystemEnumEntity? Condition { get; set; }
        public virtual SystemEnumEntity? Criticality { get; set; }
        public virtual SystemEnumEntity? LifecycleState { get; set; }
        public virtual OrganizationUnitEntity? OwnerOrgUnit { get; set; }
        public virtual UserEntity? VisibilityChangedBy { get; set; }

        public virtual ICollection<AssetLocationHistoryEntity> LocationHistory { get; set; }
            = new List<AssetLocationHistoryEntity>();

        public virtual ICollection<AssetStatusHistoryEntity> StatusHistory { get; set; }
            = new List<AssetStatusHistoryEntity>();

        public virtual ICollection<MaintenanceActivityAssignmentEntity> MaintenanceActivities { get; set; }
            = new List<MaintenanceActivityAssignmentEntity>();

        public virtual ICollection<AssetTransactionEntity> Transactions { get; set; }
            = new List<AssetTransactionEntity>();

        public virtual ICollection<ReservationEntity> Reservations { get; set; }
            = new List<ReservationEntity>();

        public virtual ICollection<WorkOrderEntity> MaintenanceRecords { get; set; }
            = new List<WorkOrderEntity>();

        public virtual ICollection<AssetTaggingEntity> Taggings { get; set; }
            = new List<AssetTaggingEntity>();

        public virtual ICollection<AssetAttributeEntity> Attributes { get; set; }
            = new List<AssetAttributeEntity>();

        public virtual ICollection<MaintenanceChecklistAssignmentEntity> ChecklistAssignments { get; set; }
            = new List<MaintenanceChecklistAssignmentEntity>();

        public virtual ICollection<AssetComponentEntity> Components { get; set; }
            = new List<AssetComponentEntity>();
    }

    public enum AssetOrigin
    {
        Unknown = 0,
        Purchased = 1,
        Salvaged = 2,
        Transferred = 3,
        Donated = 4
    }
}

