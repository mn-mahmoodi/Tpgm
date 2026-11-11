using Core.Entities;
using Core.Enums;

namespace Application.DTOs.Warehouse
{
    public class WarehouseDto : BaseDto<int>
    {
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }

        // ⭐ enum (WarehouseTypeId حذف شد)
        public WarehouseType WarehouseType { get; set; }
        public string? WarehouseTypeName { get; set; }

        public VisibilityLevel Visibility { get; set; } = VisibilityLevel.Organization;
        public string? VisibilityName { get; set; }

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
        public decimal AvailableCapacity { get; set; }
        public bool IsActive { get; set; }
    }

}