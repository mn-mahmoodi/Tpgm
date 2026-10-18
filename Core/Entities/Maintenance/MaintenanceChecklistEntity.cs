using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace Core.Entities
{
    /// <summary>
    /// یک آیتم (سوال) در چک‌لیست نگهداری.
    /// این موجودیت فقط تعریف سوال و نوع پاسخ را نگه می‌دارد.
    /// ارتباط با مالکین از طریق MaintenanceChecklistItemAssignmentEntity برقرار می‌شود.
    /// </summary>
    public class MaintenanceChecklistEntity : BaseEntity
    {
        // ===== اطلاعات پایه =====
        [Required, MaxLength(500)]
        public string Text { get; set; } = string.Empty; // متن سوال (مثلاً: پلی‌بک دارد؟)

        // ===== نوع پاسخ مورد انتظار =====
        // 1 = Boolean (بله/خیر)
        // 2 = Number (عدد)
        // 3 = Text (متن)
        public int InputTypeId { get; set; }

        // ===== تنظیمات پاسخ عددی =====
        public string? Unit { get; set; } // واحد (مثلاً: گیگابایت)
        public decimal? MinValue { get; set; }
        public decimal? MaxValue { get; set; }

        public bool IsRequired { get; set; } = true;
        public int SortOrder { get; set; }
        public bool IsActive { get; set; } = true;

        // ===== روابط =====
        /// <summary>
        /// لیست انتساب‌های این سوال به مالکین مختلف (دسته، کاتالوگ، دارایی یا فعالیت)
        /// </summary>
        public virtual ICollection<MaintenanceChecklistAssignmentEntity> Assignments { get; set; } = new List<MaintenanceChecklistAssignmentEntity>();

        /// <summary>
        /// پاسخ‌های ثبت‌شده برای این آیتم در گزارش‌های مختلف
        /// </summary>
        public virtual ICollection<MaintenanceChecklistResultEntity> Results { get; set; } = new List<MaintenanceChecklistResultEntity>();
    }
}