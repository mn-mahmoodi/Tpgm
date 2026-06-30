namespace Application.DTOs.Common
{
    public class CatalogAttributeValueDto : BaseDto<int>
    {
        public int CatalogId { get; set; }
        public int AttributeId { get; set; }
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

        // Navigation (for response)
        public string? AttributeName { get; set; }
        public string? DisplayName { get; set; }
        public string? DataType { get; set; }
    }
}

