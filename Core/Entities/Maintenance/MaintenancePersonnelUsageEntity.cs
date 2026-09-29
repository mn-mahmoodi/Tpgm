namespace Core.Entities
{
    /// <summary>
    /// مشارکت پرسنل در هر دو بستر WorkOrder و MaintenanceActivityResult
    /// </summary>
    public class MaintenancePersonnelUsageEntity : BaseEntity
    {
        // ===== مالکیت (فقط یکی مقدار می‌گیرد) =====
        public int? WorkOrderId { get; set; }
        public int? MaintenanceActivityResultId { get; set; }

        // ===== اطلاعات پرسنل =====
        public int UserId { get; set; }
        public decimal? HoursWorked { get; set; }
        public string? Role { get; set; }
        public string? Notes { get; set; }

        // ===== روابط =====
        public virtual WorkOrderEntity? WorkOrder { get; set; }
        public virtual MaintenanceActivityResultEntity? MaintenanceActivityResult { get; set; }
        public virtual UserEntity User { get; set; } = null!;
    }
}
