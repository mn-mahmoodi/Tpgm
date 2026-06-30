using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Entities
{
    /// <summary>
    /// وضعیت یک تجهیز خاص (هم برای تجهیزات وابسته به واحد و هم مستقل از واحد)
    /// </summary>
    public class EquipmentStatusEntity : BaseEntity
    {
        /// <summary>
        /// ارجاع به گزارش اصلی (الزامی)
        /// </summary>
        public int OperationReportId { get; set; }

        /// <summary>
        /// ارجاع به آیتم گزارش واحد (اختیاری – اگر null باشد یعنی تجهیز مستقل از واحد است)
        /// </summary>
        public int? OperationReportItemId { get; set; }

        /// <summary>
        /// ارجاع به Asset (دارایی فیزیکی)
        /// </summary>
        public int AssetId { get; set; }

        /// <summary>
        /// وضعیت تجهیز (در حال کار، رزرو، درحال تعمیر)
        /// </summary>
        public int EquipmentStatusId { get; set; }   // SystemEnumTypes.EquipmentStatus

        /// <summary>
        /// توضیحات تکمیلی (اختیاری)
        /// </summary>
        public string? Remarks { get; set; }

        // ===== روابط =====
        public virtual OperationReportEntity OperationReport { get; set; } = null!;
        public virtual OperationReportItemEntity? OperationReportItem { get; set; }
        public virtual AssetEntity Asset { get; set; } = null!;
        public virtual SystemEnumEntity EquipmentStatus { get; set; } = null!;
    }
}
