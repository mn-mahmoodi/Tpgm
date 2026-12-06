using Core.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Core.Entities
{
    public class PhysicalInventoryEntity : BaseEntity
    {
        public string CountNumber { get; set; } = string.Empty;
        public DateTime CountDate { get; set; }
        public int WarehouseId { get; set; }
        public int? LocationId { get; set; }

        public InventoryCountType CountType { get; set; } = InventoryCountType.Periodic;
        public DateTime? ScheduledDate { get; set; }
        public int? FiscalYearId { get; set; }

        public InventoryCountStatus Status { get; set; } = InventoryCountStatus.Planned;

        public int CountById { get; set; }
        public string? CountByName { get; set; }
        public int? VerifiedById { get; set; }
        public string? VerifiedByName { get; set; }
        public int? ApprovedById { get; set; }
        public string? ApprovedByName { get; set; }

        public int TotalItemsCounted { get; set; }
        public int ItemsWithVariance { get; set; }
        public decimal TotalVarianceValue { get; set; }
        public decimal VariancePercentage { get; set; }
        public bool IsBlindCount { get; set; } = false;

        public DateTime? StartedDate { get; set; }
        public DateTime? CompletedDate { get; set; }
        public DateTime? VerifiedDate { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public DateTime? PostedDate { get; set; }

        public bool FreezeStockMovements { get; set; } = false;
        public DateTime? FreezeStartDate { get; set; }
        public DateTime? FreezeEndDate { get; set; }
        public DateTime? CutoffDateTime { get; set; }

        public string? Remarks { get; set; }
        public string? Conclusion { get; set; }

        public virtual WarehouseEntity Warehouse { get; set; } = null!;
        public virtual LocationEntity? Location { get; set; }
        public virtual FiscalYearEntity? FiscalYear { get; set; }
        public virtual ICollection<PhysicalInventoryItemEntity> Items { get; set; } = new List<PhysicalInventoryItemEntity>();
    }

    public class PhysicalInventoryItemEntity : BaseEntity
    {
        public int PhysicalInventoryId { get; set; }
        public int CatalogId { get; set; }
        public int InventoryBalanceId { get; set; }
        public int? StorageLocationId { get; set; }

        public string? BatchNumber { get; set; }
        public string? LotNumber { get; set; }
        public string? SerialNumbers { get; set; }

        public decimal SystemQuantity { get; set; }
        public decimal PhysicalQuantity { get; set; }
        public decimal UnitCost { get; set; }

        public bool IsRecounted { get; set; } = false;
        public int RecountNumber { get; set; } = 0;
        public decimal? OriginalCountQuantity { get; set; }
        public string? RecountReason { get; set; }

        public VarianceResolution? VarianceResolution { get; set; }
        public string? VarianceExplanation { get; set; }
        public bool RequiresApproval { get; set; } = false;
        public bool IsApproved { get; set; } = false;
        public bool AdjustmentCreated { get; set; } = false;
        public int? StockAdjustmentDocumentId { get; set; }

        public DateTime? CountedDate { get; set; }
        public string? CountedBy { get; set; }
        public DateTime? VerifiedDate { get; set; }
        public string? VerifiedBy { get; set; }

        public Condition? ItemCondition { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public string? Remarks { get; set; }

        [NotMapped] public decimal Variance => PhysicalQuantity - SystemQuantity;
        [NotMapped] public decimal VariancePercentage => SystemQuantity > 0 ? (Variance / SystemQuantity) * 100 : 0;
        [NotMapped] public decimal AbsoluteVariance => Math.Abs(Variance);
        [NotMapped] public decimal SystemValue => SystemQuantity * UnitCost;
        [NotMapped] public decimal PhysicalValue => PhysicalQuantity * UnitCost;
        [NotMapped] public decimal VarianceValue => Variance * UnitCost;

        public virtual PhysicalInventoryEntity PhysicalInventory { get; set; } = null!;
        public virtual CatalogEntity Catalog { get; set; } = null!;
        public virtual InventoryBalanceEntity InventoryBalance { get; set; } = null!;
        public virtual LocationEntity? StorageLocation { get; set; }
        public virtual StockDocumentEntity? StockAdjustmentDocument { get; set; }
    }

    public enum InventoryCountType : short
    {
        [EnumMeta("دوره‌ای")]
        Periodic = 270,

        [EnumMeta("چرخشی")]
        Cycle = 271,

        [EnumMeta("تصادفی")]
        Random = 272
    }

    public enum InventoryCountStatus : short
    {
        [EnumMeta("برنامه‌ریزی")]
        Planned = 280,

        [EnumMeta("در حال اجرا")]
        InProgress = 281,

        [EnumMeta("تکمیل")]
        Completed = 282,

        [EnumMeta("تأیید")]
        Verified = 283,

        [EnumMeta("لغو")]
        Cancelled = 284
    }

    public enum VarianceResolution : short
    {
        [EnumMeta("تعدیل")]
        Adjust = 290,

        [EnumMeta("بررسی")]
        Investigate = 291,

        [EnumMeta("پذیرش")]
        Accept = 292
    }
}
