
using Core.Enums;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace Core.Entities
{
    public class UserEntity : IdentityUser<int>, IAuditable, ISoftDelete
    {
        public int? PeopleId { get; set; }

        public AuthenticationType AuthenticationType { get; set; } = AuthenticationType.Database;

        public bool IsActive { get; set; } = true;
        public DateTime? LastLogin { get; set; }

        public string? RefreshToken { get; set; }
        public DateTime? RefreshTokenExpiry { get; set; }

        // حسابرسی
        public DateTime CreateDate { get; set; } = DateTime.UtcNow;
        public int CreatedById { get; set; } = 0;
        public DateTime? ModifyDate { get; set; }
        public int? ModifiedById { get; set; }
        public bool IsDeleted { get; set; } = false;

        public virtual PeopleEntity? People { get; set; }
        public virtual ICollection<UserAccessEntity> UserAccesses { get; set; } = new List<UserAccessEntity>();
        public virtual ICollection<UserOrganizationUnitEntity> OrganizationUnits { get; set; } = new List<UserOrganizationUnitEntity>();
    }

    public enum AuthenticationType
    {
        [EnumMeta("دیتابیس")]
        Database = 1500,
        [EnumMeta("اکتیودایرکتوری")]
        LDAP = 1501
    }


}