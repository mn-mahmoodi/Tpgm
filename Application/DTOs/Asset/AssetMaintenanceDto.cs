using Core.Entities;
using Core.Enums;

namespace Application.DTOs.Asset
{
    public class AssetMaintenanceDto : BaseDto<int>
    {
        public int AssetId { get; set; }
        public MaintenanceType MaintenanceType { get; set; }   // ⭐ enum
        public DateTime ScheduledDate { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? CompletionDate { get; set; }
        public MaintenanceResultStatus Status { get; set; }    // ⭐ enum
        public string? Description { get; set; }
        public string? WorkPerformed { get; set; }
        public decimal? Cost { get; set; }
        public string? PerformedBy { get; set; }
        public string? Vendor { get; set; }
        public string? Notes { get; set; }
        public DateTime? NextScheduledDate { get; set; }

        public string? AssetNumber { get; set; }
        public string? CatalogItemTitle { get; set; }
        public string? MaintenanceTypeName { get; set; }
        public string? StatusName { get; set; }
    }

}

