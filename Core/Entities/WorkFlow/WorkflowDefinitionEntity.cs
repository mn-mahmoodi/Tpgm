

namespace Core.Entities
{
    public class WorkflowDefinitionEntity : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Titke { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int DocumentTypeId { get; set; }   // SystemEnumTypes.DocumentType
        public bool IsActive { get; set; } = true;
        public int? DefaultPriority { get; set; }

        // روابط
        public virtual SystemEnumEntity DocumentType { get; set; } = null!;
        public virtual ICollection<WorkflowStepEntity> Steps { get; set; } = new List<WorkflowStepEntity>();
        public virtual ICollection<WorkflowInstanceEntity> Instances { get; set; } = new List<WorkflowInstanceEntity>();
    }
}