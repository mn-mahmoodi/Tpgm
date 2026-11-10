

using Core.Enums;

namespace Core.Entities
{
    public class WorkflowDefinitionEntity : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Titke { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DocumentType DocumentType { get; set; } = DocumentType.Ticket;   // ⭐ enum (DocumentType) — smallint؛ جایگزین DocumentTypeId + navigation
        public bool IsActive { get; set; } = true;
        public int? DefaultPriority { get; set; }

        // روابط
        public virtual ICollection<WorkflowStepEntity> Steps { get; set; } = new List<WorkflowStepEntity>();
        public virtual ICollection<WorkflowInstanceEntity> Instances { get; set; } = new List<WorkflowInstanceEntity>();
    }

    /// <summary>نوع سند. مقدارها = Code رکوردهای SystemEnums (ریشهٔ «DocumentType»)؛ در دیتابیس به‌صورت smallint ذخیره می‌شود.</summary>
    [SystemEnumFamily("DocumentType", Title = "نوع سند", Description = "مدارک قابل ورود به گردش کار")]
    public enum DocumentType : short
    {
        [EnumMeta("تیکت", Description = "تیکت پشتیبانی")]
        Ticket = 590,
        [EnumMeta("دستور کار", Description = "دستور کار نگهداری")]
        WorkOrder = 591,
        [EnumMeta("درخواست کالا", Description = "درخواست کالا از انبار")]
        MaterialRequisition = 592,
        [EnumMeta("درخواست خرید", Description = "درخواست خرید")]
        PurchaseRequisition = 593,
        [EnumMeta("گزارش عملیاتی", Description = "گزارش روزانه بهره‌برداری")]
        OperationReport = 594,
    }
}