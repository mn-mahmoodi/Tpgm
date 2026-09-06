namespace Core.Entities
{
    /// <summary>
    /// ویژگی/برچسب پویا برای دارایی (AssetAttribute)
    /// یک دارایی می‌تواند چند ویژگی داشته باشد.
    /// نوع و مقدار ویژگی از جدول SystemEnums (درخت‌های Enum مختلف) انتخاب می‌شود.
    /// </summary>
    public class AssetAttributeEntity : BaseEntity
    {
        /// <summary>
        /// دارایی مرتبط
        /// </summary>
        public int AssetId { get; set; }

        /// <summary>
        /// نوع ویژگی (SystemEnumTypes.AssetAttributeType)
        /// مثلاً: EquipmentGroup ، UnitArea ، Criticality
        /// </summary>
        public int AttributeTypeId { get; set; }

        /// <summary>
        /// مقدار ویژگی (یکی از مقادیر زیرمجموعه نوع ویژگی)
        /// مثلاً: Boiler ، Turbine ، Unit1 ، Critical
        /// </summary>
        public int AttributeValueId { get; set; }

        /// <summary>
        /// توضیحات تکمیلی (اختیاری)
        /// </summary>
        public string? Remarks { get; set; }

        public bool IsActive { get; set; } = true;
        public int DisplayOrder { get; set; }

        // ===== روابط =====
        public virtual AssetEntity Asset { get; set; } = null!;
        public virtual SystemEnumEntity AttributeType { get; set; } = null!;
        public virtual SystemEnumEntity AttributeValue { get; set; } = null!;
    }
}
