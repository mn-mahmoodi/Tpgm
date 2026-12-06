using Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs.WorkOrder
{
    public class WorkOrderTaskDto : BaseDto
    {
        public int WorkOrderId { get; set; }
        public string Description { get; set; } = string.Empty;

        public int? AssignedToId { get; set; }
        public string? AssignedToName { get; set; }

        public WorkOrderTaskStatus Status { get; set; }
        public string? StatusName { get; set; }

        public DateTime? ScheduledStart { get; set; }
        public DateTime? ScheduledEnd { get; set; }
        public DateTime? ActualStart { get; set; }
        public DateTime? ActualEnd { get; set; }

        public string? CompletionNotes { get; set; }

        public int? MaintenanceActivityId { get; set; }
        public string? MaintenanceActivityTitle { get; set; }
    }

    public class WorkOrderTaskCreateDto
    {
        public int WorkOrderId { get; set; }
        public string Description { get; set; } = string.Empty;
        public int? AssignedToId { get; set; }
        public int? MaintenanceActivityId { get; set; }
        public DateTime? ScheduledStart { get; set; }
        public DateTime? ScheduledEnd { get; set; }
    }
}
