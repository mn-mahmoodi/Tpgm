using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities.Asset
{
    public enum AssetComponentType
    {
        CatalogItem = 1,
        SubAsset = 2
    }

    public class AssetComponentEntity : BaseEntity
    {
        // ⭐ کلید خارجی به دارایی اصلی
        public int ParentAssetId { get; set; }

        // ⭐ نوع قطعه (کاتالوگ یا زیردارایی)
        public AssetComponentType ComponentType { get; set; }

        // ⭐ شناسه کاتالوگ (در صورت انتخاب از کاتالوگ)
        public int? CatalogItemId { get; set; }

        // ⭐ شناسه زیردارایی (در صورت انتخاب دارایی)
        public int? ChildAssetId { get; set; }

        // تعداد (فقط برای قطعات کاتالوگی معنا دارد)
        public int Quantity { get; set; } = 1;

        public string? Notes { get; set; }

        // ===== روابط =====
        [ForeignKey(nameof(ParentAssetId))]
        public virtual AssetEntity ParentAsset { get; set; } = null!;

        [ForeignKey(nameof(CatalogItemId))]
        public virtual CatalogEntity? CatalogItem { get; set; }

        [ForeignKey(nameof(ChildAssetId))]
        public virtual AssetEntity? ChildAsset { get; set; }
    }
}