namespace Core.Entities
{
    /// <summary>
    /// مصرف قطعه در هر دو بستر WorkOrder و MaintenanceActivityResult
    /// فقط یکی از WorkOrderId یا MaintenanceActivityResultId مقدار می‌گیرد
    /// </summary>
    public class MaintenancePartUsageEntity : BaseEntity
    {
        // ===== مالکیت (فقط یکی مقدار می‌گیرد) =====
        public int? WorkOrderId { get; set; }
        public int? MaintenanceActivityResultId { get; set; }

        // ===== اطلاعات قطعه =====
        public int CatalogId { get; set; }
        public decimal Quantity { get; set; }
        public decimal? UnitCost { get; set; }
        public string? BatchNumber { get; set; }
        public string? SerialNumber { get; set; }
        public string? Remarks { get; set; }

        // ===== روابط =====
        public virtual WorkOrderEntity? WorkOrder { get; set; }
        public virtual MaintenanceActivityResultEntity? MaintenanceActivityResult { get; set; }
        public virtual CatalogEntity Catalog { get; set; } = null!;
    }
}
