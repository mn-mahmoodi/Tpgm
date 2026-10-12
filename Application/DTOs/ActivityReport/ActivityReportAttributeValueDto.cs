using Application.DTOs.Asset;
using Application.DTOs.Maintenance;

namespace Application.DTOs.ActivityReport
{
    public class ActivityReportAttributeValueDto : BaseDto
    {
        public int ActivityReportId { get; set; }
        public int? ActivityReportItemId { get; set; }
        public int AttributeId { get; set; }
        public string? AttributeKey { get; set; }
        public string? Title { get; set; }

        public string? StringValue { get; set; }
        public decimal? NumericValue { get; set; }
        public bool? BooleanValue { get; set; }
        public DateTime? DateValue { get; set; }
        public TimeSpan? TimeValue { get; set; }
        public string? JsonValue { get; set; }
        public string? Note { get; set; }
    }

    public class CreateActivityReportAttributeValueDto
    {
        public int AttributeId { get; set; }
        public string? StringValue { get; set; }
        public decimal? NumericValue { get; set; }
        public bool? BooleanValue { get; set; }
        public DateTime? DateValue { get; set; }
        public TimeSpan? TimeValue { get; set; }
        public string? JsonValue { get; set; }
        public string? Note { get; set; }

        // ساختار یکپارچه: وضعیت تجهیز (فقط وقتی Attribute از نوع وضعیت تجهیز 7013 باشد)
        public CreateAssetStatusDto? AssetStatus { get; set; }

        // ساختار یکپارچه: نتیجه فعالیت/بازدید (فقط وقتی Attribute از نوع 7012/7014 باشد)
        public CreateMaintenanceActivityResultDto? ActivityResult { get; set; }
    }
}
