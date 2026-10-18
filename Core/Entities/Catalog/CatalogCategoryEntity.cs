using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Core.Entities
{
    /// <summary>
    /// دسته‌بندی سلسله‌مراتبی کاتالوگ
    /// </summary>
    public class CatalogCategoryEntity : BaseEntity
    {
        public int? ParentId { get; set; }

        public int Code { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        public string? Icon { get; set; }

        public string? Color { get; set; }

        public int DisplayOrder { get; set; }

        public bool IsActive { get; set; } = true;

        // کتابخانه‌ای
        public string? DeweyRangeStart { get; set; }
        public string? DeweyRangeEnd { get; set; }
        public string? LibraryOfCongressCode { get; set; }

        public virtual CatalogCategoryEntity? Parent { get; set; }
        public virtual ICollection<CatalogCategoryEntity> Children { get; set; } = new List<CatalogCategoryEntity>();
        public virtual ICollection<CatalogEntity> CatalogItems { get; set; } = new List<CatalogEntity>();
        public virtual ICollection<MaintenanceChecklistAssignmentEntity> ChecklistAssignments { get; set; }
            = new List<MaintenanceChecklistAssignmentEntity>();
    }
}
