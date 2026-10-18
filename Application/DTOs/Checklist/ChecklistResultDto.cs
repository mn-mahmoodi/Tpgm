namespace Application.DTOs.Checklist
{
    // DTO برای دریافت پاسخ‌ها از سمت فرانت‌اند در زمان ثبت گزارش
    public class CreateChecklistResultDto
    {
        public int MaintenanceChecklistId { get; set; }
        public bool? BooleanValue { get; set; }
        public decimal? NumericValue { get; set; }
        public string? TextValue { get; set; }
        public string? Note { get; set; }
    }
}