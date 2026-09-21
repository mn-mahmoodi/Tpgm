using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Entities
{
    /// <summary>
    /// (اختیاری) برای ثبت بازدیدهای خاص دیگر در آینده
    /// </summary>
    public class OperationVisitEntity : BaseEntity
    {
        /// <summary>
        /// ارجاع به گزارش اصلی (الزامی)
        /// </summary>
        public int OperationReportId { get; set; }

        /// <summary>
        /// ارجاع به آیتم گزارش واحد (اختیاری – اگر null باشد یعنی بازدید مستقل از واحد است)
        /// </summary>
        public int? OperationReportItemId { get; set; }
        public int VisitTypeId { get; set; }   // SystemEnumTypes.VisitType
        public bool IsPerformed { get; set; }
        public string? Note { get; set; }

        public virtual OperationReportEntity OperationReport { get; set; } = null!;
        public virtual OperationReportItemEntity? ReportItem { get; set; }
        public virtual SystemEnumEntity VisitType { get; set; } = null!;
    }
}
