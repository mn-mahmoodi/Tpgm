namespace Application.DTOs.Common
{
    public class LocationDto : BaseDto<int>
    {
        public string Code { get; set; } = string.Empty;

        // نام مکان
        public string Name { get; set; } = string.Empty;

        // توضیحات
        public string? Description { get; set; }

        // نوع مکان (انبار، واحد تولیدی، آزمایشگاه، ...)
        public int TypeId { get; set; }   // SystemEnumTypes.LocationType

        // ارجاع به انبار (اختیاری) – فقط در صورتی که مکان از نوع انبار باشد
        public int? WarehouseId { get; set; }

        // ساختار سلسله‌مراتبی (مکان والد)
        public int? ParentId { get; set; }


        // اطلاعات تکمیلی (مختصات، نقشه، ...)
        public string? Metadata { get; set; }

        // وضعیت
        public bool IsActive { get; set; } = true;

        // ظرفیت (در صورت نیاز)
        public decimal? Capacity { get; set; }
        public decimal? UsedCapacity { get; set; }
    }
}

