using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Core.Entities
{
    public class OrganizationUnitEntity : BaseEntity
    {
        /// <summary>کد یکتا (برای کاتالوگ اختصاصی پیشوند U{Code}- ساخته می‌شود)</summary>
        [Required, MaxLength(50)]
        public string Code { get; set; } = string.Empty;

        [Required, MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        public int? ParentId { get; set; }

        /// <summary>
        /// مسیر مادّی‌شده مثل "/1/4/9/" برای کوئری زیردرخت بدون بازگشت (StartsWith).
        /// توسط سرویس هنگام ایجاد/جابجایی به‌روز می‌شود.
        /// </summary>
        [Required, MaxLength(450)]
        public string Path { get; set; } = "/";

        public int Depth { get; set; }

        /// <summary>مسئول واحد</summary>
        public int? ManagerUserId { get; set; }

        /// <summary>مرکز هزینهٔ متناظر (اختیاری)</summary>
        public int? CostCenterId { get; set; }

        public bool IsActive { get; set; } = true;

        public virtual OrganizationUnitEntity? Parent { get; set; }
        public virtual ICollection<OrganizationUnitEntity> Children { get; set; } = new List<OrganizationUnitEntity>();
        public virtual UserEntity? Manager { get; set; }
        public virtual CostCenterEntity? CostCenter { get; set; }
        public virtual ICollection<UserOrganizationUnitEntity> Members { get; set; } = new List<UserOrganizationUnitEntity>();
    }
}
