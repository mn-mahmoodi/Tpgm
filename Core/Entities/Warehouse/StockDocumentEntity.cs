using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Entities
{
    /// <summary>
    /// سند یکپارچه انبار (رسید، حواله، انتقال، تعدیل، رسید/حواله انبارک)
    /// </summary>
    public class StockDocumentEntity : BaseEntity, IOwnedByUnit
    {
        public int DocumentTypeId { get; set; }    // SystemEnumTypes.StockDocumentType
        public string DocumentNumber { get; set; } = string.Empty;
        public DateTime DocumentDate { get; set; } = DateTime.UtcNow;
        public int WarehouseId { get; set; }

        // ارجاع به سند مبدأ
        public string? ReferenceId { get; set; }
        public string? ReferenceType { get; set; }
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

        public int StatusId { get; set; }          // SystemEnumTypes.DocumentStatus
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
        /// <summary>⚠️ منسوخ‌شونده (رشتهٔ آزاد). جایگزین: OwnerOrgUnitId</summary>
        public string? Department { get; set; }
        public string? GLAccountCode { get; set; }

        public string? Notes { get; set; }
        public string? RejectionReason { get; set; }
        public string? AttachmentIds { get; set; }
        public int? CostCenterId { get; set; }

        // ===== مالکیت (IOwnedByUnit) =====
        /// <summary>واحد مالک سند؛ پیش‌فرض: واحد اصلی کاربر ثبت‌کننده. دید سند از همین واحد می‌آید.</summary>
        public int? OwnerOrgUnitId { get; set; }
        public virtual CostCenterEntity? CostCenter { get; set; }
        public virtual OrganizationUnitEntity? OwnerOrgUnit { get; set; }
        public virtual WarehouseEntity Warehouse { get; set; } = null!;
        public virtual FiscalYearEntity? FiscalYear { get; set; }
        public virtual SystemEnumEntity DocumentType { get; set; } = null!;
        public virtual SystemEnumEntity Status { get; set; } = null!;
        public virtual WorkOrderEntity? WorkOrder { get; set; }
        public virtual WorkOrderTaskEntity? WorkOrderTask { get; set; }
        public virtual ICollection<StockDocumentItemEntity> Items { get; set; } = new List<StockDocumentItemEntity>();
    }
}
