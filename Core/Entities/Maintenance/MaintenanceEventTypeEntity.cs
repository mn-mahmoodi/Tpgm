using System.ComponentModel.DataAnnotations;

namespace Core.Entities.Maintenance
{
    public class MaintenanceEventTypeEntity : BaseEntity
    {
        [Required, MaxLength(50)]
        public string Code { get; set; } = string.Empty; // مثلاً "Overheat"

        [Required, MaxLength(200)]
        public string Title { get; set; } = string.Empty; // مثلاً "هشدار افزایش دما"

        public string? Description { get; set; }
        public bool IsActive { get; set; } = true;
    }
}