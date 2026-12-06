using Core.Entities;
using Core.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs.Requisition
{
    public class MaterialRequisitionDto : BaseDto
    {
        public string RequisitionNumber { get; set; } = string.Empty;
        public DateTime RequisitionDate { get; set; }

        public int RequesterId { get; set; }
        public string? RequesterName { get; set; }

        public int OwnerOrgUnitId { get; set; }
        public string? OwnerOrgUnitName { get; set; }

        public int? CostCenterId { get; set; }
        public string? CostCenterName { get; set; }

        public RequisitionStatus Status { get; set; }
        public string? StatusName { get; set; }

        public RequisitionPriority Priority { get; set; }
        public string? PriorityName { get; set; }

        public int? WarehouseId { get; set; }
        public string? WarehouseName { get; set; }

        public DateTime? RequiredDate { get; set; }
        public string? DeliveryAddress { get; set; }
        public string? Notes { get; set; }

        public int? ApprovedById { get; set; }
        public string? ApprovedByName { get; set; }
        public DateTime? ApprovedDate { get; set; }

        public List<MaterialRequisitionItemDto> Items { get; set; } = new();
    }

    public class MaterialRequisitionListDto : BaseDto
    {
        public string RequisitionNumber { get; set; } = string.Empty;
        public DateTime RequisitionDate { get; set; }
        public string? RequesterName { get; set; }
        public RequisitionStatus Status { get; set; }
        public string? StatusName { get; set; }
        public RequisitionPriority Priority { get; set; }
        public string? PriorityName { get; set; }
        public string? WarehouseName { get; set; }
        public DateTime? RequiredDate { get; set; }
    }

    public class MaterialRequisitionCreateDto
    {
        public int OwnerOrgUnitId { get; set; }
        public int? CostCenterId { get; set; }
        public RequisitionPriority Priority { get; set; } = RequisitionPriority.Low;
        public int? WarehouseId { get; set; }
        public DateTime? RequiredDate { get; set; }
        public string? DeliveryAddress { get; set; }
        public string? Notes { get; set; }

        public List<MaterialRequisitionItemCreateDto> Items { get; set; } = new();
    }

    public class MaterialRequisitionItemDto : BaseDto
    {
        public int MaterialRequisitionId { get; set; }
        public int CatalogId { get; set; }
        public string? CatalogCode { get; set; }
        public string? CatalogTitle { get; set; }

        public decimal QuantityRequested { get; set; }
        public decimal QuantityApproved { get; set; }
        public decimal QuantityIssued { get; set; }
        public string? UnitOfMeasure { get; set; }
        public string? Remarks { get; set; }
    }

    public class MaterialRequisitionItemCreateDto
    {
        public int CatalogId { get; set; }
        public decimal QuantityRequested { get; set; }
        public string? UnitOfMeasure { get; set; }
        public string? Remarks { get; set; }
    }

}
