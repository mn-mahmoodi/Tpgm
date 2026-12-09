using Core.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities
{

        public class AssetComponentEntity : BaseEntity
        {
            public int ParentAssetId { get; set; }

            public AssetComponentType ComponentType { get; set; }

            public int? CatalogId { get; set; }                 // قطعه از کاتالوگ
            public int? ChildAssetId { get; set; }              // زیردارایی

            public int Quantity { get; set; } = 1;
            public string? Notes { get; set; }

            public virtual AssetEntity ParentAsset { get; set; } = null!;
            public virtual CatalogEntity? Catalog { get; set; }
            public virtual AssetEntity? ChildAsset { get; set; }
        }

        public enum AssetComponentType : short
        {
            [EnumMeta("کاتالوگ")]
            CatalogItem = 1,

            [EnumMeta("دارایی")]
            SubAsset = 2
        }
    

}