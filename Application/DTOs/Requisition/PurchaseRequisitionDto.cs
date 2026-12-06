using Core.Entities;
using Core.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs.Requisition
{
    public class PurchaseRequisitionDto : BaseDto
    {
        public string PurchaseRequisitionNumber { get; set; } = string.Empty;
        public DateTime RequisitionDate { get; set; }

        public int RequesterId { get; set; }
        public string? RequesterName { get; set; }

        public int OwnerOrgUnitId { get; set; }
        public string? OwnerOrgUnitName { get; set; }

        public PurchaseRequisitionStatus Status { get; set; }
        public string? StatusName { get; set; }

        public RequisitionPriority Priority { get; set; }
        public string? PriorityName { get; set; }

        public PurchaseRequisitionPurpose Purpose { get; set; }
        public string? PurposeName { get; set; }

        public int? WarehouseId { get; set; }
        public string? WarehouseName { get; set; }

        public string? Justification { get; set; }
        public DateTime? RequiredDate { get; set; }
        public string? Notes { get; set; }

        public int? ApprovedById { get; set; }
        public string? ApprovedByName { get; set; }
        public DateTime? ApprovedDate { get; set; }

        public List<PurchaseRequisitionItemDto> Items { get; set; } = new();
    }

    public class PurchaseRequisitionListDto : BaseDto
    {
        public string PurchaseRequisitionNumber { get; set; } = string.Empty;
        public DateTime RequisitionDate { get; set; }
        public string? RequesterName { get; set; }
        public PurchaseRequisitionStatus Status { get; set; }
        public string? StatusName { get; set; }
        public RequisitionPriority Priority { get; set; }
        public string? PriorityName { get; set; }
        public string? PurposeName { get; set; }
    }

    public class PurchaseRequisitionCreateDto
    {
        public int OwnerOrgUnitId { get; set; }
        public PurchaseRequisitionPurpose Purpose { get; set; } = PurchaseRequisitionPurpose.Restock;
        public RequisitionPriority Priority { get; set; } = RequisitionPriority.Low;
        public int? WarehouseId { get; set; }
        public string? Justification { get; set; }
        public DateTime? RequiredDate { get; set; }
        public string? Notes { get; set; }

        public List<PurchaseRequisitionItemCreateDto> Items { get; set; } = new();
    }

    public class PurchaseRequisitionItemDto : BaseDto
    {
        public int PurchaseRequisitionId { get; set; }
        public int CatalogId { get; set; }
        public string? CatalogCode { get; set; }
        public string? CatalogTitle { get; set; }

        public decimal Quantity { get; set; }
        public decimal EstimatedUnitCost { get; set; }
        public decimal EstimatedTotal => Quantity * EstimatedUnitCost;
        public string? UnitOfMeasure { get; set; }
        public string? Remarks { get; set; }
    }

    public class PurchaseRequisitionItemCreateDto
    {
        public int CatalogId { get; set; }
        public decimal Quantity { get; set; }
        public decimal EstimatedUnitCost { get; set; }
        public string? UnitOfMeasure { get; set; }
        public string? Remarks { get; set; }
    }
}
