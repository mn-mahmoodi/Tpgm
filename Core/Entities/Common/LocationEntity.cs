
namespace Core.Entities
{
    /// <summary>
    /// مکان‌های فیزیکی (انبار، واحد تولیدی، اتاق، سالن و ...)
    /// </summary>
    public class LocationEntity : BaseEntity
    {
        // کد منحصربه‌فرد مکان (می‌تواند AKS باشد)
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

        // روابط
        public virtual SystemEnumEntity Type { get; set; } = null!;
        public virtual WarehouseEntity? Warehouse { get; set; }
        public virtual LocationEntity? Parent { get; set; }
        public virtual ICollection<LocationEntity> ChildLocations { get; set; } = new List<LocationEntity>();

        // مجموعه دارایی‌های مستقر در این مکان
        public virtual ICollection<AssetEntity> Assets { get; set; } = new List<AssetEntity>();

        // مجموعه موجودی‌ها (در صورت انبار بودن)
        public virtual ICollection<InventoryBalanceEntity> InventoryBalances { get; set; } = new List<InventoryBalanceEntity>();

        // مجموعه محل‌های مصرف (در صورت لزوم)
        public virtual ICollection<CostCenterEntity> CostCenters { get; set; } = new List<CostCenterEntity>();
    }
}