namespace Application.DTOs.Checklist
{
    public class ChecklistDto : BaseDto
    {
        public string Text { get; set; } = string.Empty;
        public int InputTypeId { get; set; }
        public string? Unit { get; set; }
        public decimal? MinValue { get; set; }
        public decimal? MaxValue { get; set; }
        public bool IsRequired { get; set; }
        public int SortOrder { get; set; }
    }

        // DTO برای دریافت پاسخ‌ها از سمت فرانت‌اند در زمان ثبت گزارش
        public class ChecklistResultDto
        {
            public int MaintenanceChecklistItemId { get; set; }
            public bool? BooleanValue { get; set; }
            public decimal? NumericValue { get; set; }
            public string? TextValue { get; set; }
            public string? Note { get; set; }
        }
}