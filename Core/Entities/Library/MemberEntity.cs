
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

        public int MemberTypeId { get; set; }        // SystemEnumTypes.MemberType
        public DateTime MembershipStart { get; set; }
        public DateTime? MembershipEnd { get; set; }
        public int StatusId { get; set; }            // SystemEnumTypes.MemberStatus

        public int MaxBorrowLimit { get; set; } = 10;
        public int CurrentBorrowedCount { get; set; }
        public bool HasOverdueItems { get; set; }
        public bool HasFines { get; set; }
        public decimal TotalFinesBalance { get; set; }

        public string? CardNumber { get; set; }
        public string? PIN { get; set; }
        public string? RFID { get; set; }

        public int NotificationPreferencesId { get; set; } // SystemEnumTypes.NotificationMethod
        public string? PreferredLanguage { get; set; }

        public virtual PeopleEntity People { get; set; } = null!;
        public virtual WarehouseEntity? AssignedWarehouse { get; set; }
        public virtual SystemEnumEntity MemberType { get; set; } = null!;
        public virtual SystemEnumEntity Status { get; set; } = null!;
        public virtual SystemEnumEntity NotificationPreferences { get; set; } = null!;

        public virtual ICollection<AssetTransactionEntity> Transactions { get; set; } = new List<AssetTransactionEntity>();
        public virtual ICollection<ReservationEntity> Reservations { get; set; } = new List<ReservationEntity>();
        public virtual ICollection<FineEntity> Fines { get; set; } = new List<FineEntity>();
        public virtual ICollection<BorrowingPolicyEntity> BorrowingPolicies { get; set; } = new List<BorrowingPolicyEntity>();
    }

    /// <summary>
    /// سیاست امانت
    /// </summary>
    public class BorrowingPolicyEntity : BaseEntity
    {
        public int? CatalogItemId { get; set; }
        public int? CategoryId { get; set; }
        public int? MemberTypeId { get; set; }

        public int BorrowingPeriodDays { get; set; } = 14;
        public int MaxRenewals { get; set; } = 2;
        public int RenewalPeriodDays { get; set; } = 14;
        public int MaxItemsPerMember { get; set; } = 10;
        public int MaxReservationsPerMember { get; set; } = 5;
        public int ReservationHoldDays { get; set; } = 3;

        public decimal DailyLateFee { get; set; }
        public decimal MaxLateFee { get; set; }
        public decimal DamageFeeMultiplier { get; set; } = 1.5m;
        public decimal LostItemFeeMultiplier { get; set; } = 2.0m;

        public bool AllowRenewals { get; set; } = true;
        public bool AllowReservations { get; set; } = true;
        public bool AllowHolds { get; set; } = true;
        public int MinimumMembershipDays { get; set; } = 0;

        public virtual CatalogEntity? CatalogItem { get; set; }
        public virtual CatalogCategoryEntity? Category { get; set; }
        public virtual SystemEnumEntity? MemberType { get; set; }
    }

    /// <summary>
    /// جریمه
    /// </summary>
    public class FineEntity : BaseEntity
    {
        public int MemberId { get; set; }
        public int? TransactionId { get; set; }
        public int? PhysicalAssetId { get; set; }

        public int FineTypeId { get; set; }        // SystemEnumTypes.FineType
        public decimal Amount { get; set; }
        public decimal AmountPaid { get; set; }

        public DateTime IssuedDate { get; set; }
        public DateTime? DueDate { get; set; }
        public DateTime? PaidDate { get; set; }

        public string Description { get; set; } = string.Empty;
        public string? Notes { get; set; }

        public bool IsWaived { get; set; }
        public string? WaivedReason { get; set; }
        public int? WaivedById { get; set; }
        public DateTime? WaivedDate { get; set; }

        [NotMapped] public decimal Balance => Amount - AmountPaid;

        public virtual MemberEntity Member { get; set; } = null!;
        public virtual AssetTransactionEntity? Transaction { get; set; }
        public virtual AssetEntity? Asset { get; set; }
        public virtual MemberEntity? WaivedBy { get; set; }
        public virtual SystemEnumEntity FineType { get; set; } = null!;
    }

    /// <summary>
    /// تمدید امانت
    /// </summary>
    public class RenewalEntity : BaseEntity
    {
        public int TransactionId { get; set; }
        public int RenewalNumber { get; set; }
        public DateTime OldDueDate { get; set; }
        public DateTime NewDueDate { get; set; }
        public int RenewedById { get; set; }
        public string? Reason { get; set; }
        public bool IsAutomatic { get; set; }

        public virtual AssetTransactionEntity Transaction { get; set; } = null!;
        public virtual MemberEntity RenewedBy { get; set; } = null!;
    }

    /// <summary>
    /// رزرو
    /// </summary>
    public class ReservationEntity : BaseEntity
    {
        public int CatalogId { get; set; }
        public int? PhysicalAssetId { get; set; }
        public int MemberId { get; set; }

        public DateTime ReservationDate { get; set; }
        public DateTime? NotifyByDate { get; set; }
        public DateTime? PickupByDate { get; set; }
        public DateTime? CancellationDate { get; set; }

        public int StatusId { get; set; }          // SystemEnumTypes.ReservationStatus
        public int PositionInQueue { get; set; }
        public string? Notes { get; set; }

        public bool NotificationSent { get; set; }
        public DateTime? NotificationDate { get; set; }
        public int NotificationMethodId { get; set; } // SystemEnumTypes.NotificationMethod

        public virtual CatalogEntity Catalog { get; set; } = null!;
        public virtual AssetEntity? Asset { get; set; }
        public virtual MemberEntity Member { get; set; } = null!;
        [ForeignKey(nameof(StatusId))] 
        public virtual SystemEnumEntity Status { get; set; } = null!;
        [ForeignKey(nameof(NotificationMethodId))] 
        public virtual SystemEnumEntity NotificationMethod { get; set; } = null!;
    }
}