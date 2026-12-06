using Core.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Core.Entities
{
    public class StockDocumentEntity : BaseEntity
    {
        public StockDocumentType Type { get; set; } = StockDocumentType.Receipt;
        public int Code { get; set; }
        public DateTime Date { get; set; } = DateTime.UtcNow;
        public int WarehouseId { get; set; }

        public int? ReferenceType { get; set; }
        public int? ReferenceId { get; set; }
        public string? ReferenceNumber { get; set; }

        public string? FromParty { get; set; }
        public string? FromPartyId { get; set; }
        public string? ToParty { get; set; }
        public string? ToPartyId { get; set; }

        public int ProcessedById { get; set; }
        public int? ApprovedById { get; set; }

        public decimal TotalAmount { get; set; }
        public string CurrencyCode { get; set; } = "IRR";

        public DocumentStatus Status { get; set; } = DocumentStatus.Draft;
        public DateTime? ApprovedDate { get; set; }
        public bool IsPosted { get; set; } = false;
        public DateTime? PostedDate { get; set; }

        public int? FiscalYearId { get; set; }

        // اتصال به نگهداری
        public int? WorkOrderId { get; set; }
        public int? WorkOrderTaskId { get; set; }

        public string? SupplierId { get; set; }
        public string? SupplierName { get; set; }
        public string? SupplierInvoiceNumber { get; set; }
        public DateTime? SupplierInvoiceDate { get; set; }

        public string? DeliveryNoteNumber { get; set; }
        public string? Carrier { get; set; }
        public string? TrackingNumber { get; set; }

        public string? Purpose { get; set; }
        public string? GLAccountCode { get; set; }
        public string? Notes { get; set; }
        public string? RejectionReason { get; set; }
        public string? AttachmentIds { get; set; }

        public int? CostCenterId { get; set; }

        // روابط
        public virtual CostCenterEntity? CostCenter { get; set; }
        public virtual WarehouseEntity Warehouse { get; set; } = null!;
        public virtual FiscalYearEntity? FiscalYear { get; set; }
        public virtual WorkOrderEntity? WorkOrder { get; set; }
        public virtual WorkOrderTaskEntity? WorkOrderTask { get; set; }
        public virtual ICollection<StockDocumentItemEntity> Items { get; set; } = new List<StockDocumentItemEntity>();
    }

    public class StockDocumentItemEntity : BaseEntity
    {
        public int StockDocumentId { get; set; }
        public int LineNumber { get; set; }
        public int CatalogId { get; set; }

        public decimal Quantity { get; set; }                     // مثبت = رسید، منفی = حواله
        public decimal UnitCost { get; set; }
        public string? UnitOfMeasure { get; set; }

        public int? FromLocationId { get; set; }
        public int? ToLocationId { get; set; }
        public int? FromWarehouseId { get; set; }
        public int? ToWarehouseId { get; set; }

        public string? BatchNumber { get; set; }
        public string? LotNumber { get; set; }
        public string? SerialNumbers { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public DateTime? ManufactureDate { get; set; }

        public int? InventoryBalanceId { get; set; }

        public decimal? OrderedQuantity { get; set; }
        public decimal? AcceptedQuantity { get; set; }
        public decimal? RejectedQuantity { get; set; }
        public string? QualityRemarks { get; set; }

        public string? Notes { get; set; }

        [NotMapped]
        public decimal LineTotal => Math.Abs(Quantity) * UnitCost;

        public virtual StockDocumentEntity StockDocument { get; set; } = null!;
        public virtual CatalogEntity Catalog { get; set; } = null!;
        public virtual InventoryBalanceEntity? InventoryBalance { get; set; }
        public virtual LocationEntity? FromLocation { get; set; }
        public virtual LocationEntity? ToLocation { get; set; }
        public virtual WarehouseEntity? FromWarehouse { get; set; }
        public virtual WarehouseEntity? ToWarehouse { get; set; }
    }

    public enum StockDocumentType : short
    {
        [EnumMeta("موجودی اولیه")]
        OpeningBalance = 1140,

        [EnumMeta("رسید")]
        Receipt = 1141,

        [EnumMeta("حواله")]
        Issue = 1142,

        [EnumMeta("رسید انتقال")]
        TransferReceipt = 1143,

        [EnumMeta("حواله انتقال")]
        TransferIssue = 1144,

        [EnumMeta("برگشت از مصرف")]
        ConsumeReturn = 1145,

        [EnumMeta("برگشت از خرید")]
        PurchaseReturn = 1146,

        [EnumMeta("رسید اضافات")]
        AdditionReceipt = 1147,

        [EnumMeta("حواله کسورات")]
        ReductionIssue = 1148,

        [EnumMeta("تعدیل")]
        Adjustment = 1149
    }

    public enum DocumentStatus : short
    {
        [EnumMeta("پیش‌نویس")]
        Draft = 230,

        [EnumMeta("تأییدشده")]
        Approved = 231,

        [EnumMeta("ردشده")]
        Rejected = 232,

        [EnumMeta("بسته‌شده")]
        Closed = 233
    }
}
