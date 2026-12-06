using System.ComponentModel.DataAnnotations;

namespace Core.Entities.ActivityReport
{
    public class ActivityReportTypeEntity : BaseEntity
    {
        /// <summary>
        /// کلید یکتا (مثلاً OperationDaily, MaintenanceShift, HousekeepingDaily)
        /// </summary>
        [Required, MaxLength(100)]
        public string TypeKey { get; set; } = string.Empty;

        [Required, MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string? Description { get; set; }

        [MaxLength(50)]
        public string? Icon { get; set; }

        /// <summary>بخش مرتبط (اختیاری)</summary>
        public int? DepartmentId { get; set; }

        public bool RequiresApproval { get; set; } = true;

        /// <summary>مجوز دسترسی مورد نیاز</summary>
        public int? PermissionId { get; set; }

        public bool IsActive { get; set; } = true;
        public int DisplayOrder { get; set; }

        // روابط
        public virtual SystemEnumEntity? Department { get; set; }
        public virtual SystemClaimEntity? Permission { get; set; }

        public virtual ICollection<ActivityReportEntity> Reports { get; set; } = new List<ActivityReportEntity>();
        public virtual ICollection<ActivityReportAttributeAssignmentEntity> AttributeAssignments { get; set; } = new List<ActivityReportAttributeAssignmentEntity>();
    }
}
