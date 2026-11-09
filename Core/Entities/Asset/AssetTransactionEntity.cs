using Core.Entities.Asset;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Entities
{
    /// <summary>
    /// تراکنش دارایی (امانت، بازگشت، انتقال)
    /// </summary>
    public class AssetTransactionEntity : BaseEntity
    {
        public int PhysicalAssetId { get; set; }
        public int MemberId { get; set; }
        public int? IssuedById { get; set; }
        public int? ReceivedById { get; set; }

        public int TransactionTypeId { get; set; }   // SystemEnumTypes.TransactionType
        public DateTime TransactionDate { get; set; }
        public DateTime? DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public DateTime? ActualReturnDate { get; set; }

        public int StatusId { get; set; }            // SystemEnumTypes.TransactionStatus
        public int RenewalCount { get; set; }
        public bool IsOverdue => DueDate.HasValue && DateTime.UtcNow > DueDate && StatusId == SystemEnumIds.TransactionStatus.Active; // ⭐ قبلاً StatusId == 1 (همیشه false) و DateTime.Now بود
        public int? OverdueDays => IsOverdue ? (int)(DateTime.UtcNow - DueDate!.Value).TotalDays : null;

        public int? CheckOutConditionId { get; set; }  // SystemEnumTypes.Condition
        public int? CheckInConditionId { get; set; }
        public string? CheckOutNotes { get; set; }
        public string? CheckInNotes { get; set; }

        public decimal? LateFee { get; set; }
        public decimal? DamageFee { get; set; }
        public decimal? ProcessingFee { get; set; }
        public bool FeesPaid { get; set; }

        public virtual AssetEntity Asset { get; set; } = null!;
        public virtual MemberEntity Member { get; set; } = null!;
        public virtual MemberEntity? IssuedBy { get; set; }
        public virtual MemberEntity? ReceivedBy { get; set; }
        public virtual SystemEnumEntity TransactionType { get; set; } = null!;
        public virtual SystemEnumEntity Status { get; set; } = null!;
        public virtual SystemEnumEntity? CheckOutCondition { get; set; }
        public virtual SystemEnumEntity? CheckInCondition { get; set; }
        public virtual ICollection<RenewalEntity> Renewals { get; set; } = new List<RenewalEntity>();
        public virtual ICollection<FineEntity> Fines { get; set; } = new List<FineEntity>();

        /// <summary>
        /// تغییرات وضعیت ناشی از این تراکنش
        /// </summary>
        public virtual ICollection<AssetStatusHistoryEntity> StatusChanges { get; set; }
            = new List<AssetStatusHistoryEntity>();
    }

}
