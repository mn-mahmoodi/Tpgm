
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities
{


    /// <summary>
    /// انبار (اصلی، امانی، انبارک)
    /// </summary>
    public class WarehouseEntity : BaseEntity, IShareable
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
        /// <summary>⚠️ منسوخ‌شونده: رشتهٔ غیرقابل کوئری ("Project:123" / "Department:IT"). جایگزین: OwnerOrgUnitId</summary>
        public string? AssignedToEntity { get; set; }

        // ===== مالکیت و دید (IShareable) =====
        /// <summary>
        /// واحد مالک/نگهدارنده. برای Visibility ≠ Organization الزامی است (CK_{Table}_Visibility).
        /// برای سازمانی می‌تواند خالی (مرکزی) یا واحد مبدأ باشد.
        /// </summary>
        public int? OwnerOrgUnitId { get; set; }

        /// <summary>
        /// سازمانی (Organization) / اختصاصی واحد (Unit) / محدود (Restricted).
        /// تعریف یا تغییر به/از Organization فقط با claim «{Resource}.ManageShared».
        /// </summary>
        public VisibilityLevel Visibility { get; set; } = VisibilityLevel.Organization;

        /// <summary>آخرین تغییر سطح دید (ارتقا/تنزل) — برای حسابرسی</summary>
        public DateTime? VisibilityChangedDate { get; set; }
        public int? VisibilityChangedById { get; set; }


        public virtual SystemEnumEntity WarehouseType { get; set; } = null!;
        public virtual OrganizationUnitEntity? OwnerOrgUnit { get; set; }
        public virtual UserEntity? VisibilityChangedBy { get; set; }
        public virtual WarehouseEntity? ParentWarehouse { get; set; }
        public virtual ICollection<WarehouseEntity> ChildWarehouses { get; set; } = new List<WarehouseEntity>();
        public virtual ICollection<LocationEntity> Locations { get; set; } = new List<LocationEntity>();
        public virtual ICollection<InventoryBalanceEntity> InventoryBalances { get; set; } = new List<InventoryBalanceEntity>();
        public virtual ICollection<MemberEntity> Staff { get; set; } = new List<MemberEntity>();
    }


}