using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Core.Entities
{
    /// <summary>
    /// دسترسی‌های کاربر (نقش یا ادعای مستقیم)
    /// </summary>
    public class UserAccessEntity : BaseEntity
    {
        public int UserId { get; set; }

        /// <summary>
        /// نقش (اختیاری، در صورت عدم استفاده از SystemClaim)
        /// </summary>
        public int? RoleId { get; set; }

        /// <summary>
        /// ادعای مستقیم (اختیاری، در صورت عدم استفاده از Role)
        /// </summary>
        public int? SystemClaimId { get; set; }

        /// <summary>
        /// تاریخ شروع اعتبار
        /// </summary>
        public DateTime? FromDate { get; set; }

        /// <summary>
        /// تاریخ پایان اعتبار
        /// </summary>
        public DateTime? ToDate { get; set; }

        public virtual UserEntity User { get; set; } = null!;
        public virtual RoleEntity? Role { get; set; }
        public virtual SystemClaimEntity? SystemClaim { get; set; }
    }
}
