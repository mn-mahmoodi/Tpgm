
using Core.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities
{

    public class WarehouseEntity : BaseEntity, IShareable
    {
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;

        public WarehouseType Type { get; set; } = WarehouseType.Main;
        public int? ParentWarehouseId { get; set; }                 // برای انبارک

        // مالکیت و دید
        public int OwnerOrgUnitId { get; set; }
        public VisibilityLevel Visibility { get; set; } = VisibilityLevel.Organization;
        public DateTime? VisibilityChangedDate { get; set; }
        public int? VisibilityChangedById { get; set; }

        public string? Description { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? ZipCode { get; set; }
        public string? Country { get; set; }
        public string? ContactPerson { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }

        public decimal TotalCapacity { get; set; }
        public decimal UsedCapacity { get; set; }

        public bool IsActive { get; set; } = true;

        // روابط
        public virtual OrganizationUnitEntity? OwnerOrgUnit { get; set; }
        public virtual UserEntity? VisibilityChangedBy { get; set; }
        public virtual WarehouseEntity? ParentWarehouse { get; set; }
        public virtual ICollection<WarehouseEntity> ChildWarehouses { get; set; } = new List<WarehouseEntity>();
        public virtual ICollection<LocationEntity> Locations { get; set; } = new List<LocationEntity>();
        public virtual ICollection<InventoryBalanceEntity> InventoryBalances { get; set; } = new List<InventoryBalanceEntity>();
    }

    public enum WarehouseType : short
    {
        [EnumMeta("اصلی")]
        Main = 1150,

        [EnumMeta("امانی")]
        Consignment = 1151,

        [EnumMeta("انبارک")]
        SubStore = 1152
    }


}