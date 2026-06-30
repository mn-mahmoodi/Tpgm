using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Entities
{
    /// <summary>
    /// ادعاهای مستقیم کاربر (بدون نقش)
    /// </summary>
    public class UserSystemClaimEntity : BaseEntity
    {
        public int UserId { get; set; }
        public int SystemClaimId { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }

        public virtual UserEntity User { get; set; } = null!;
        public virtual SystemClaimEntity SystemClaim { get; set; } = null!;
    }
}
