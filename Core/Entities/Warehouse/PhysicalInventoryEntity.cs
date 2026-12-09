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
        Cancelled = 284,
        [EnumMeta("تأییدشده")] Approved = 285,
        [EnumMeta("ثبت‌شده")] Posted = 286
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
