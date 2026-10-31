namespace Application.DTOs.Asset
{
    public class AssetComponentDto : BaseDto<int>
    {
        public int ParentAssetId { get; set; }
        public int ComponentType { get; set; } // 1=Catalog, 2=Asset
        public int? CatalogItemId { get; set; }
        public string? CatalogItemCode { get; set; }
        public string? CatalogItemTitle { get; set; }
        public int? ChildAssetId { get; set; }
        public string? ChildAssetNumber { get; set; }
        public int Quantity { get; set; }
        public string? Notes { get; set; }
    }
}