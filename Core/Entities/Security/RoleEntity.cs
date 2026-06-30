using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Core.Entities
{
    /// <summary>
    /// نقش‌های سیستمی
    /// </summary>
    public class RoleEntity : IdentityRole<int>
    {
        [Required]
        [StringLength(100)]
        public string Description { get; set; } = string.Empty;

        public virtual ICollection<UserAccessEntity> UserAccesses { get; set; } = new List<UserAccessEntity>();
    }
}
