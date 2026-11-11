using Core.Entities;
using Core.Enums;

namespace Application.DTOs.Warehouse
{
    public class PhysicalInventoryDto : BaseDto<int>
    {
        public string CountNumber { get; set; } = string.Empty;
        public DateTime CountDate { get; set; }
        public int WarehouseId { get; set; }
        public int? StorageLocationId { get; set; }

        // ⭐ enum
        public InventoryCountType CountType { get; set; }
        public string? CountTypeName { get; set; }
        public InventoryCountStatus Status { get; set; }
        public string? StatusName { get; set; }

        public DateTime? ScheduledDate { get; set; }
        public int? FiscalYearId { get; set; }
        public DateTime? StartedDate { get; set; }
        public DateTime? CompletedDate { get; set; }
        public DateTime? VerifiedDate { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public DateTime? PostedDate { get; set; }
        public int CountById { get; set; }
        public string? CountByName { get; set; }
        public int? VerifiedById { get; set; }
        public string? VerifiedByName { get; set; }
        public int? ApprovedById { get; set; }
        public string? ApprovedByName { get; set; }
        public string? Remarks { get; set; }
        public int TotalItemsCounted { get; set; }
        public int ItemsWithVariance { get; set; }
        public decimal TotalVarianceValue { get; set; }
        public decimal VariancePercentage { get; set; }
        public bool IsBlindCount { get; set; }

        public string? WarehouseName { get; set; }
        public string? StorageLocationName { get; set; }
        public List<PhysicalInventoryItemDto>? Items { get; set; }
    }
}

