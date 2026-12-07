// Application/DTOs/Asset/AssetDto.cs
using Application.DTOs.Maintenance;
using Core.Entities;
using Core.Enums;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Asset
{
        // ===================== Detail =====================
        public class AssetDto : BaseDto
        {
            public int CatalogId { get; set; }
            public string? CatalogCode { get; set; }
            public string? CatalogTitle { get; set; }

            public string AssetNumber { get; set; } = string.Empty;
            public string? TagNumber { get; set; }
            public string Title { get; set; } = string.Empty;
            public string? SerialNumber { get; set; }
            public string? LocationBasedCode { get; set; }
            public string? Barcode { get; set; }
            public string? RFID { get; set; }
            public string? QRCode { get; set; }

            public int? ParentAssetId { get; set; }
            public string? ParentAssetNumber { get; set; }

            public int? LocationId { get; set; }
            public string? LocationName { get; set; }

            public int? CurrentHolderId { get; set; }
            public string? CurrentHolderName { get; set; }

            public MaintenanceCriticality? Criticality { get; set; }
            public string? CriticalityName { get; set; }
            public bool IsSafetyCritical { get; set; }

            public AssetStatus Status { get; set; }
            public string? StatusName { get; set; }

            public Condition? Condition { get; set; }
            public string? ConditionName { get; set; }

            public LifecycleState? LifecycleState { get; set; }
            public string? LifecycleStateName { get; set; }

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
            public bool IsUnderWarranty { get; set; }

            public string? TechnicalSpecs { get; set; }
            public string? Manufacturer { get; set; }
            public string? Model { get; set; }
            public string? Description { get; set; }

            public bool IsCalibrationRequired { get; set; }
            public int? CalibrationIntervalDays { get; set; }
            public DateTime? LastCalibrationDate { get; set; }
            public DateTime? NextCalibrationDate { get; set; }

            public int OwnerOrgUnitId { get; set; }
            public string? OwnerOrgUnitName { get; set; }
            public AssetOrigin Origin { get; set; }
            public string? OriginName { get; set; }
            public VisibilityLevel Visibility { get; set; }
            public string? VisibilityName { get; set; }

            // KPIها
            public DateTime? LastPMDate { get; set; }
            public DateTime? NextPMDate { get; set; }
            public DateTime? LastCorrectiveDate { get; set; }
            public DateTime? LastFailureDate { get; set; }
            public decimal? CurrentOperatingHours { get; set; }
            public decimal? TotalOperatingHours { get; set; }
            public int? TotalFailureCount { get; set; }
            public decimal? MTBFHours { get; set; }
            public decimal? MTTRHours { get; set; }
            public decimal? AvailabilityPercent { get; set; }
            public decimal? TotalMaintenanceCost { get; set; }
            public int? OpenWorkOrderCount { get; set; }

            public string DisplayName => $"{AssetNumber} - {Title}";

            // لیست‌های مرتبط
            public List<AssetAttributeDto> Attributes { get; set; } = new();
            public List<AssetComponentDto> Components { get; set; } = new();
            public string? PrimaryImageUrl { get; set; }
            public string? ImageSource { get; set; }
            public List<AssetTaggingDto> Taggings { get; set; } = new();
        }

        // ===================== List =====================
        public class AssetListDto : BaseDto
        {
            public string? PrimaryImageUrl { get; set; }
            public string? ImageSource { get; set; }
            public string AssetNumber { get; set; } = string.Empty;
            public string? TagNumber { get; set; }
            public string Title { get; set; } = string.Empty;
            public string? CatalogTitle { get; set; }
            public string? LocationName { get; set; }
            public AssetStatus Status { get; set; }
            public string? StatusName { get; set; }
            public Condition? Condition { get; set; }
            public string? ConditionName { get; set; }
            public MaintenanceCriticality? Criticality { get; set; }
            public string? CriticalityName { get; set; }
            public string? OwnerOrgUnitName { get; set; }
            public DateTime? NextPMDate { get; set; }
            public int? OpenWorkOrderCount { get; set; }
        }

        // ===================== Create =====================
        public class AssetCreateDto
        {
            public int CatalogId { get; set; }

            [Required, MaxLength(50)]
            public string AssetNumber { get; set; } = string.Empty;

            [MaxLength(50)]
            public string? TagNumber { get; set; }

            [Required, MaxLength(200)]
            public string Title { get; set; } = string.Empty;

            [MaxLength(100)]
            public string? SerialNumber { get; set; }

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

            public string? Manufacturer { get; set; }
            public string? Model { get; set; }
            public string? Description { get; set; }
            public string? TechnicalSpecs { get; set; }

            public bool IsCalibrationRequired { get; set; }
            public int? CalibrationIntervalDays { get; set; }

            public int OwnerOrgUnitId { get; set; }
            public AssetOrigin Origin { get; set; } = AssetOrigin.Purchased;
            public VisibilityLevel Visibility { get; set; } = VisibilityLevel.Organization;
        }

        // ===================== Update =====================
        public class AssetUpdateDto
        {
            [MaxLength(50)]
            public string? TagNumber { get; set; }

            [Required, MaxLength(200)]
            public string Title { get; set; } = string.Empty;

            [MaxLength(100)]
            public string? SerialNumber { get; set; }

            public int? ParentAssetId { get; set; }
            public int? LocationId { get; set; }
            public int? CurrentHolderId { get; set; }

            public MaintenanceCriticality? Criticality { get; set; }
            public bool IsSafetyCritical { get; set; }

            public AssetStatus Status { get; set; }
            public Condition? Condition { get; set; }
            public LifecycleState? LifecycleState { get; set; }

            public string? Description { get; set; }
            public string? TechnicalSpecs { get; set; }

            public bool IsCalibrationRequired { get; set; }
            public int? CalibrationIntervalDays { get; set; }

            public VisibilityLevel Visibility { get; set; }
        }
}