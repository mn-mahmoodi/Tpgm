using Core.Entities.ActivityReport;
using Core.Enums;
using System.ComponentModel.DataAnnotations;

namespace Core.Entities
{
    public class MaintenanceChecklistEntity : BaseEntity
    {
        [Required, MaxLength(500)]
        public string Text { get; set; } = string.Empty;

        public int InputTypeId { get; set; }                  // Boolean / Number / Text

        [MaxLength(50)]
        public string? Unit { get; set; }

        public decimal? MinValue { get; set; }
        public decimal? MaxValue { get; set; }

        public bool IsRequired { get; set; } = true;
        public int SortOrder { get; set; }
        public bool IsActive { get; set; } = true;

        public virtual ICollection<MaintenanceChecklistAssignmentEntity> Assignments { get; set; } = new List<MaintenanceChecklistAssignmentEntity>();
        public virtual ICollection<MaintenanceChecklistResultEntity> Results { get; set; } = new List<MaintenanceChecklistResultEntity>();
    }




}