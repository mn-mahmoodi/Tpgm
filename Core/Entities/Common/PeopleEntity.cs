using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Core.Entities
{
    /// <summary>
    /// اطلاعات افراد (حقیقی)
    /// </summary>
    public class PeopleEntity : BaseEntity
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string LastName { get; set; } = string.Empty;

        public int GenderId { get; set; }

        [MaxLength(20)]
        public string? Mobile { get; set; }

        [MaxLength(256)]
        public string? Email { get; set; }

        [MaxLength(20)]
        public string? Phone { get; set; }

        [MaxLength(500)]
        public string? Address { get; set; }

        public virtual ICollection<UserEntity> Users { get; set; } = new List<UserEntity>();
    }
}
