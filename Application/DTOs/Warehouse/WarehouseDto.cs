using Core.Entities;
using Core.Enums;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Warehouse
{
    namespace Application.DTOs.Warehouse
    {
        public class WarehouseDto : BaseDto
        {
            public string Code { get; set; } = string.Empty;
            public string Name { get; set; } = string.Empty;
            public string? Description { get; set; }

            public WarehouseType Type { get; set; }
            public string? TypeName { get; set; }

            public int? ParentWarehouseId { get; set; }
            public string? ParentWarehouseName { get; set; }

            public int OwnerOrgUnitId { get; set; }
            public string? OwnerOrgUnitName { get; set; }

            public VisibilityLevel Visibility { get; set; }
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
            public decimal AvailableCapacity => TotalCapacity - UsedCapacity;

            public bool IsActive { get; set; }
        }

        public class WarehouseListDto : BaseDto
        {
            public string Code { get; set; } = string.Empty;
            public string Name { get; set; } = string.Empty;
            public WarehouseType Type { get; set; }
            public string? TypeName { get; set; }
            public string? OwnerOrgUnitName { get; set; }
            public bool IsActive { get; set; }
            public decimal AvailableCapacity { get; set; }
        }

        public class WarehouseCreateDto
        {
            [Required, MaxLength(50)]
            public string Code { get; set; } = string.Empty;

            [Required, MaxLength(200)]
            public string Name { get; set; } = string.Empty;

            public string? Description { get; set; }
            public WarehouseType Type { get; set; } = WarehouseType.Main;
            public int? ParentWarehouseId { get; set; }
            public int OwnerOrgUnitId { get; set; }
            public VisibilityLevel Visibility { get; set; } = VisibilityLevel.Organization;

            public string? Address { get; set; }
            public string? City { get; set; }
            public string? ContactPerson { get; set; }
            public string? Phone { get; set; }
            public string? Email { get; set; }
            public decimal TotalCapacity { get; set; }
        }

        public class WarehouseUpdateDto
        {
            [Required, MaxLength(200)]
            public string Name { get; set; } = string.Empty;

            public string? Description { get; set; }
            public WarehouseType Type { get; set; }
            public int? ParentWarehouseId { get; set; }
            public VisibilityLevel Visibility { get; set; }

            public string? Address { get; set; }
            public string? City { get; set; }
            public string? ContactPerson { get; set; }
            public string? Phone { get; set; }
            public string? Email { get; set; }
            public decimal TotalCapacity { get; set; }
            public bool IsActive { get; set; }
        }
    }

}