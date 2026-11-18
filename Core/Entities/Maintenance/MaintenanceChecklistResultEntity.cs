using Core.Entities.ActivityReport;
using Core.Entities.Asset;
using Core.Enums;
using System.ComponentModel.DataAnnotations;

namespace Core.Entities
{
    /// <summary>
    /// پاسخ ثبت‌شده برای یک آیتم چک‌لیست.
    /// فقط یکی از سه FK بستر مقدار می‌گیرد (CheckConstraint).
    /// </summary>
    public class MaintenanceChecklistResultEntity : BaseEntity
    {
        public int MaintenanceChecklistId { get; set; }
        public MaintenanceSourceType ChangeSourceType { get; set; } = MaintenanceSourceType.ActivityReportAttributeValue;   // ⭐ enum (AssetStatusChangeSource) — smallint؛ جایگزین ChangeSourceTypeId + navigation

        /// <summary>شناسه منبع (polymorphic).</summary>
        public int? SourceId { get; set; }

        // ===== پاسخ‌ها =====
        public bool? BooleanValue { get; set; }
        public decimal? NumericValue { get; set; }
        public string? TextValue { get; set; }

        [MaxLength(1000)]
        public string? Note { get; set; }

        // ===== روابط =====
        public virtual MaintenanceChecklistEntity MaintenanceChecklist { get; set; } = null!;
        public virtual MaintenanceActivityResultEntity? MaintenanceActivityResult { get; set; }
        public virtual AssetStatusHistoryEntity? AssetStatusHistory { get; set; }
        public virtual ActivityReportAttributeValueEntity? ActivityReportAttributeValue { get; set; }
    }
}