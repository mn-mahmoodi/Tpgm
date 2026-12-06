using Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs.Common
{
    public class CostCenterDto : BaseDto
    {
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }

        public CostCenterType Type { get; set; }
        public string? TypeName { get; set; }

        public int? ParentCostCenterId { get; set; }
        public string? ParentCostCenterName { get; set; }

        public int? ManagerId { get; set; }
        public string? ManagerName { get; set; }

        public int? SubStoreWarehouseId { get; set; }
        public string? SubStoreWarehouseName { get; set; }

        public bool IsActive { get; set; }
    }

    public class CostCenterListDto : BaseDto
    {
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public CostCenterType Type { get; set; }
        public string? TypeName { get; set; }
        public bool IsActive { get; set; }
    }
}
