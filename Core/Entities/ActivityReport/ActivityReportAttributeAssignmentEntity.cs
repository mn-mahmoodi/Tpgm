using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Core.Entities.ActivityReport
{
    public class ActivityReportAttributeAssignmentEntity : BaseEntity
    {
        public int AttributeId { get; set; }
        public int ReportTypeId { get; set; }
        public int ScopeId { get; set; }                          // برای ساخت تب‌های پویا

        public string? DisplayGroup { get; set; }
        public int DisplayOrder { get; set; } = 0;
        public bool IsActive { get; set; } = true;
        public string? VisibilityConditionJson { get; set; }
        public string? Remarks { get; set; }

        // تنظیمات Grid
        [Range(1, 12)]
        public int GridCols { get; set; } = 6;

        [Range(1, 12)]
        public int GridRows { get; set; } = 1;

        public bool GridBreakBefore { get; set; } = false;
        public bool GridMobileFullWidth { get; set; } = true;
        public int GridOrder { get; set; } = 0;

        // روابط
        public virtual ActivityReportAttributeEntity Attribute { get; set; } = null!;
        public virtual ActivityReportTypeEntity ReportType { get; set; } = null!;
        public virtual SystemEnumEntity Scope { get; set; } = null!;
    }
}
