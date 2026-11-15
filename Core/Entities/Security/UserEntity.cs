
using Core.Enums;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace Core.Entities
{
    /// <summary>
    /// کاربران سیستم
    /// </summary>
    public class UserEntity : IdentityUser<int>, IAuditable, ISoftDelete
    {
        /// <summary>
        /// کلید خارجی به People
        /// </summary>
        public int? PeopleId { get; set; }
        public AuthenticationType AuthenticationType { get; set; } = AuthenticationType.Database;
        public bool IsActive { get; set; } = true;

        public DateTime? LastLogin { get; set; }

        // توکن رفرش برای چرخش توکن
        public string? RefreshToken { get; set; }
        public DateTime? RefreshTokenExpiry { get; set; }

        // فیلدهای حسابرسی
        public DateTime CreateDate { get; set; } = DateTime.UtcNow;
        public int CreatedById { get; set; } = 0;
        public DateTime? ModifyDate { get; set; }
        public int? ModifiedById { get; set; }

        // حذف نرم
        public bool IsDeleted { get; set; } = false;

        // روابط
        public virtual PeopleEntity? People { get; set; }
        public virtual ICollection<UserAccessEntity> UserAccesses { get; set; } = new List<UserAccessEntity>();
    }

    public enum AuthenticationType
    {
        Database = 1500,   // احراز هویت داخلی (دیتابیس)
        LDAP = 1501        // احراز هویت از طریق Active Directory
    }


}