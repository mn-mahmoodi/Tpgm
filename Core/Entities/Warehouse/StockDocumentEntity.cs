using Core.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Entities
{
    /// <summary>
    /// سند یکپارچه انبار (رسید، حواله، انتقال، تعدیل، رسید/حواله انبارک)
    /// </summary>
    public class StockDocumentEntity : BaseEntity
    {
        public StockDocumentType Type { get; set; } = StockDocumentType.Receipt; 
        public int Code { get; set; } 
        public DateTime Date { get; set; } = DateTime.UtcNow;
        public int WarehouseId { get; set; }

        // ارجاع به سند مبدأ
        public int? ReferenceType { get; set; }
        public int? ReferenceId { get; set; }
        public string? ReferenceNumber { get; set; }

        // طرفین
        public string? FromParty { get; set; }
        public string? FromPartyId { get; set; }
        public string? ToParty { get; set; }
        public string? ToPartyId { get; set; }

        public int ProcessedById { get; set; }
        public int? ApprovedById { get; set; }

        public decimal TotalAmount { get; set; }
        public string CurrencyCode { get; set; } = "USD";

        public DocumentStatus Status { get; set; } = DocumentStatus.Draft;   
        public DateTime? ApprovedDate { get; set; }
        public bool IsPosted { get; set; } = false;
        public DateTime? PostedDate { get; set; }

        public int? FiscalYearId { get; set; }

        // مصرف انبارک
        public int? WorkOrderId { get; set; }
        public int? WorkOrderTaskId { get; set; }

        // تأمین‌کننده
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

        public virtual CostCenterEntity? CostCenter { get; set; }
        public virtual WarehouseEntity Warehouse { get; set; } = null!;
        public virtual FiscalYearEntity? FiscalYear { get; set; }
        public virtual WorkOrderEntity? WorkOrder { get; set; }
        public virtual WorkOrderTaskEntity? WorkOrderTask { get; set; }
        public virtual ICollection<StockDocumentItemEntity> Items { get; set; } = new List<StockDocumentItemEntity>();
    }

    /// <summary>نوع سند انبار. مقدارها = Code رکوردهای SystemEnums (ریشهٔ «StockDocumentType»)؛ در دیتابیس به‌صورت smallint ذخیره می‌شود.</summary>
    [SystemEnumFamily("StockDocumentType", Title = "نوع سند انبار", Description = "رسید، حواله، انتقال، تعدیل و ...")]
    public enum StockDocumentType : short
    {
        [EnumMeta("موجودی اولیه", Description = "ثبت موجودی آغازین")]
        OpeningBalance = 1140,
        [EnumMeta("رسید", Description = "ورود کالا به انبار")]
        Receipt = 1141,
        [EnumMeta("حواله", Description = "خروج کالا از انبار")]
        Issue = 1142,
        [EnumMeta("رسید انتقال", Description = "جابجایی بین انبارها")]
        TransferReceipt = 1143,
        [EnumMeta("حواله انتقال", Description = "جابجایی بین انبارها")]
        TransferIssue = 1144,
        [EnumMeta("برگشت از مصرف", Description = "برگشت از مصرف")]
        ConsumeReturn = 1145,
        [EnumMeta("برگشت از خرید", Description = "برگشت از خرید")]
        PurchaseReturn = 1146,
        [EnumMeta("رسید اضافات", Description = "اصلاح موجودی")]
        AdditionReceipt = 1147,
        [EnumMeta("حواله کسورات", Description = "اصلاح موجودی")]
        ReductionIssue = 1148,
        [EnumMeta("تعدیل", Description = "اصلاح موجودی")]
        Adjustment = 1149,
    }

    /// <summary>وضعیت سند. مقدارها = Code رکوردهای SystemEnums (ریشهٔ «DocumentStatus»)؛ در دیتابیس به‌صورت smallint ذخیره می‌شود.</summary>
    [SystemEnumFamily("DocumentStatus", Title = "وضعیت سند", Description = "پیش‌نویس، تأیید، رد و ...")]
    public enum DocumentStatus : short
    {
        [EnumMeta("پیش‌نویس", Description = "در حال ویرایش")]
        Draft = 230,
        [EnumMeta("تأییدشده", Description = "تأیید نهایی")]
        Approved = 231,
        [EnumMeta("ردشده", Description = "رد شده")]
        Rejected = 232,
        [EnumMeta("بسته‌شده", Description = "بسته شده")]
        Closed = 233,
    }

}
