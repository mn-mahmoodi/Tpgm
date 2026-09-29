using Core.Entities.OperationReport;

namespace Core.Entities
{
    /// <summary>
    /// تاریخچه تغییرات وضعیت دارایی
    /// هر تغییر وضعیت از هر منبعی در این جدول ثبت می‌شود
    /// </summary>
    public class AssetStatusEntity : BaseEntity
    {
        /// <summary>
        /// دارایی مرتبط (اجباری)
        /// </summary>
        public int AssetId { get; set; }

        /// <summary>
        /// وضعیت جدید (SystemEnumTypes.AssetStatus)
        /// </summary>
        public int StatusId { get; set; }

        /// <summary>
        /// وضعیت قبلی (برای ردیابی تغییر)
        /// </summary>
        public int? PreviousStatusId { get; set; }

        // ===== منبع تغییر =====
        /// <summary>
        /// نوع منبع تغییر (SystemEnumTypes.AssetStatusChangeSource)
        /// 1=OperationReport, 2=WorkOrder, 3=Borrow, 4=Return,
        /// 5=Transfer, 6=Disposal, 7=ManualEntry
        /// </summary>
        public int ChangeSourceTypeId { get; set; }

        /// <summary>
        /// شناسه منبع (Polymorphic)
        /// - اگر منبع Transaction باشد → TransactionId
        /// - اگر منبع WorkOrder باشد → WorkOrderId
        /// - اگر منبع Report باشد → ReportId (در فیلد جداگانه)
        /// </summary>
        public int? SourceId { get; set; }

        // ===== ارجاع به گزارش (اگر منبع Report باشد) =====
        public int? OperationReportId { get; set; }
        public int? OperationReportItemId { get; set; }
        public int? AttributeId { get; set; }

        // ===== اطلاعات تغییر =====
        public string? Remarks { get; set; }
        public DateTime ChangedAt { get; set; } = DateTime.UtcNow;
        public int? ChangedById { get; set; }

        // ===== روابط =====
        public virtual AssetEntity Asset { get; set; } = null!;
        public virtual SystemEnumEntity Status { get; set; } = null!;
        public virtual SystemEnumEntity? PreviousStatus { get; set; }
        public virtual SystemEnumEntity ChangeSourceType { get; set; } = null!;
        public virtual OperationReportEntity? OperationReport { get; set; }
        public virtual OperationReportItemEntity? OperationReportItem { get; set; }
        public virtual OperationReportAttributeEntity? Attribute { get; set; }
        public virtual UserEntity? ChangedBy { get; set; }
    }
}
