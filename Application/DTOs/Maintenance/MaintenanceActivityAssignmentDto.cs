namespace Application.DTOs.Maintenance
{
    public class MaintenanceActivityAssignmentDto
    {
        public int Id { get; set; }
        public int MaintenanceActivityId { get; set; }
        public int? MaintenanceScheduleId { get; set; }
        public string? MaintenanceScheduleName { get; set; }
        public int? CatalogCategoryId { get; set; }
        public string? CatalogCategoryName { get; set; }
        public int? CatalogId { get; set; }
        public string? CatalogName { get; set; }
        public int? AssetId { get; set; }
        public string? AssetName { get; set; }
        public bool IsOverridden { get; set; }
        public int? IntervalHoursOverride { get; set; }
        public int? IntervalDaysOverride { get; set; }
        public int? IntervalMonthsOverride { get; set; }
        public int? IntervalCyclesOverride { get; set; }
        public int SortOrder { get; set; }
        public bool IsActive { get; set; }
        public string? Remarks { get; set; }
    }
}
