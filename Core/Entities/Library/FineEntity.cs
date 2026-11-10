using Core.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Core.Entities
{
    /// <summary>
    /// جریمه
    /// </summary>
    public class FineEntity : BaseEntity
    {
        public int MemberId { get; set; }
        public int? TransactionId { get; set; }
        public int? PhysicalAssetId { get; set; }

        public FineType FineType { get; set; } = FineType.Overdue;   // ⭐ enum (FineType) — smallint؛ جایگزین FineTypeId + navigation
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
    }

    /// <summary>نوع جریمه. مقدارها = Code رکوردهای SystemEnums (ریشهٔ «FineType»)؛ در دیتابیس به‌صورت smallint ذخیره می‌شود.</summary>
    [SystemEnumFamily("FineType", Title = "نوع جریمه", Description = "دیرکرد، خسارت، گم‌شدگی و ...")]
    public enum FineType : short
    {
        [EnumMeta("دیرکرد", Description = "تاخیر در بازگشت")]
        Overdue = 190,
        [EnumMeta("خسارت", Description = "آسیب به دارایی")]
        Damage = 191,
        [EnumMeta("گم‌شدگی", Description = "گم شدن دارایی")]
        Lost = 192,
        [EnumMeta("پردازش", Description = "هزینه پردازش")]
        Processing = 193,
    }

}
