using Core.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Core.Entities
{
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

        public VarianceResolution? VarianceResolution { get; set; }   // ⭐ enum (VarianceResolution) — smallint؛ جایگزین VarianceResolutionId + navigation
        public string? VarianceExplanation { get; set; }
        public bool RequiresApproval { get; set; } = false;
        public bool IsApproved { get; set; } = false;
        public bool AdjustmentCreated { get; set; } = false;
        public int? StockAdjustmentDocumentId { get; set; }

        public DateTime? CountedDate { get; set; }
        public string? CountedBy { get; set; }
        public DateTime? VerifiedDate { get; set; }
        public string? VerifiedBy { get; set; }

        public Condition? ItemCondition { get; set; }   // ⭐ enum (Condition) — smallint؛ جایگزین ItemConditionId + navigation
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

    /// <summary>روش برخورد با اختلاف. مقدارها = Code رکوردهای SystemEnums (ریشهٔ «VarianceResolution»)؛ در دیتابیس به‌صورت smallint ذخیره می‌شود.</summary>
    [SystemEnumFamily("VarianceResolution", Title = "روش برخورد با اختلاف", Description = "تعدیل، بررسی، پذیرش")]
    public enum VarianceResolution : short
    {
        [EnumMeta("تعدیل", Description = "اصلاح موجودی بر اساس شمارش")]
        Adjust = 290,
        [EnumMeta("بررسی", Description = "نیاز به بررسی بیشتر")]
        Investigate = 291,
        [EnumMeta("پذیرش", Description = "پذیرش اختلاف بدون تغییر")]
        Accept = 292,
    }

}
