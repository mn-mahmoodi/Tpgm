using System.ComponentModel.DataAnnotations;

namespace Core.Entities
{
    public class MaintenancePersonnelUsageEntity : BaseEntity
    {
        public int? WorkOrderId { get; set; }
        public int? MaintenanceActivityResultId { get; set; }

        public int UserId { get; set; }
        public int? RoleId { get; set; }

        public decimal? HoursWorked { get; set; }
        public decimal? OvertimeHours { get; set; }
        public decimal? HourlyRate { get; set; }

        public string? Notes { get; set; }

        public virtual WorkOrderEntity? WorkOrder { get; set; }
        public virtual MaintenanceActivityResultEntity? MaintenanceActivityResult { get; set; }
        public virtual UserEntity User { get; set; } = null!;
        public virtual SystemEnumEntity? Role { get; set; }
    }
}