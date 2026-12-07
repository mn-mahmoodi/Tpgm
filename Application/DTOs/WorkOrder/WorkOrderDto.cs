using Application.DTOs.Maintenance;
using Core.Entities;
using Core.Enums;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.WorkOrder
{
    public class WorkOrderDto : BaseDto
    {
        public string WorkOrderNumber { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        public WorkOrderReason WorkOrderReason { get; set; }
        public string? WorkOrderReasonName { get; set; }

        public MaintenanceType? MaintenanceType { get; set; }
        public string? MaintenanceTypeName { get; set; }

        public TicketPriority Priority { get; set; }
        public string? PriorityName { get; set; }

        public WorkOrderStatus Status { get; set; }
        public string? StatusName { get; set; }

        public int? AssetId { get; set; }
        public string? AssetNumber { get; set; }
        public string? AssetTitle { get; set; }

        public int? CatalogId { get; set; }
        public string? CatalogTitle { get; set; }

        public DateTime? ScheduledStart { get; set; }
        public DateTime? ScheduledEnd { get; set; }
        public DateTime? ActualStart { get; set; }
        public DateTime? ActualEnd { get; set; }

        public Condition? ConditionBefore { get; set; }
        public string? ConditionBeforeName { get; set; }
        public Condition? ConditionAfter { get; set; }
        public string? ConditionAfterName { get; set; }

        public string? IssuesFound { get; set; }
        public string? WorkPerformed { get; set; }
        public string? Notes { get; set; }

        public int? SupervisorId { get; set; }
        public string? SupervisorName { get; set; }

        public int OwnerOrgUnitId { get; set; }
        public string? OwnerOrgUnitName { get; set; }

        public int TaskCount { get; set; }

        public List<TicketListDto> SourceTickets { get; set; } = new();
        public List<WorkOrderTaskDto> Tasks { get; set; } = new();
        public List<MaintenancePartUsageDto> PartUsages { get; set; } = new();
        public List<MaintenancePersonnelUsageDto> PersonnelUsages { get; set; } = new();
    }

    public class WorkOrderListDto : BaseDto
    {
        public string WorkOrderNumber { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public WorkOrderStatus Status { get; set; }
        public string? StatusName { get; set; }
        public TicketPriority Priority { get; set; }
        public string? PriorityName { get; set; }
        public string? AssetNumber { get; set; }
        public string? SupervisorName { get; set; }
        public DateTime? ScheduledStart { get; set; }
        public DateTime? ActualEnd { get; set; }
        public string? OwnerOrgUnitName { get; set; }
    }

    public class WorkOrderCreateDto
    {
        [Required, MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public WorkOrderReason WorkOrderReason { get; set; } = WorkOrderReason.Failure;
        public MaintenanceType? MaintenanceType { get; set; }
        public TicketPriority Priority { get; set; } = TicketPriority.Low;

        public int? AssetId { get; set; }
        public int? CatalogId { get; set; }

        public DateTime? ScheduledStart { get; set; }
        public DateTime? ScheduledEnd { get; set; }

        public int? SupervisorId { get; set; }
        public int OwnerOrgUnitId { get; set; }

        public List<int> SourceTicketIds { get; set; } = new();   // چند تیکت → یک دستور کار
    }

    public class WorkOrderUpdateDto
    {
        [Required, MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public WorkOrderReason WorkOrderReason { get; set; }
        public MaintenanceType? MaintenanceType { get; set; }
        public TicketPriority Priority { get; set; }
        public WorkOrderStatus Status { get; set; }

        public DateTime? ScheduledStart { get; set; }
        public DateTime? ScheduledEnd { get; set; }
        public DateTime? ActualStart { get; set; }
        public DateTime? ActualEnd { get; set; }

        public Condition? ConditionBefore { get; set; }
        public string? ConditionBeforeName { get; set; }
        public Condition? ConditionAfter { get; set; }
        public string? ConditionAfterName { get; set; }

        public string? IssuesFound { get; set; }
        public string? WorkPerformed { get; set; }
        public string? Notes { get; set; }

        public int? SupervisorId { get; set; }
    }
}
