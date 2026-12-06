using Core.Entities.ActivityReport;
using Core.Enums;
using System.ComponentModel.DataAnnotations;

namespace Core.Entities
{
    public class AssetStatusHistoryEntity : BaseEntity
    {
        public int AssetId { get; set; }

        public AssetStatus Status { get; set; } = AssetStatus.Available;
        public AssetStatus? PreviousStatus { get; set; }

        public DateTime FromDate { get; set; }
        public DateTime? ToDate { get; set; }

        public MaintenanceSourceType ChangeSourceType { get; set; } = MaintenanceSourceType.ManualEntry;
        public int? SourceId { get; set; }                      // polymorphic

        [MaxLength(1000)]
        public string? Remarks { get; set; }

        public virtual AssetEntity Asset { get; set; } = null!;
    }

}