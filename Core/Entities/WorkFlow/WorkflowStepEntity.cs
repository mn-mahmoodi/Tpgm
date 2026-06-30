

namespace Core.Entities
{
    public class WorkflowStepEntity : BaseEntity
    {
        public int WorkflowDefinitionId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int StepOrder { get; set; }          // ترتیب نمایش (برای گام‌های هم‌سطح)

        // خودارجاعی برای ساختار سلسله‌مراتبی (زیرگام‌ها)
        public int? ParentStepId { get; set; }

        // شرط ورود به این گام (اختیاری)
        public string? EntryCondition { get; set; } // مثلاً "Amount > 1000"

        // نقش/دسترسی مورد نیاز برای انجام این گام
        public int? RequiredRoleId { get; set; }
        public int? RequiredClaimId { get; set; }

        // آیا این گام موازی است؟ (چندین تسک همزمان)
        public bool IsParallel { get; set; } = false;

        // زمان انتظار برای تکمیل (ساعت)
        public int? TimeoutHours { get; set; }

        // روابط
        public virtual WorkflowDefinitionEntity Definition { get; set; } = null!;
        public virtual SystemEnumEntity? RequiredRole { get; set; }
        public virtual SystemEnumEntity? RequiredClaim { get; set; }
        public virtual WorkflowStepEntity? ParentStep { get; set; }
        public virtual ICollection<WorkflowStepEntity> ChildSteps { get; set; } = new List<WorkflowStepEntity>();

        // انتقال‌های شرطی از این گام
        public virtual ICollection<WorkflowTransitionEntity> Transitions { get; set; } = new List<WorkflowTransitionEntity>();

        // تسک‌های مربوط به این گام (در نمونه‌های در حال اجرا)
        public virtual ICollection<WorkflowTaskEntity> Tasks { get; set; } = new List<WorkflowTaskEntity>();
    }
}
