

namespace Core.Entities
{
    public class WorkOrderEntity : BaseEntity
    {
        // ===== اطلاعات پایه =====
        public string WorkOrderNumber { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        // ===== علت و نوع =====
        public int WorkOrderReasonId { get; set; }      // SystemEnumTypes.WorkOrderReason
        public int? MaintenanceTypeId { get; set; }     // SystemEnumTypes.MaintenanceType (اختیاری)

        // ===== ارجاعات =====
        public int? TicketId { get; set; }
        public int? AssetId { get; set; }
        public int? CatalogId { get; set; }
        public int? MaintenanceScheduleId { get; set; }

        // ===== اولویت و وضعیت =====
        public int PriorityId { get; set; }             // SystemEnumTypes.TicketPriority
        public int StatusId { get; set; }               // SystemEnumTypes.WorkOrderStatus

        // ===== زمان‌بندی =====
        public DateTime? ScheduledStart { get; set; }
        public DateTime? ScheduledEnd { get; set; }
        public DateTime? ActualStart { get; set; }
        public DateTime? ActualEnd { get; set; }

        // ===== شرایط قبل و بعد =====
        public int? ConditionBeforeId { get; set; }     // SystemEnumTypes.Condition
        public int? ConditionAfterId { get; set; }      // SystemEnumTypes.Condition

        // ===== اطلاعات تکمیلی =====
        public string? IssuesFound { get; set; }        // مشکلات یافت شده
        public string? WorkPerformed { get; set; }      // کار انجام شده
        public string? Notes { get; set; }

        // ===== مسئول =====
        public int? SupervisorId { get; set; }          // User
        public int? WorkflowInstanceId { get; set; }

        // ===== روابط =====
        public virtual WorkflowInstanceEntity? WorkflowInstance { get; set; }
        public virtual SystemEnumEntity WorkOrderReason { get; set; } = null!;
        public virtual SystemEnumEntity? MaintenanceType { get; set; }
        public virtual SystemEnumEntity Priority { get; set; } = null!;
        public virtual SystemEnumEntity Status { get; set; } = null!;
        public virtual SystemEnumEntity? ConditionBefore { get; set; }
        public virtual SystemEnumEntity? ConditionAfter { get; set; }

        public virtual TicketEntity? Ticket { get; set; }
        public virtual AssetEntity? Asset { get; set; }
        public virtual CatalogEntity? Catalog { get; set; }
        public virtual MaintenanceScheduleEntity? MaintenanceSchedule { get; set; }
        public virtual UserEntity? Supervisor { get; set; }

        // ===== مجموعه‌ها =====
        public virtual ICollection<WorkOrderTaskEntity> Tasks { get; set; } = new List<WorkOrderTaskEntity>();
        public virtual ICollection<MaintenancePartUsageEntity> PartUsages { get; set; }
            = new List<MaintenancePartUsageEntity>();
        public virtual ICollection<MaintenancePersonnelUsageEntity> PersonnelUsages { get; set; }
            = new List<MaintenancePersonnelUsageEntity>();
        public virtual ICollection<AttachmentEntity> Attachments { get; set; } = new List<AttachmentEntity>();
        public virtual ICollection<StockDocumentEntity> StockDocuments { get; set; } = new List<StockDocumentEntity>();
        public virtual ICollection<MaintenanceChecklistResultEntity> ChecklistResults { get; set; } = new List<MaintenanceChecklistResultEntity>();
        public virtual ICollection<HSEClearanceEntity> HSEClearances { get; set; } = new List<HSEClearanceEntity>();
        public virtual ICollection<IsolationCertificateEntity> IsolationCertificates { get; set; } = new List<IsolationCertificateEntity>();
    }
}
