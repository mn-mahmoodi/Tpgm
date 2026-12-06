using Core.Entities.ActivityReport;

namespace Core.Entities
{
    public class MaintenanceChecklistAssignmentEntity : BaseEntity
    {
        public int MaintenanceChecklistId { get; set; }

        public int? CatalogCategoryId { get; set; }
        public int? CatalogId { get; set; }
        public int? AssetId { get; set; }
        public int? MaintenanceActivityId { get; set; }
        public int? ActivityReportAttributeId { get; set; }

        public int? InheritedFromAssignmentId { get; set; }
        public bool IsCustomized { get; set; }

        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; } = true;
        public int SortOrder { get; set; }

        public virtual MaintenanceChecklistEntity MaintenanceChecklist { get; set; } = null!;
        public virtual CatalogCategoryEntity? CatalogCategory { get; set; }
        public virtual CatalogEntity? Catalog { get; set; }
        public virtual AssetEntity? Asset { get; set; }
        public virtual MaintenanceActivityEntity? MaintenanceActivity { get; set; }
        public virtual ActivityReportAttributeEntity? ActivityReportAttribute { get; set; }
        public virtual MaintenanceChecklistAssignmentEntity? InheritedFromAssignment { get; set; }
    }
}