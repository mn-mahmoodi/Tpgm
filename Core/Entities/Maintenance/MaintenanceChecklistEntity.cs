using System.ComponentModel.DataAnnotations;

namespace Core.Entities
{
    /// <summary>
    /// یک آیتم (سوال) در چک‌لیست نگهداری.
    /// </summary>
    public class MaintenanceChecklistEntity : BaseEntity
    {
        [Required, MaxLength(500)]
        public string Text { get; set; } = string.Empty;

        /// <summary>SystemEnumTypes.ChecklistInputType: 1=Boolean, 2=Number, 3=Text.</summary>
        public int InputTypeId { get; set; }

        [MaxLength(50)]
        public string? Unit { get; set; }

        public decimal? MinValue { get; set; }
        public decimal? MaxValue { get; set; }

        public bool IsRequired { get; set; } = true;
        public int SortOrder { get; set; }
        public bool IsActive { get; set; } = true;

        // ===== روابط =====
        public virtual ICollection<MaintenanceChecklistAssignmentEntity> Assignments { get; set; }
            = new List<MaintenanceChecklistAssignmentEntity>();

        public virtual ICollection<MaintenanceChecklistResultEntity> Results { get; set; }
            = new List<MaintenanceChecklistResultEntity>();
    }
}