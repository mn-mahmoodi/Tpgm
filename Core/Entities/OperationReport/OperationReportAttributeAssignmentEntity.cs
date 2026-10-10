using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Core.Entities.OperationReport
{
    /// <summary>
    /// انتساب یک Attribute به یک ترکیب مشخص از (ReportType, Scope)
    /// تنظیمات چیدمان و نمایش برای هر ترکیب به صورت مستقل ذخیره می‌شود
    /// </summary>
    public class OperationReportAttributeAssignmentEntity : BaseEntity
    {
        public int AttributeId { get; set; }
        public int ReportTypeId { get; set; }
        public int ScopeId { get; set; }

        // ===== تنظیمات نمایش و چیدمان (مخصوص این ترکیب) =====
        public string? DisplayGroup { get; set; }
        public int DisplayOrder { get; set; } = 0;
        public bool IsActive { get; set; } = true;
        public string? VisibilityConditionJson { get; set; }
        public string? Remarks { get; set; }

        [Range(1, 12)] public int GridCols { get; set; } = 6;
        [Range(1, 12)] public int GridRows { get; set; } = 1;
        public bool GridBreakBefore { get; set; } = false;
        public bool GridMobileFullWidth { get; set; } = true;
        public int GridOrder { get; set; } = 0;

        // ===== روابط =====
        public virtual OperationReportAttributeEntity Attribute { get; set; } = null!;
        public virtual OperationReportTypeEntity ReportType { get; set; } = null!;
        public virtual SystemEnumEntity Scope { get; set; } = null!;
    }
}
