using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities
{
    /// <summary>
    /// تاریخچه تغییرات مکان استقرار، کد مبتنی بر مکان (AKS) و تحویل‌گیرنده دارایی.
    /// هر رکورد یک «بازه اعتبار» را نشان می‌دهد: FromDate → ToDate (null = جاری).
    /// </summary>
    public class AssetLocationHistoryEntity : BaseEntity
    {
        public int AssetId { get; set; }

        // ===== سه فیلد تحت پایش (Snapshot در این بازه) =====
        public int? LocationId { get; set; }

        /// <summary>کد مبتنی بر مکان (AKS).</summary>
        [MaxLength(100)]
        public string? Code { get; set; }

        /// <summary>تحویل‌گیرنده.</summary>
        public int? HolderId { get; set; }

        // ===== بازه زمانی اعتبار =====
        /// <summary>شروع بازه اعتبار این رکورد.</summary>
        public DateTime FromDate { get; set; }

        /// <summary>پایان بازه اعتبار. null = رکورد جاری (فعال).</summary>
        public DateTime? ToDate { get; set; }

        // ===== متادیتا =====
        [MaxLength(1000)]
        public string? Remarks { get; set; }

        public int? ChangedById { get; set; }

        // ===== روابط =====
        [ForeignKey(nameof(AssetId))]
        public virtual AssetEntity Asset { get; set; } = null!;

        [ForeignKey(nameof(LocationId))]
        public virtual LocationEntity? Location { get; set; }

        [ForeignKey(nameof(HolderId))]
        public virtual MemberEntity? Holder { get; set; }

        [ForeignKey(nameof(ChangedById))]
        public virtual UserEntity? ChangedBy { get; set; }
    }
}