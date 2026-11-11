using Application.DTOs.Maintenance;
using Core.Entities;
using Core.Enums;

namespace Application.DTOs.Asset
{
    public class AssetDto : BaseDto<int>
    {
        public int CatalogId { get; set; }
        public string AssetNumber { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string? SerialNumber { get; set; }
        public string? LocationBasedCode { get; set; }
        public string? Barcode { get; set; }
        public string? RFID { get; set; }
        public string? QRCode { get; set; }
        public int? LocationId { get; set; }
        public int? CurrentHolderId { get; set; }

        // ⭐ enum (XxxId حذف شد)
        public AssetStatus Status { get; set; }
        public Condition? Condition { get; set; }            // Entity: Condition? nullable
        public MaintenanceCriticality? Criticality { get; set; }
        public LifecycleState? LifecycleState { get; set; }
        public AssetOrigin Origin { get; set; } = AssetOrigin.Unknown;
        public VisibilityLevel Visibility { get; set; } = VisibilityLevel.Organization;

        // Acquisition
        public DateTime? AcquisitionDate { get; set; }
        public decimal? AcquisitionCost { get; set; }
        public string? Supplier { get; set; }
        public string? PurchaseOrderNumber { get; set; }

        // Library
        public string? CallNumber { get; set; }
        public string? DeweyDecimal { get; set; }
        public string? Edition { get; set; }
        public string? Volume { get; set; }
        public int? CopyNumber { get; set; }
        public bool IsReferenceCopy { get; set; }

        // Maintenance
        public DateTime? LastInventoryDate { get; set; }
        public DateTime? LastMaintenanceDate { get; set; }
        public DateTime? NextMaintenanceDate { get; set; }
        public string? MaintenanceNotes { get; set; }

        // Navigation names
        public string? CatalogItemCode { get; set; }
        public string CatalogTitle { get; set; } = string.Empty;
        public string? LocationName { get; set; }
        public string? CurrentHolderName { get; set; }
        public decimal? PurchasePrice { get; set; }

        public string? Manufacturer { get; set; }
        public string? Model { get; set; }
        public DateTime? InstallationDate { get; set; }
        public string? CountryOfOrigin { get; set; }
        public int? DepartmentId { get; set; }
        public string? RoomNumber { get; set; }
        public DateTime? WarrantyStartDate { get; set; }
        public DateTime? WarrantyEndDate { get; set; }
        public int? ServiceIntervalDays { get; set; }
        public string? TechnicalSpecsJson { get; set; }
        public string? IdentityCardImageUrl { get; set; }
        public string? ManualDocumentUrl { get; set; }
        public string? Description { get; set; }

        public List<AssetLocationHistoryDto> LocationHistory { get; set; } = new();
        public List<MaintenanceActivityAssignmentDto> MaintenanceActivities { get; set; } = new();
        public List<AssetComponentDto> Components { get; set; } = new();
    }

    public class AssetListDto : BaseDto<int>
    {
        public int CatalogId { get; set; }
        public string AssetNumber { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string? SerialNumber { get; set; }
        public int? LocationId { get; set; }
        public int? CurrentHolderId { get; set; }

        // ⭐ enum (بدون Id)
        public AssetStatus Status { get; set; }
        public Condition? Condition { get; set; }

        public DateTime? AcquisitionDate { get; set; }
        public string CatalogTitle { get; set; } = string.Empty;
        public string? Barcode { get; set; }
        public string? LocationBasedCode { get; set; }
        public string? CatalogItemCode { get; set; }
        public string? LocationName { get; set; }

        // ⭐ نام‌های نمایشی — از IEnumLabelProvider پر می‌شوند
        public string? StatusName { get; set; }
        public string? ConditionName { get; set; }

        public string? PrimaryImageUrl { get; set; }
        public string? ImageSource { get; set; }             // "asset" | "catalog" | "none"
    }

}

