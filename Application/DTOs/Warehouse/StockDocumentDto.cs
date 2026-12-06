using Core.Entities;
using Core.Enums;

namespace Application.DTOs.Warehouse
{
    public class StockDocumentDto : BaseDto
    {
        public StockDocumentType Type { get; set; }
        public string? TypeName { get; set; }

        public int Code { get; set; }
        public DateTime Date { get; set; }

        public int WarehouseId { get; set; }
        public string? WarehouseName { get; set; }

        public DocumentStatus Status { get; set; }
        public string? StatusName { get; set; }

        public int? WorkOrderId { get; set; }
        public string? WorkOrderNumber { get; set; }

        public int? CostCenterId { get; set; }
        public string? CostCenterName { get; set; }

        public decimal TotalAmount { get; set; }
        public string CurrencyCode { get; set; } = "IRR";

        public bool IsPosted { get; set; }
        public DateTime? PostedDate { get; set; }

        public string? Notes { get; set; }
        public string? RejectionReason { get; set; }

        public int ProcessedById { get; set; }
        public string? ProcessedByName { get; set; }

        public int? ApprovedById { get; set; }
        public string? ApprovedByName { get; set; }
        public DateTime? ApprovedDate { get; set; }

        public List<StockDocumentItemDto> Items { get; set; } = new();
    }

    public class StockDocumentListDto : BaseDto
    {
        public StockDocumentType Type { get; set; }
        public string? TypeName { get; set; }
        public int Code { get; set; }
        public DateTime Date { get; set; }
        public string? WarehouseName { get; set; }
        public DocumentStatus Status { get; set; }
        public string? StatusName { get; set; }
        public decimal TotalAmount { get; set; }
        public bool IsPosted { get; set; }
        public string? WorkOrderNumber { get; set; }
    }

    public class StockDocumentCreateDto
    {
        public StockDocumentType Type { get; set; }
        public DateTime Date { get; set; } = DateTime.UtcNow;
        public int WarehouseId { get; set; }

        public int? WorkOrderId { get; set; }
        public int? WorkOrderTaskId { get; set; }
        public int? CostCenterId { get; set; }

        public string? Notes { get; set; }
        public string? Purpose { get; set; }

        public List<StockDocumentItemCreateDto> Items { get; set; } = new();
    }

    public class StockDocumentItemDto : BaseDto
    {
        public int StockDocumentId { get; set; }
        public int LineNumber { get; set; }

        public int CatalogId { get; set; }
        public string? CatalogCode { get; set; }
        public string? CatalogTitle { get; set; }

        public decimal Quantity { get; set; }
        public decimal UnitCost { get; set; }
        public decimal LineTotal { get; set; }
        public string? UnitOfMeasure { get; set; }

        public int? FromLocationId { get; set; }
        public string? FromLocationName { get; set; }
        public int? ToLocationId { get; set; }
        public string? ToLocationName { get; set; }

        public string? BatchNumber { get; set; }
        public string? LotNumber { get; set; }
        public string? SerialNumbers { get; set; }
        public DateTime? ExpiryDate { get; set; }

        public decimal? OrderedQuantity { get; set; }
        public decimal? AcceptedQuantity { get; set; }
        public decimal? RejectedQuantity { get; set; }
        public string? QualityRemarks { get; set; }
        public string? Notes { get; set; }
    }

    public class StockDocumentItemCreateDto
    {
        public int CatalogId { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitCost { get; set; }
        public string? UnitOfMeasure { get; set; }

        public int? FromLocationId { get; set; }
        public int? ToLocationId { get; set; }

        public string? BatchNumber { get; set; }
        public string? LotNumber { get; set; }
        public string? SerialNumbers { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public string? Notes { get; set; }
    }
}

