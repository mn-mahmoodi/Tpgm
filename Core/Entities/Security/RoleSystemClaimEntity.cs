using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Core.Entities
{
    /// <summary>
    /// ارتباط نقش و ادعای سیستمی
    /// </summary>
    public class RoleSystemClaimEntity : BaseEntity
    {
        public int RoleId { get; set; }
        public int SystemClaimId { get; set; }

        public virtual RoleEntity Role { get; set; } = null!;
        public virtual SystemClaimEntity SystemClaim { get; set; } = null!;
    }
}
