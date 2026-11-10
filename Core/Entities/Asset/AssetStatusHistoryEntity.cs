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
        /// <summary>
        /// نوع منبع تغییر (SystemEnumTypes.AssetStatusChangeSource):
        /// 1=ActivityReport, 2=WorkOrder, 3=Borrow, 4=Return,
        /// 5=Transfer, 6=Disposal, 7=ManualEntry
        /// </summary>
        public AssetStatusChangeSource ChangeSourceType { get; set; } = AssetStatusChangeSource.OperationReport;   // ⭐ enum (AssetStatusChangeSource) — smallint؛ جایگزین ChangeSourceTypeId + navigation

        /// <summary>شناسه منبع (polymorphic).</summary>
        public int? SourceId { get; set; }

        // ===== ارجاع به گزارش (اگر منبع Report باشد) =====
        public int? ActivityReportId { get; set; }
        public int? ActivityReportItemId { get; set; }
        public int? AttributeId { get; set; }

        // ===== ارجاع به نتیجه فعالیت نگهداری =====
        public int? SourceMaintenanceActivityResultId { get; set; }

        // ===== متادیتا =====
        [MaxLength(1000)]
        public string? Remarks { get; set; }

        public int? ChangedById { get; set; }
        public DateTime ChangedAt { get; set; } = DateTime.UtcNow;
        // ===== روابط =====
        public virtual AssetEntity Asset { get; set; } = null!;
        public virtual ActivityReportEntity? ActivityReport { get; set; }
        public virtual ActivityReportItemEntity? ActivityReportItem { get; set; }
        public virtual ActivityReportAttributeEntity? Attribute { get; set; }
        public virtual MaintenanceActivityResultEntity? SourceMaintenanceActivityResult { get; set; }
        public virtual UserEntity? ChangedBy { get; set; }

        public virtual ICollection<MaintenanceChecklistResultEntity> ChecklistResults { get; set; }
            = new List<MaintenanceChecklistResultEntity>();
    }

    /// <summary>منبع تغییر وضعیت دارایی. مقدارها = Code رکوردهای SystemEnums (ریشهٔ «AssetStatusChangeSource»)؛ در دیتابیس به‌صورت smallint ذخیره می‌شود.</summary>
    [SystemEnumFamily("AssetStatusChangeSource", Title = "منبع تغییر وضعیت دارایی")]
    public enum AssetStatusChangeSource : short
    {
        [EnumMeta("گزارش بهره‌برداری")]
        OperationReport = 1,
        [EnumMeta("دستور کار")]
        WorkOrder = 2,
        [EnumMeta("امانت")]
        Borrow = 3,
        [EnumMeta("بازگشت از امانت")]
        Return = 4,
        [EnumMeta("انتقال")]
        Transfer = 5,
        [EnumMeta("اسقاط")]
        Disposal = 6,
        [EnumMeta("ثبت دستی")]
        ManualEntry = 7,
        [EnumMeta("فعالیت نگهداری")]
        MaintenanceActivity = 8,
    }


}