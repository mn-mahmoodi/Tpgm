using Core.Entities.ActivityReport;
using Core.Entities.Asset;

namespace Core.Entities
{
    /// <summary>
    /// پاسخ ثبت‌شده برای یک آیتم چک‌لیست در یک گزارش.
    /// </summary>
    public class MaintenanceChecklistResultEntity : BaseEntity
    {
        // ===== اتصال به آیتم چک‌لیست =====
        public int MaintenanceChecklistId { get; set; }

        // ===== اتصال به بستر گزارش‌دهی (یکی از این‌ها پر می‌شود) =====
        public int? MaintenanceActivityResultId { get; set; }     // اگر از طریق فعالیت ثبت شده
        public int? AssetStatusId { get; set; }                   // اگر صرفاً وضعیت دارایی بوده
        public int? ActivityReportAttributeValueId { get; set; }  // اگر مستقیماً به مقدار فیلد پویا متصل است

        // ===== پاسخ‌ها =====
        public bool? BooleanValue { get; set; }    // برای سوالات بله/خیر
        public decimal? NumericValue { get; set; } // برای سوالات عددی (مثل حجم فایل)
        public string? TextValue { get; set; }     // برای سوالات متنی
        public string? Note { get; set; }          // توضیحات اضافی توسط کاربر

        // ===== روابط =====
        public virtual MaintenanceChecklistEntity MaintenanceChecklist { get; set; } = null!;
        public virtual MaintenanceActivityResultEntity? MaintenanceActivityResult { get; set; }
        public virtual AssetStatusEntity? AssetStatus { get; set; }
        public virtual ActivityReportAttributeValueEntity? ActivityReportAttributeValue { get; set; }
    }
}