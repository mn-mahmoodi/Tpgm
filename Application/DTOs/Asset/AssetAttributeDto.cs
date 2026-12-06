namespace Application.DTOs.Asset
{
    public class AssetAttributeDto : BaseDto
    {
        public int AssetId { get; set; }
        public string? AssetNumber { get; set; }

        public int AttributeTypeId { get; set; }
        public string? AttributeTypeName { get; set; }

        public int AttributeValueId { get; set; }
        public string? AttributeValueName { get; set; }

        public string? Remarks { get; set; }
        public bool IsActive { get; set; }
        public int DisplayOrder { get; set; }
    }

    public class CreateAssetAttributeDto
    {
        public int AssetId { get; set; }
        public int AttributeTypeId { get; set; }
        public int AttributeValueId { get; set; }
        public string? Remarks { get; set; }
        public int DisplayOrder { get; set; } = 0;
    }

}
