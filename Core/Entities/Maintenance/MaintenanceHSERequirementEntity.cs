

namespace Core.Entities
{
    /// <summary>
    /// قوانین نیازمندی HSE برای فعالیت‌های نگهداری
    /// </summary>
    public class MaintenanceHSERequirementEntity : BaseEntity
    {
        // اگر برای یک کالای خاص تعریف شده باشد
        public int? CatalogId { get; set; }

        // اگر برای یک دسته تعریف شده باشد
        public int? CategoryId { get; set; }

        // اگر برای یک فعالیت خاص تعریف شده باشد
        public int? MaintenanceActivityId { get; set; }

        // نوع فعالیت نگهداری (از SystemEnumTypes.MaintenanceType)
        public int MaintenanceTypeId { get; set; }

        // آیا نیاز به مجوز HSE دارد؟
        public bool RequiresHSEClearance { get; set; }

        // آیا نیاز به اطلاع‌رسانی به HSE دارد؟
        public bool HSEInformationRequired { get; set; }

        // نوع مجوز مورد نیاز (از SystemEnumTypes.HSEClearanceType)
        public int? HSEClearanceTypeId { get; set; }

        // مدت اعتبار مجوز (ساعت)
        public int? DefaultExpiryHours { get; set; }

        // شرح شرایط (اختیاری)
        public string? ConditionsDescription { get; set; }

        // اولویت قاعده (در صورت تطابق چند قاعده، اولویت بالاتر انتخاب می‌شود)
        public int Priority { get; set; }

        public bool IsActive { get; set; } = true;

        // روابط
        public virtual CatalogEntity? Catalog { get; set; }
        public virtual CatalogCategoryEntity? Category { get; set; }
        public virtual MaintenanceActivityEntity? MaintenanceActivity { get; set; }
        public virtual SystemEnumEntity MaintenanceType { get; set; } = null!;
        public virtual SystemEnumEntity? HSEClearanceType { get; set; }
    }
}