using Core.Entities;
using Core.Enums;

namespace Application.DTOs.WorkOrder
{
    public class WorkOrderDto : BaseDto<int>
    {
        public string WorkOrderNumber { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        // ⭐ enum (XxxId حذف شد)
        public WorkOrderReason WorkOrderReason { get; set; }
        public string? WorkOrderReasonName { get; set; }
        public MaintenanceType? MaintenanceType { get; set; }
        public string? MaintenanceTypeName { get; set; }
        public TicketPriority Priority { get; set; }
        public WorkOrderStatus Status { get; set; }
        public Condition? ConditionBefore { get; set; }
        public Condition? ConditionAfter { get; set; }

        public int? TicketId { get; set; }
        public int? AssetId { get; set; }
        public int? CatalogId { get; set; }
        public int? MaintenanceScheduleId { get; set; }

        public DateTime? ScheduledStart { get; set; }
        public DateTime? ScheduledEnd { get; set; }
        public DateTime? ActualStart { get; set; }
        public DateTime? ActualEnd { get; set; }

        public string? IssuesFound { get; set; }
        public string? WorkPerformed { get; set; }
        public string? Notes { get; set; }

        public int? SupervisorId { get; set; }
        public int TaskCount { get; set; }

        public List<Application.DTOs.Maintenance.MaintenancePartUsageDto> PartUsages { get; set; } = new();
        public List<Application.DTOs.Maintenance.MaintenancePersonnelUsageDto> PersonnelUsages { get; set; } = new();

        // ===== نام‌ها (فقط نمایش) =====
        public string? StatusName { get; set; }              // = WorkOrderStatusName
        public string? PriorityName { get; set; }            // = Priority enum name
        public string? ConditionBeforeName { get; set; }
        public string? ConditionAfterName { get; set; }
        public string? AssetTitle { get; set; }
    }
}
