

using Core.Enums;

namespace Core.Entities
{
    public class WorkflowDefinitionEntity : BaseEntity
    {
        public string Name { get; set; } = string.Empty;

        public string Title { get; set; } = string.Empty;          // قبلاً Titke بود – اصلاح شد

        public string? Description { get; set; }

        public DocumentType DocumentType { get; set; } = DocumentType.Ticket;

        public bool IsActive { get; set; } = true;
        public int? DefaultPriority { get; set; }

        public virtual ICollection<WorkflowStepEntity> Steps { get; set; } = new List<WorkflowStepEntity>();
        public virtual ICollection<WorkflowInstanceEntity> Instances { get; set; } = new List<WorkflowInstanceEntity>();
    }

    public enum DocumentType : short
    {
        [EnumMeta("تیکت")]
        Ticket = 590,

        [EnumMeta("دستور کار")]
        WorkOrder = 591,

        [EnumMeta("درخواست کالا")]
        MaterialRequisition = 592,

        [EnumMeta("درخواست خرید")]
        PurchaseRequisition = 593,

        [EnumMeta("گزارش فعالیت")]
        ActivityReport = 594
    }
}