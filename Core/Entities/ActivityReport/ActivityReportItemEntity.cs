using Core.Entities.Asset;

namespace Core.Entities.ActivityReport
{
    /// <summary>
    /// آیتم گزارش برای هر واحد/بخش
    /// ⚠️ همه فیلدهای هاردکد حذف شدند (ProductionMW, FuelTypeId, IsCommonSteamActive, SootBlower*)
    /// </summary>
    public class ActivityReportItemEntity : BaseEntity
    {
        public int ActivityReportId { get; set; }

        /// <summary>
        /// شماره واحد/بخش
        /// </summary>
        public int UnitNumber { get; set; }

        /// <summary>
        /// بخش مرتبط (SystemEnumTypes.Department)
        /// </summary>
        public int? DepartmentId { get; set; }

        /// <summary>
        /// شماره طبقه (اختیاری)
        /// </summary>
        public int? FloorNumber { get; set; }

        /// <summary>
        /// توضیحات کلی واحد
        /// </summary>
        public string? GeneralNote { get; set; }

        // ===== روابط =====
        public virtual ActivityReportEntity ActivityReport { get; set; } = null!;
        public virtual SystemEnumEntity? Department { get; set; }

        /// <summary>
        /// مقادیر فیلدهای پویا این آیتم (سطح واحد)
        /// </summary>
        public virtual ICollection<ActivityReportAttributeValueEntity> AttributeValues { get; set; }
            = new List<ActivityReportAttributeValueEntity>();

        /// <summary>
        /// نتایج فعالیت‌های این آیتم
        /// </summary>
        public virtual ICollection<MaintenanceActivityResultEntity> ActivityResults { get; set; }
            = new List<MaintenanceActivityResultEntity>();

        /// <summary>
        /// تغییرات وضعیت دارایی‌های این واحد
        /// </summary>
        public virtual ICollection<AssetStatusHistoryEntity> AssetStatuses { get; set; }
            = new List<AssetStatusHistoryEntity>();
    }
}
