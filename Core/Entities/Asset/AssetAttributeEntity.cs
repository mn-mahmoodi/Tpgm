namespace Core.Entities
{
    public class AssetAttributeEntity : BaseEntity
    {
        public int AssetId { get; set; }

        /// <summary>نوع ویژگی (از SystemEnum یا enum اختصاصی)</summary>
        public int AttributeTypeId { get; set; }

        /// <summary>مقدار ویژگی</summary>
        public int AttributeValueId { get; set; }

        public string? Remarks { get; set; }
        public bool IsActive { get; set; } = true;
        public int DisplayOrder { get; set; }

        public virtual AssetEntity Asset { get; set; } = null!;
        public virtual SystemEnumEntity AttributeType { get; set; } = null!;
        public virtual SystemEnumEntity AttributeValue { get; set; } = null!;
    }
}
