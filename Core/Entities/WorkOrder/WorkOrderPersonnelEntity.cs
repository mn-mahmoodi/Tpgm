
namespace Core.Entities
{
    /// <summary>
    /// پرسنل مشارکت‌کننده در یک WorkOrder به همراه ساعت کارکرد
    /// </summary>
    public class WorkOrderPersonnelEntity : BaseEntity
    {
        public int WorkOrderId { get; set; }
        public int UserId { get; set; }           // ارجاع به User
        public decimal? HoursWorked { get; set; } // ساعت کارکرد
        public string? Role { get; set; }         // نقش (مثلاً تکنسین برق، مکانیک)
        public string? Notes { get; set; }

        public virtual WorkOrderEntity WorkOrder { get; set; } = null!;
        public virtual UserEntity User { get; set; } = null!;
    }
}
