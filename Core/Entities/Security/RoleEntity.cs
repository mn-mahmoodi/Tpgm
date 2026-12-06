using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities
{
    public class RoleEntity : IdentityRole<int>, IAuditable, ISoftDelete
    {
        [Required, StringLength(100)]
        public string Description { get; set; } = string.Empty;

        public DateTime CreateDate { get; set; } = DateTime.UtcNow;
        public int CreatedById { get; set; } = 0;
        public DateTime? ModifyDate { get; set; }
        public int? ModifiedById { get; set; }
        public bool IsDeleted { get; set; } = false;

        public virtual UserEntity? CreatedBy { get; set; }
        public virtual UserEntity? ModifiedBy { get; set; }
        public virtual ICollection<UserAccessEntity> UserAccesses { get; set; } = new List<UserAccessEntity>();
        public virtual ICollection<RoleSystemClaimEntity> RoleSystemClaims { get; set; } = new List<RoleSystemClaimEntity>();
    }








}