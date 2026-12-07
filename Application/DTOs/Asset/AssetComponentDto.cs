using Core.Entities;
using Core.Entities.Asset;

namespace Application.DTOs.Asset
{
    public class AssetComponentDto : BaseDto
    {
        public int ParentAssetId { get; set; }
        public string? ParentAssetNumber { get; set; }

        public AssetComponentType ComponentType { get; set; }
        public string? ComponentTypeName { get; set; }

        public int? CatalogId { get; set; }
        public string? CatalogCode { get; set; }
        public string? CatalogTitle { get; set; }

        public int? ChildAssetId { get; set; }
        public string? ChildAssetNumber { get; set; }

        public int Quantity { get; set; }
        public string? Notes { get; set; }
    }

    public class AssetComponentCreateDto
    {
        public int ParentAssetId { get; set; }
        public AssetComponentType ComponentType { get; set; }
        public int? CatalogId { get; set; }
        public int? ChildAssetId { get; set; }
        public int Quantity { get; set; } = 1;
        public string? Notes { get; set; }
    }
}