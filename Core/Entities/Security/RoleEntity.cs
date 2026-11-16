using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities
{
    /// <summary>
    /// نقش‌های سیستمی
    /// </summary>
    public class RoleEntity : IdentityRole<int>, IAuditable, ISoftDelete
    {
        [Required]
        [StringLength(100)]
        public string Description { get; set; } = string.Empty;

        // ===== فیلدهای حسابرسی (پیاده‌سازی IAuditable) =====
        public DateTime CreateDate { get; set; } = DateTime.UtcNow;

        public int CreatedById { get; set; } = 0;

        [ForeignKey(nameof(CreatedById))]
        public virtual UserEntity? CreatedBy { get; set; }

        public DateTime? ModifyDate { get; set; }

        public int? ModifiedById { get; set; }

        [ForeignKey(nameof(ModifiedById))]
        public virtual UserEntity? ModifiedBy { get; set; }

        // ===== پیاده‌سازی ISoftDelete =====
        public bool IsDeleted { get; set; } = false;

        // ===== Navigation Properties =====
        public virtual ICollection<UserAccessEntity> UserAccesses { get; set; } = new List<UserAccessEntity>();
    }
}