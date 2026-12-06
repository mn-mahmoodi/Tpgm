using Core.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Entities.Asset
{
    // ============================================================
    //  LoanTransactionEntity.cs
    //  جایگزین: Member + BorrowingPolicy + Reservation + Renewal + Fine
    // ============================================================

    public class LoanTransactionEntity : BaseEntity
    {
        // چه چیزی
        public int? AssetId { get; set; }
        public int? CatalogId { get; set; }
        public decimal Quantity { get; set; } = 1;

        // به چه کسی
        public int PeopleId { get; set; }

        // برای چه کاری
        public int? WorkOrderId { get; set; }

        // زمان‌ها
        public DateTime CheckOutDate { get; set; }
        public DateTime? DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }

        // وضعیت
        public LoanStatus Status { get; set; } = LoanStatus.Active;

        // تمدید و هزینه
        public int RenewalCount { get; set; }
        public decimal? LateFee { get; set; }
        public decimal? DamageFee { get; set; }
        public decimal? OtherFee { get; set; }
        public bool FeesPaid { get; set; }

        // شرایط
        public Condition? CheckOutCondition { get; set; }
        public Condition? CheckInCondition { get; set; }

        // تحویل‌دهنده و تحویل‌گیرنده
        public int? IssuedById { get; set; }
        public int? ReceivedById { get; set; }

        // روابط
        public virtual AssetEntity? Asset { get; set; }
        public virtual CatalogEntity? Catalog { get; set; }
        public virtual PeopleEntity People { get; set; } = null!;
        public virtual WorkOrderEntity? WorkOrder { get; set; }
        public virtual UserEntity? IssuedBy { get; set; }
        public virtual UserEntity? ReceivedBy { get; set; }
    }

    public enum LoanStatus : short
    {
        [EnumMeta("فعال")]
        Active = 1,

        [EnumMeta("بازگشت داده شده")]
        Returned = 2,

        [EnumMeta("معوق")]
        Overdue = 3,

        [EnumMeta("گم‌شده")]
        Lost = 4,

        [EnumMeta("آسیب‌دیده")]
        Damaged = 5
    }

}
