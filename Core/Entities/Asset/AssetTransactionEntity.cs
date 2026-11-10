using Core.Entities.Asset;
using Core.Enums;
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

        public TransactionType TransactionType { get; set; } = TransactionType.CheckOut;   // ⭐ enum (TransactionType) — smallint؛ جایگزین TransactionTypeId + navigation
        public DateTime TransactionDate { get; set; }
        public DateTime? DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public DateTime? ActualReturnDate { get; set; }

        public TransactionStatus Status { get; set; } = TransactionStatus.Active;   // ⭐ enum (TransactionStatus) — smallint؛ جایگزین StatusId + navigation
        public int RenewalCount { get; set; }
        public bool IsOverdue => DueDate.HasValue && DateTime.UtcNow > DueDate && Status == TransactionStatus.Active; // ⭐ قبلاً StatusId == 1 (همیشه false) و DateTime.Now بود
        public int? OverdueDays => IsOverdue ? (int)(DateTime.UtcNow - DueDate!.Value).TotalDays : null;

        public Condition? CheckOutCondition { get; set; }   // ⭐ enum (Condition) — smallint؛ جایگزین CheckOutConditionId + navigation
        public Condition? CheckInCondition { get; set; }   // ⭐ enum (Condition) — smallint؛ جایگزین CheckInConditionId + navigation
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
        public virtual ICollection<RenewalEntity> Renewals { get; set; } = new List<RenewalEntity>();
        public virtual ICollection<FineEntity> Fines { get; set; } = new List<FineEntity>();

        /// <summary>
        /// تغییرات وضعیت ناشی از این تراکنش
        /// </summary>
        public virtual ICollection<AssetStatusHistoryEntity> StatusChanges { get; set; }
            = new List<AssetStatusHistoryEntity>();
    }

    /// <summary>نوع تراکنش. مقدارها = Code رکوردهای SystemEnums (ریشهٔ «TransactionType»)؛ در دیتابیس به‌صورت smallint ذخیره می‌شود.</summary>
    [SystemEnumFamily("TransactionType", Title = "نوع تراکنش", Description = "امانت، بازگشت، تمدید و ...")]
    public enum TransactionType : short
    {
        [EnumMeta("امانت", Description = "خروج دارایی به امانت")]
        CheckOut = 160,
        [EnumMeta("بازگشت", Description = "بازگشت دارایی")]
        CheckIn = 161,
        [EnumMeta("تمدید", Description = "تمدید مدت امانت")]
        Renewal = 162,
        [EnumMeta("انتقال", Description = "انتقال به مکان دیگر")]
        Transfer = 163,
    }

    /// <summary>وضعیت تراکنش. مقدارها = Code رکوردهای SystemEnums (ریشهٔ «TransactionStatus»)؛ در دیتابیس به‌صورت smallint ذخیره می‌شود.</summary>
    [SystemEnumFamily("TransactionStatus", Title = "وضعیت تراکنش", Description = "وضعیت هر تراکنش دارایی")]
    public enum TransactionStatus : short
    {
        [EnumMeta("فعال", Description = "تراکنش فعال")]
        Active = 170,
        [EnumMeta("بازگشت داده شده", Description = "دارایی بازگشت داده شده")]
        Returned = 171,
        [EnumMeta("تمدید شده", Description = "تمدید انجام شده")]
        Renewed = 172,
    }


}
