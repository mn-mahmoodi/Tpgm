using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Entities
{
    /// <summary>
    /// تعریف ویژگی پویا (مثلاً رنگ، اندازه، پردازنده)
    /// </summary>
    public class AttributeEntity : BaseEntity
    {
        public string AttributeName { get; set; } = string.Empty;
        public string? DisplayName { get; set; }
        public string? Description { get; set; }
        public string? Code { get; set; }
        public string? AttributeGroup { get; set; }
        public string? Category { get; set; }

        public int DataTypeId { get; set; }   // SystemEnumTypes.AttributeDataType
        public string? DefaultUnit { get; set; }
        public string? AllowedUnits { get; set; }
        public string? ValidationRule { get; set; }
        public string? DefaultValue { get; set; }
        public string? AllowedValues { get; set; }
        public decimal? MinValue { get; set; }
        public decimal? MaxValue { get; set; }
        public int? MaxLength { get; set; }

        public int SortOrder { get; set; }
        public bool IsSearchable { get; set; }
        public bool IsFilterable { get; set; }
        public bool IsMandatory { get; set; }
        public bool IsVisibleInList { get; set; }
        public bool IsVisibleInDetail { get; set; }
        public bool IsVisibleInReports { get; set; }
        public string? Placeholder { get; set; }
        public string? HelpText { get; set; }
        public string? Icon { get; set; }

        public string? ApplicableEntryTypes { get; set; }   // JSON array
        public string? ApplicableCategories { get; set; }
        public bool IsGlobal { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsSystemDefined { get; set; }
        public bool AllowCustomValues { get; set; }
        public bool IsMultiValue { get; set; }

        public virtual SystemEnumEntity DataType { get; set; } = null!;
        public virtual ICollection<CatalogAttributeValueEntity> AttributeValues { get; set; } = new List<CatalogAttributeValueEntity>();
    }
}
