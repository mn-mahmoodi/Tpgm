using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Entities
{
    /// <summary>
    /// مقدار ویژگی برای یک آیتم کاتالوگ خاص
    /// </summary>
    public class CatalogAttributeValueEntity : BaseEntity
    {
        public int CatalogId { get; set; }
        public int AttributeId { get; set; }

        // ذخیره‌سازی چندگانه
        public string? AttributeValue { get; set; }
        public string? Unit { get; set; }
        public decimal? NumericValue { get; set; }
        public bool? BooleanValue { get; set; }
        public DateTime? DateValue { get; set; }
        public string? JsonValue { get; set; }

        public int SortOrder { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsVerified { get; set; }
        public string? ValueSource { get; set; }
        public DateTime? VerifiedDate { get; set; }
        public int? VerifiedById { get; set; }
        public string? Notes { get; set; }

        public virtual CatalogEntity CatalogItem { get; set; } = null!;
        public virtual AttributeEntity Attribute { get; set; } = null!;
    }
}
