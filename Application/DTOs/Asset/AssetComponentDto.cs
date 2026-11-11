using Core.Entities.Asset;

namespace Application.DTOs.Asset
{
    public class AssetComponentDto : BaseDto<int>
    {
        public int ParentAssetId { get; set; }

        // ⭐ enum جایگزین int ComponentType
        public AssetComponentType ComponentType { get; set; }

        public int? CatalogItemId { get; set; }              // NOTE: entity uses CatalogId — mapping explicit
        public string? CatalogItemCode { get; set; }
        public string? CatalogItemTitle { get; set; }
        public int? ChildAssetId { get; set; }
        public string? ChildAssetNumber { get; set; }
        public int Quantity { get; set; }
        public string? Notes { get; set; }
    }
}