using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Core.Entities
{
    public class SystemClaimEntity : BaseEntity
    {
        public int Code { get; set; }

        [Required, MaxLength(50)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? Title { get; set; }

        [MaxLength(200)]
        public string? Description { get; set; }

        public virtual ICollection<RoleSystemClaimEntity> RoleSystemClaims { get; set; } = new List<RoleSystemClaimEntity>();
        public virtual ICollection<UserAccessEntity> UserAccesses { get; set; } = new List<UserAccessEntity>();
    }
}
