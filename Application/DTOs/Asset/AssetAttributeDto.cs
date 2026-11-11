namespace Application.DTOs.Asset
{
    public class AssetAttributeDto : BaseDto<int>
    {
        public int AssetId { get; set; }
        public int AttributeTypeId { get; set; }             // FK SystemEnum
        public int AttributeValueId { get; set; }            // FK SystemEnum
        public string? Remarks { get; set; }
        public bool IsActive { get; set; }
        public int DisplayOrder { get; set; }

        public string? AssetNumber { get; set; }
        public string? AssetName { get; set; }
        public string? AttributeTypeName { get; set; }
        public string? AttributeValueName { get; set; }
    }

}
