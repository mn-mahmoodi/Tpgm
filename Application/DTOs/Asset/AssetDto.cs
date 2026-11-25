// Application/DTOs/Asset/AssetDto.cs
using Application.DTOs.Maintenance;
using Core.Entities;
using Core.Enums;

namespace Application.DTOs.Asset
{
    /// <summary>DTO کامل — برای مشاهده جزئیات</summary>
    public class AssetDto : BaseDto<int>
    {
        public int CatalogId { get; set; }
        public string AssetNumber { get; set; } = string.Empty;
        public string? TagNumber { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? SerialNumber { get; set; }
        public string? LocationBasedCode { get; set; }
        public string? Barcode { get; set; }
        public string? RFID { get; set; }
        public string? QRCode { get; set; }

        public int? ParentAssetId { get; set; }
        public int? LocationId { get; set; }
        public int? CurrentHolderId { get; set; }

        // ⭐ enum ها (بدون Id)
        public MaintenanceCriticality? Criticality { get; set; }
        public bool IsSafetyCritical { get; set; }
        public AssetStatus Status { get; set; }
        public Condition? Condition { get; set; }
        public LifecycleState? LifecycleState { get; set; }

        // خرید و تأمین
        public string? Supplier { get; set; }
        public string? PurchaseOrderNumber { get; set; }
        public decimal? PurchasePrice { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public DateTime? InstallationDate { get; set; }
        public DateTime? CommissioningDate { get; set; }
        public DateTime? DecommissionDate { get; set; }
        public DateTime? DisposalDate { get; set; }
        public DateTime? WarrantyStartDate { get; set; }
        public DateTime? WarrantyEndDate { get; set; }

        // شناسنامه
        public string? TechnicalSpecs { get; set; }
        public string? Manufacturer { get; set; }
        public string? Model { get; set; }
        public string? Description { get; set; }

        // کالیبراسیون
        public bool IsCalibrationRequired { get; set; }
        public int? CalibrationIntervalDays { get; set; }

        public bool IsSystemDefault { get; set; }

        // ⭐ مالکیت و دید (IShareable)
        public int OwnerOrgUnitId { get; set; }
        public AssetOrigin Origin { get; set; }
        public VisibilityLevel Visibility { get; set; }
        public DateTime? VisibilityChangedDate { get; set; }
        public int? VisibilityChangedById { get; set; }

        // ===== KPI ها (فقط خواندنی) =====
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

        // Computed
        public bool IsUnderWarranty { get; set; }
        public int? AgeInDays { get; set; }

        // Navigation names (projection)
        public string? CatalogItemCode { get; set; }
        public string? CatalogTitle { get; set; }
        public string? LocationName { get; set; }
        public string? CurrentHolderName { get; set; }
        public string? OwnerOrgUnitName { get; set; }
        public string? PrimaryImageUrl { get; set; }

        // Collections
        public List<AssetLocationHistoryDto> LocationHistory { get; set; } = new();
        public List<MaintenanceActivityAssignmentDto> MaintenanceActivities { get; set; } = new();
        public List<AssetComponentDto> Components { get; set; } = new();
    }

    /// <summary>DTO سبک برای لیست</summary>
    public class AssetListDto : BaseDto<int>
    {
        public int CatalogId { get; set; }
        public string AssetNumber { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string? SerialNumber { get; set; }
        public string? Barcode { get; set; }
        public string? LocationBasedCode { get; set; }
        public int? LocationId { get; set; }
        public string? LocationName { get; set; }
        public int? CurrentHolderId { get; set; }

        public AssetStatus Status { get; set; }
        public string? StatusName { get; set; }
        public Condition? Condition { get; set; }
        public string? ConditionName { get; set; }

        public string? CatalogTitle { get; set; }
        public string? CatalogItemCode { get; set; }

        public int OwnerOrgUnitId { get; set; }
        public string? OwnerOrgUnitName { get; set; }

        public string? PrimaryImageUrl { get; set; }
        public string? ImageSource { get; set; } // "asset" | "catalog" | "none"
    }

    /// <summary>DTO ایجاد — بدون فیلدهای سیستمی و KPI</summary>
    public class AssetCreateDto
    {
        public int CatalogId { get; set; }
        public string AssetNumber { get; set; } = string.Empty;
        public string? TagNumber { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? SerialNumber { get; set; }
        public string? LocationBasedCode { get; set; }
        public string? Barcode { get; set; }
        public string? RFID { get; set; }
        public string? QRCode { get; set; }
        public int? ParentAssetId { get; set; }
        public int? LocationId { get; set; }
        public int? CurrentHolderId { get; set; }

        public MaintenanceCriticality? Criticality { get; set; }
        public bool IsSafetyCritical { get; set; }
        public AssetStatus Status { get; set; } = AssetStatus.Available;
        public Condition? Condition { get; set; }
        public LifecycleState? LifecycleState { get; set; }

        public string? Supplier { get; set; }
        public string? PurchaseOrderNumber { get; set; }
        public decimal? PurchasePrice { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public DateTime? InstallationDate { get; set; }
        public DateTime? CommissioningDate { get; set; }
        public DateTime? DecommissionDate { get; set; }
        public DateTime? DisposalDate { get; set; }
        public DateTime? WarrantyStartDate { get; set; }
        public DateTime? WarrantyEndDate { get; set; }

        public string? TechnicalSpecs { get; set; }
        public string? Manufacturer { get; set; }
        public string? Model { get; set; }
        public string? Description { get; set; }

        public bool IsCalibrationRequired { get; set; }
        public int? CalibrationIntervalDays { get; set; }

        public int OwnerOrgUnitId { get; set; }
        public AssetOrigin Origin { get; set; } = AssetOrigin.Unknown;
        public VisibilityLevel Visibility { get; set; } = VisibilityLevel.Organization;

        public List<MaintenanceActivityAssignmentDto> MaintenanceActivities { get; set; } = new();
        public List<AssetComponentDto> Components { get; set; } = new();
    }

    /// <summary>DTO ویرایش — بدون فیلدهای سیستمی، KPI و AssetNumber (اگر غیرقابل تغییر باشد)</summary>
    public class AssetUpdateDto
    {
        public string AssetNumber { get; set; } = string.Empty; // اگر قابل تغییر است
        public string? TagNumber { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? SerialNumber { get; set; }
        public string? LocationBasedCode { get; set; }
        public string? Barcode { get; set; }
        public string? RFID { get; set; }
        public string? QRCode { get; set; }

        public int? ParentAssetId { get; set; }
        public int? LocationId { get; set; }
        public int? CurrentHolderId { get; set; }

        public MaintenanceCriticality? Criticality { get; set; }
        public bool IsSafetyCritical { get; set; }
        public AssetStatus Status { get; set; }
        public Condition? Condition { get; set; }
        public LifecycleState? LifecycleState { get; set; }

        public string? Supplier { get; set; }
        public string? PurchaseOrderNumber { get; set; }
        public decimal? PurchasePrice { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public DateTime? InstallationDate { get; set; }
        public DateTime? CommissioningDate { get; set; }
        public DateTime? DecommissionDate { get; set; }
        public DateTime? DisposalDate { get; set; }
        public DateTime? WarrantyStartDate { get; set; }
        public DateTime? WarrantyEndDate { get; set; }

        public string? TechnicalSpecs { get; set; }
        public string? Manufacturer { get; set; }
        public string? Model { get; set; }
        public string? Description { get; set; }

        public bool IsCalibrationRequired { get; set; }
        public int? CalibrationIntervalDays { get; set; }

        public int OwnerOrgUnitId { get; set; }
        public AssetOrigin Origin { get; set; }
        public VisibilityLevel Visibility { get; set; }

        public List<MaintenanceActivityAssignmentDto> MaintenanceActivities { get; set; } = new();
        public List<AssetComponentDto> Components { get; set; } = new();
    }
}