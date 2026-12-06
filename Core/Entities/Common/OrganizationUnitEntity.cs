using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Core.Entities
{
    public class OrganizationUnitEntity : BaseEntity
    {
        [Required, MaxLength(50)]
        public string Code { get; set; } = string.Empty;

        [Required, MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        public int? ParentId { get; set; }

        /// <summary>
        /// مسیر مادّی‌شده مثل "/1/4/9/" برای کوئری سریع زیردرخت
        /// </summary>
        [Required, MaxLength(450)]
        public string Path { get; set; } = "/";

        public int Depth { get; set; }

        public int? ManagerUserId { get; set; }
        public int? CostCenterId { get; set; }

        public bool IsActive { get; set; } = true;

        public virtual OrganizationUnitEntity? Parent { get; set; }
        public virtual ICollection<OrganizationUnitEntity> Children { get; set; } = new List<OrganizationUnitEntity>();
        public virtual UserEntity? Manager { get; set; }
        public virtual CostCenterEntity? CostCenter { get; set; }
        public virtual ICollection<UserOrganizationUnitEntity> Members { get; set; } = new List<UserOrganizationUnitEntity>();
    }
}
