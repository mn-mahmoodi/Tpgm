using Core.Entities;
using Core.Enums;

namespace Application.DTOs.Warehouse
{
    public class StockDocumentDto : BaseDto<int>
    {
        // Header
        public StockDocumentType DocumentType { get; set; }
        public string DocumentNumber { get; set; } = string.Empty;
        public DateTime DocumentDate { get; set; }
        public int WarehouseId { get; set; }
        
        // References
        public Guid? ReferenceId { get; set; }
        public string? ReferenceType { get; set; }
        public string? ReferenceNumber { get; set; }
        
        // Parties
        public string? FromParty { get; set; }
        public Guid? FromPartyId { get; set; }
        public string? ToParty { get; set; }
        public Guid? ToPartyId { get; set; }
        public int ProcessedById { get; set; }
        public int? ApprovedById { get; set; }
        
        // Financial
        public decimal TotalAmount { get; set; }
        public string CurrencyCode { get; set; } = "USD";
        
        // Status
        public DocumentStatus Status { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public bool IsPosted { get; set; }
        public DateTime? PostedDate { get; set; }
        
        // Fiscal
        public int? FiscalYearId { get; set; }
        
        // Supplier Info (for receipts)
        public Guid? SupplierId { get; set; }
        public string? SupplierName { get; set; }
        public string? SupplierInvoiceNumber { get; set; }
        public DateTime? SupplierInvoiceDate { get; set; }
        
        // Delivery Info
        public string? DeliveryNoteNumber { get; set; }
        public string? Carrier { get; set; }
        public string? TrackingNumber { get; set; }
        
        // Purpose
        public string? Purpose { get; set; }
        public string? Department { get; set; }
        public string? CostCenter { get; set; }
        public string? GLAccountCode { get; set; }
        
        // Notes
        public string? Notes { get; set; }
        public string? RejectionReason { get; set; }
        public string? AttachmentIds { get; set; }

        // Navigation (for response)
        public string? WarehouseName { get; set; }
        public string? FiscalYearName { get; set; }
        public string? ProcessedByName { get; set; }
        public string? ApprovedByName { get; set; }
        public List<StockDocumentItemDto>? Items { get; set; }
    }
}

