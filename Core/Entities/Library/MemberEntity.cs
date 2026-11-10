
using Core.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities
{
    /// <summary>
    /// عضو کتابخانه / پرسنل
    /// </summary>
    public class MemberEntity : BaseEntity
    {
        public int PeopleId { get; set; }
        public int? AssignedWarehouseId { get; set; }

        public string MemberNumber { get; set; } = string.Empty;
        public string? EmployeeId { get; set; }
        public string? StudentId { get; set; }
        public string? Department { get; set; }
        public string? Position { get; set; }
        public string? Company { get; set; }

        public MemberType MemberType { get; set; } = MemberType.Employee;   // ⭐ enum (MemberType) — smallint؛ جایگزین MemberTypeId + navigation
        public DateTime MembershipStart { get; set; }
        public DateTime? MembershipEnd { get; set; }
        public MemberStatus Status { get; set; } = MemberStatus.Active;   // ⭐ enum (MemberStatus) — smallint؛ جایگزین StatusId + navigation

        public int MaxBorrowLimit { get; set; } = 10;
        public int CurrentBorrowedCount { get; set; }
        public bool HasOverdueItems { get; set; }
        public bool HasFines { get; set; }
        public decimal TotalFinesBalance { get; set; }

        public string? CardNumber { get; set; }
        public string? PIN { get; set; }
        public string? RFID { get; set; }

        public NotificationMethod NotificationPreferences { get; set; } = NotificationMethod.Email;   // ⭐ enum (NotificationMethod) — smallint؛ جایگزین NotificationPreferencesId + navigation
        public string? PreferredLanguage { get; set; }

        public virtual PeopleEntity People { get; set; } = null!;
        public virtual WarehouseEntity? AssignedWarehouse { get; set; }

        public virtual ICollection<AssetTransactionEntity> Transactions { get; set; } = new List<AssetTransactionEntity>();
        public virtual ICollection<ReservationEntity> Reservations { get; set; } = new List<ReservationEntity>();
        public virtual ICollection<FineEntity> Fines { get; set; } = new List<FineEntity>();
        public virtual ICollection<BorrowingPolicyEntity> BorrowingPolicies { get; set; } = new List<BorrowingPolicyEntity>();
    }

    /// <summary>وضعیت عضو. مقدارها = Code رکوردهای SystemEnums (ریشهٔ «MemberStatus»)؛ در دیتابیس به‌صورت smallint ذخیره می‌شود.</summary>
    [SystemEnumFamily("MemberStatus", Title = "وضعیت عضو", Description = "وضعیت جاری عضویت")]
    public enum MemberStatus : short
    {
        [EnumMeta("فعال", Description = "عضویت فعال")]
        Active = 150,
        [EnumMeta("مسدود", Description = "عضویت مسدود شده")]
        Blocked = 151,
        [EnumMeta("تعلیق", Description = "عضویت معلق")]
        Suspended = 152,
    }

}