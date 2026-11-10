using Core.Enums;
using System;
using System.Collections.Generic;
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

        public InventoryCountType CountType { get; set; } = InventoryCountType.Periodic;   // ⭐ enum (InventoryCountType) — smallint؛ جایگزین CountTypeId + navigation
        public DateTime? ScheduledDate { get; set; }
        public int? FiscalYearId { get; set; }

        public InventoryCountStatus Status { get; set; } = InventoryCountStatus.Planned;   // ⭐ enum (InventoryCountStatus) — smallint؛ جایگزین StatusId + navigation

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
        public int? LastTransactionId { get; set; }

        public string? Remarks { get; set; }
        public string? Conclusion { get; set; }
        public string? AttachmentIds { get; set; }

        public virtual WarehouseEntity Warehouse { get; set; } = null!;
        public virtual LocationEntity? Location { get; set; }
        public virtual FiscalYearEntity? FiscalYear { get; set; }
        public virtual ICollection<PhysicalInventoryItemEntity> Items { get; set; } = new List<PhysicalInventoryItemEntity>();
    }

    /// <summary>نوع شمارش موجودی. مقدارها = Code رکوردهای SystemEnums (ریشهٔ «InventoryCountType»)؛ در دیتابیس به‌صورت smallint ذخیره می‌شود.</summary>
    [SystemEnumFamily("InventoryCountType", Title = "نوع شمارش موجودی", Description = "دوره‌ای، چرخشی، تصادفی")]
    public enum InventoryCountType : short
    {
        [EnumMeta("دوره‌ای", Description = "شمارش منظم سالانه/فصلی")]
        Periodic = 270,
        [EnumMeta("چرخشی", Description = "شمارش چرخشی مداوم")]
        Cycle = 271,
        [EnumMeta("تصادفی", Description = "شمارش ناگهانی")]
        Random = 272,
    }

    /// <summary>وضعیت شمارش. مقدارها = Code رکوردهای SystemEnums (ریشهٔ «InventoryCountStatus»)؛ در دیتابیس به‌صورت smallint ذخیره می‌شود.</summary>
    [SystemEnumFamily("InventoryCountStatus", Title = "وضعیت شمارش", Description = "برنامه‌ریزی، در حال اجرا، تکمیل و ...")]
    public enum InventoryCountStatus : short
    {
        [EnumMeta("برنامه‌ریزی", Description = "زمان‌بندی شده")]
        Planned = 280,
        [EnumMeta("در حال اجرا", Description = "شمارش در حال انجام")]
        InProgress = 281,
        [EnumMeta("تکمیل", Description = "شمارش پایان یافته")]
        Completed = 282,
        [EnumMeta("تأیید", Description = "تأیید نهایی")]
        Verified = 283,
        [EnumMeta("لغو", Description = "شمارش لغو شده")]
        Cancelled = 284,
    }

}
