namespace Application.DTOs.WorkOrder
{
    public class WorkOrderDto : BaseDto<int>
    {
        public string WorkOrderNumber { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        public int WorkOrderReasonId { get; set; }
        public int? MaintenanceTypeId { get; set; }

        public int? TicketId { get; set; }
        public int? AssetId { get; set; }
        public int? CatalogId { get; set; }
        public int? MaintenanceScheduleId { get; set; }

        public int PriorityId { get; set; }
        public int StatusId { get; set; }

        public DateTime? ScheduledStart { get; set; }
        public DateTime? ScheduledEnd { get; set; }
        public DateTime? ActualStart { get; set; }
        public DateTime? ActualEnd { get; set; }

        public int? ConditionBeforeId { get; set; }
        public int? ConditionAfterId { get; set; }

        public string? IssuesFound { get; set; }
        public string? WorkPerformed { get; set; }
        public string? Notes { get; set; }

        public int? SupervisorId { get; set; }

        public int TaskCount { get; set; }

        public List<Application.DTOs.Maintenance.MaintenancePartUsageDto> PartUsages { get; set; } = new();
        public List<Application.DTOs.Maintenance.MaintenancePersonnelUsageDto> PersonnelUsages { get; set; } = new();

        // ===== نام‌ها (فقط برای نمایش) =====
        public string? StatusName { get; set; }
        public string? PriorityName { get; set; }
        public string? AssetTitle { get; set; }
    }
}
