using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Entities
{
    public class UserOrganizationUnitEntity : BaseEntity
    {
        public int UserId { get; set; }
        public int OrganizationUnitId { get; set; }

        /// <summary>واحد اصلی کاربر</summary>
        public bool IsPrimary { get; set; }

        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }

        public virtual UserEntity User { get; set; } = null!;
        public virtual OrganizationUnitEntity OrganizationUnit { get; set; } = null!;
    }
}
