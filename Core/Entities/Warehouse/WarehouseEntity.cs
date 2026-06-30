
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities
{


    /// <summary>
    /// انبار (اصلی، امانی، انبارک)
    /// </summary>
    public class WarehouseEntity : BaseEntity
    {
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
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

        public int WarehouseTypeId { get; set; }   // Main, Consignment, SubStore
        public int? ParentWarehouseId { get; set; } // برای انبارک
        public string? AssignedToEntity { get; set; } // "Project:123" یا "Department:IT"

        public virtual SystemEnumEntity WarehouseType { get; set; } = null!;
        public virtual WarehouseEntity? ParentWarehouse { get; set; }
        public virtual ICollection<WarehouseEntity> ChildWarehouses { get; set; } = new List<WarehouseEntity>();
        public virtual ICollection<LocationEntity> Locations { get; set; } = new List<LocationEntity>();
        public virtual ICollection<InventoryBalanceEntity> InventoryBalances { get; set; } = new List<InventoryBalanceEntity>();
        public virtual ICollection<MemberEntity> Staff { get; set; } = new List<MemberEntity>();
    }


}