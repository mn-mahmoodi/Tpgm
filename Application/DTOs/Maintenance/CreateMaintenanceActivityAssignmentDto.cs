namespace Application.DTOs.Maintenance
{
    public class CreateMaintenanceActivityAssignmentDto
    {
        public int? MaintenanceScheduleId { get; set; }
        public int? CatalogCategoryId { get; set; }
        public int? CatalogId { get; set; }
        public int? AssetId { get; set; }
        public bool IsOverridden { get; set; }
        public int? IntervalHoursOverride { get; set; }
        public int? IntervalDaysOverride { get; set; }
        public int? IntervalMonthsOverride { get; set; }
        public int? IntervalCyclesOverride { get; set; }
        public int SortOrder { get; set; }
        public bool IsActive { get; set; } = true;
        public string? Remarks { get; set; }
    }
}
