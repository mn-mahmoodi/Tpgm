using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities.Asset
{
    public class AssetComponentEntity : BaseEntity
    {
        /// <summary>کلید خارجی به دارایی اصلی</summary>
        public int ParentAssetId { get; set; }

        /// <summary>نوع قطعه (کاتالوگ یا زیردارایی)</summary>
        public AssetComponentType ComponentType { get; set; }

        /// <summary>شناسه کاتالوگ (در صورت انتخاب از کاتالوگ)</summary>
        public int? CatalogId { get; set; }

        /// <summary>شناسه زیردارایی (در صورت انتخاب دارایی)</summary>
        public int? ChildAssetId { get; set; }

        /// <summary>تعداد (فقط برای قطعات کاتالوگی معنا دارد)</summary>
        public int Quantity { get; set; } = 1;

        public string? Notes { get; set; }

        // ===== روابط =====
        [ForeignKey(nameof(ParentAssetId))]
        public virtual AssetEntity ParentAsset { get; set; } = null!;

        [ForeignKey(nameof(CatalogId))]
        public virtual CatalogEntity? CatalogItem { get; set; }

        [ForeignKey(nameof(ChildAssetId))]
        public virtual AssetEntity? ChildAsset { get; set; }
    }

    public enum AssetComponentType : short
    {
        [Display(Name = "کاتالوگ")]
        CatalogItem = 1,

        [Display(Name = "دارایی")]
        SubAsset = 2
    }

}