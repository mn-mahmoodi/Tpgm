
namespace Core.Entities
{
    public class WorkflowTransitionEntity : BaseEntity
    {
        public int FromStepId { get; set; }          // گام مبدأ
        public int? ToStepId { get; set; }           // گام مقصد (در صورت null، فرآیند پایان می‌یابد)
        public string? ConditionExpression { get; set; } // شرط انتقال (مثلاً "ActionType = 'Approved'")
        public int? Priority { get; set; }           // در صورت تطابق چند شرط، اولویت بالاتر انتخاب می‌شود
        public string? Label { get; set; }           // برچسب برای نمایش (مثلاً "تأیید", "رد")

        // روابط
        public virtual WorkflowStepEntity FromStep { get; set; } = null!;
        public virtual WorkflowStepEntity? ToStep { get; set; }
    }
}
