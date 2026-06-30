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
        public int OperationReportItemId { get; set; }
        public int VisitTypeId { get; set; }   // SystemEnumTypes.VisitType
        public bool IsPerformed { get; set; }
        public string? Note { get; set; }

        public virtual OperationReportItemEntity ReportItem { get; set; } = null!;
        public virtual SystemEnumEntity VisitType { get; set; } = null!;
    }
}
