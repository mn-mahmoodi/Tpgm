using Core.Entities.ActivityReport;
using Core.Enums;
using System.ComponentModel.DataAnnotations;

namespace Core.Entities
{
    /// <summary>
    /// تاریخچه تغییرات وضعیت دارایی.
    /// هر تغییر وضعیت از هر منبعی در این جدول ثبت می‌شود.
    /// رکورد جاری: ToDate = null.
    /// </summary>
    public class AssetStatusHistoryEntity : BaseEntity
    {
        public int AssetId { get; set; }

        // ===== وضعیت =====
        /// <summary>وضعیت جدید (SystemEnumTypes.AssetStatus).</summary>
        public AssetStatus Status { get; set; } = AssetStatus.Available;   // ⭐ enum (AssetStatus) — smallint؛ جایگزین StatusId + navigation

        /// <summary>وضعیت قبلی (برای ردیابی تغییر).</summary>
        public AssetStatus? PreviousStatus { get; set; }   // ⭐ enum (AssetStatus) — smallint؛ جایگزین PreviousStatusId + navigation

        // ===== بازه زمانی اعتبار =====
        /// <summary>شروع بازه اعتبار این وضعیت.</summary>
        public DateTime FromDate { get; set; }

        /// <summary>پایان بازه اعتبار. null = رکورد جاری (فعال).</summary>
        public DateTime? ToDate { get; set; }

        // ===== منبع تغییر =====
        public MaintenanceSourceType ChangeSourceType { get; set; } = MaintenanceSourceType.ActivityReportAttributeValue;   // ⭐ enum (AssetStatusChangeSource) — smallint؛ جایگزین ChangeSourceTypeId + navigation

        /// <summary>شناسه منبع (polymorphic).</summary>
        public int? SourceId { get; set; }

        // ===== متادیتا =====
        [MaxLength(1000)]
        public string? Remarks { get; set; }

        // ===== روابط =====
        public virtual AssetEntity Asset { get; set; } = null!;
    }

}