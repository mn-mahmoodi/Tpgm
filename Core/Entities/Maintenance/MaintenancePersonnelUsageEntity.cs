using System.ComponentModel.DataAnnotations;

namespace Core.Entities
{
    /// <summary>
    /// مشارکت پرسنل در WorkOrder یا MaintenanceActivityResult.
    /// فقط یکی از WorkOrderId یا MaintenanceActivityResultId مقدار می‌گیرد.
    /// </summary>
    public class MaintenancePersonnelUsageEntity : BaseEntity
    {
        // ===== مالکیت (فقط یکی) =====
        public int? WorkOrderId { get; set; }
        public int? MaintenanceActivityResultId { get; set; }

        // ===== اطلاعات پرسنل =====
        public int UserId { get; set; }

        /// <summary>SystemEnumTypes.CrewRole.</summary>
        public int? RoleId { get; set; }

        public decimal? HoursWorked { get; set; }
        public decimal? OvertimeHours { get; set; }
        public decimal? HourlyRate { get; set; }

        [MaxLength(500)]
        public string? Notes { get; set; }

        // ===== روابط =====
        public virtual WorkOrderEntity? WorkOrder { get; set; }
        public virtual MaintenanceActivityResultEntity? MaintenanceActivityResult { get; set; }
        public virtual UserEntity User { get; set; } = null!;
        public virtual SystemEnumEntity? Role { get; set; }
    }
}