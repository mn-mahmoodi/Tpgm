using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities.Asset
{
    /// <summary>
    /// تاریخچه تغییرات مکان استقرار، کد مبتنی بر مکان (AKS) و تحویل‌گیرنده دارایی
    /// </summary>
    public class AssetLocationHistoryEntity : BaseEntity
    {
        public int AssetId { get; set; }

        // سه فیلد تحت پایش (Snapshot در این بازه)
        public int? LocationId { get; set; }
        public string? Code { get; set; }        // کد مبتنی بر مکان (AKS)
        public int? HolderId { get; set; }        // تحویل‌گیرنده

        // بازه زمانی اعتبار
        public DateTime FromDate { get; set; }
        public DateTime? ToDate { get; set; }     // null = رکورد جاری (فعال)

        // متادیتا
        public string? Remarks { get; set; }
        public int? ChangedById { get; set; }

        // روابط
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