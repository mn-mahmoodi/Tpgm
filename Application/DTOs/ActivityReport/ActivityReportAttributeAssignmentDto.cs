using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Application.DTOs.ActivityReport
{
    public class ActivityReportAttributeAssignmentDto : BaseDto
    {
        public int AttributeId { get; set; }
        public string? AttributeTitle { get; set; }

        public int ReportTypeId { get; set; }
        public string? ReportTypeTitle { get; set; }

        public int ScopeId { get; set; }
        public string? ScopeTitle { get; set; }

        public string? DisplayGroup { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; }
        public string? VisibilityConditionJson { get; set; }
        public string? Remarks { get; set; }

        public int GridCols { get; set; } = 6;
        public int GridRows { get; set; } = 1;
        public bool GridBreakBefore { get; set; }
        public bool GridMobileFullWidth { get; set; } = true;
        public int GridOrder { get; set; }
    }

    public class ActivityReportAttributeAssignmentCreateDto
    {
        public int ReportTypeId { get; set; }
        public int ScopeId { get; set; }

        public string? DisplayGroup { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; } = true;
        public string? VisibilityConditionJson { get; set; }
        public string? Remarks { get; set; }

        [Range(1, 12)]
        public int GridCols { get; set; } = 6;

        [Range(1, 12)]
        public int GridRows { get; set; } = 1;

        public bool GridBreakBefore { get; set; }
        public bool GridMobileFullWidth { get; set; } = true;
        public int GridOrder { get; set; }
    }

}
