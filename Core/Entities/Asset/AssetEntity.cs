
using Core.Attributes;
using Core.Entities.Asset;
using Core.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Security.Cryptography.X509Certificates;

namespace Core.Entities
{
    // ============================================================
    //  AssetEntity.cs
    // ============================================================

    public class AssetEntity : BaseEntity, IShareable
    {
        // ===== شناسایی =====
        public int CatalogId { get; set; }

        /// <summary>شناسه سیستمی/حسابداری — یکتا</summary>
        [Required, MaxLength(50)]
        public string AssetNumber { get; set; } = string.Empty;

        /// <summary>شناسه عملیاتی/مهندسی (مثل P-101A)</summary>
        [MaxLength(50)]
        public string? TagNumber { get; set; }

        [Required, MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? SerialNumber { get; set; }

        [MaxLength(100)]
        public string? LocationBasedCode { get; set; }          // کد AKS یا مشابه

        [MaxLength(100)]
        public string? Barcode { get; set; }

        [MaxLength(100)]
        public string? RFID { get; set; }

        [MaxLength(200)]
        public string? QRCode { get; set; }

        // ===== سلسله‌مراتب =====
        public int? ParentAssetId { get; set; }

        // ===== موقعیت و متصدی =====
        public int? LocationId { get; set; }
        public int? CurrentHolderId { get; set; }               // PeopleId یا UserId (بسته به طراحی)

        // ===== طبقه‌بندی =====
        public MaintenanceCriticality? Criticality { get; set; }
        public bool IsSafetyCritical { get; set; }

        // ===== وضعیت و شرایط =====
        public AssetStatus Status { get; set; } = AssetStatus.Available;
        public Condition? Condition { get; set; }
        public LifecycleState? LifecycleState { get; set; }

        // ===== خرید و تأمین =====
        [MaxLength(200)]
        public string? Supplier { get; set; }

        [MaxLength(100)]
        public string? PurchaseOrderNumber { get; set; }

        public decimal? PurchasePrice { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public DateTime? InstallationDate { get; set; }
        public DateTime? CommissioningDate { get; set; }
        public DateTime? DecommissionDate { get; set; }
        public DateTime? DisposalDate { get; set; }

        public DateTime? WarrantyStartDate { get; set; }
        public DateTime? WarrantyEndDate { get; set; }

        // ===== شناسنامه فنی =====
        public string? TechnicalSpecs { get; set; }             // JSON

        [MaxLength(200)]
        public string? Manufacturer { get; set; }

        [MaxLength(200)]
        public string? Model { get; set; }

        public string? Description { get; set; }

        // ===== کالیبراسیون =====
        public bool IsCalibrationRequired { get; set; }
        public int? CalibrationIntervalDays { get; set; }

        public bool IsSystemDefault { get; set; }

        // ===== مالکیت و دید (IShareable) =====
        public int OwnerOrgUnitId { get; set; }
        public AssetOrigin Origin { get; set; } = AssetOrigin.Unknown;
        public VisibilityLevel Visibility { get; set; } = VisibilityLevel.Organization;
        public DateTime? VisibilityChangedDate { get; set; }
        public int? VisibilityChangedById { get; set; }

        // ===== KPIهای denormalized =====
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

        // ===== Computed Columns =====
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public bool IsUnderWarranty { get; private set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public int? AgeInDays { get; private set; }

        // ===== NotMapped =====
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
        public virtual PeopleEntity? CurrentHolder { get; set; }
        public virtual OrganizationUnitEntity? OwnerOrgUnit { get; set; }
        public virtual UserEntity? VisibilityChangedBy { get; set; }

        public virtual ICollection<AssetLocationHistoryEntity> LocationHistory { get; set; } = new List<AssetLocationHistoryEntity>();
        public virtual ICollection<AssetStatusHistoryEntity> StatusHistory { get; set; } = new List<AssetStatusHistoryEntity>();
        public virtual ICollection<AssetTaggingEntity> Taggings { get; set; } = new List<AssetTaggingEntity>();
        public virtual ICollection<AssetAttributeEntity> Attributes { get; set; } = new List<AssetAttributeEntity>();
        public virtual ICollection<AssetComponentEntity> Components { get; set; } = new List<AssetComponentEntity>();
        public virtual ICollection<LoanTransactionEntity> Loans { get; set; } = new List<LoanTransactionEntity>();
        public virtual ICollection<WorkOrderEntity> WorkOrders { get; set; } = new List<WorkOrderEntity>();
        public virtual ICollection<MaintenanceActivityAssignmentEntity> MaintenanceActivities { get; set; } = new List<MaintenanceActivityAssignmentEntity>();
        public virtual ICollection<MaintenanceChecklistAssignmentEntity> ChecklistAssignments { get; set; } = new List<MaintenanceChecklistAssignmentEntity>();
    }

    public enum LifecycleState : short
    {
        [EnumMeta("برنامه‌ریزی‌شده")]
        Planned = 1,

        [EnumMeta("نصب‌شده")]
        Installed = 2,

        [EnumMeta("بلااستفاده")]
        Idle = 3,

        [EnumMeta("بازنشسته")]
        Retired = 4,

        [EnumMeta("اسقاط‌شده")]
        Disposed = 5
    }

    public enum AssetOrigin : short
    {
        [EnumMeta("نامشخص")]
        Unknown = 0,

        [EnumMeta("خریداری شده")]
        Purchased = 1,

        [EnumMeta("بازیابی شده")]
        Salvaged = 2,

        [EnumMeta("منتقل شده")]
        Transferred = 3,

        [EnumMeta("اهدا شده")]
        Donated = 4
    }

}

