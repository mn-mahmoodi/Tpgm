using Core.Entities.ActivityReport;
using Core.Entities.Asset;
using Core.Enums;
using System.ComponentModel.DataAnnotations;

namespace Core.Entities
{
    public class MaintenanceChecklistResultEntity : BaseEntity
    {
        public int MaintenanceChecklistId { get; set; }

        public MaintenanceSourceType ChangeSourceType { get; set; } = MaintenanceSourceType.ManualEntry;
        public int? SourceId { get; set; }

        public bool? BooleanValue { get; set; }
        public decimal? NumericValue { get; set; }
        public string? TextValue { get; set; }

        [MaxLength(1000)]
        public string? Note { get; set; }

        public virtual MaintenanceChecklistEntity MaintenanceChecklist { get; set; } = null!;
        public virtual MaintenanceActivityResultEntity? MaintenanceActivityResult { get; set; }
    }
}