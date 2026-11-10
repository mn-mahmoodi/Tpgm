using Core.Enums;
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
        public StockDocumentType DocumentType { get; set; } = StockDocumentType.Receipt;   // ⭐ enum (StockDocumentType) — smallint؛ جایگزین DocumentTypeId + navigation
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

        public DocumentStatus Status { get; set; } = DocumentStatus.Draft;   // ⭐ enum (DocumentStatus) — smallint؛ جایگزین StatusId + navigation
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
        public virtual WorkOrderEntity? WorkOrder { get; set; }
        public virtual WorkOrderTaskEntity? WorkOrderTask { get; set; }
        public virtual ICollection<StockDocumentItemEntity> Items { get; set; } = new List<StockDocumentItemEntity>();
    }

    /// <summary>نوع سند انبار. مقدارها = Code رکوردهای SystemEnums (ریشهٔ «StockDocumentType»)؛ در دیتابیس به‌صورت smallint ذخیره می‌شود.</summary>
    [SystemEnumFamily("StockDocumentType", Title = "نوع سند انبار", Description = "رسید، حواله، انتقال، تعدیل و ...")]
    public enum StockDocumentType : short
    {
        [EnumMeta("رسید", Description = "ورود کالا به انبار")]
        Receipt = 240,
        [EnumMeta("حواله", Description = "خروج کالا از انبار")]
        Issue = 241,
        [EnumMeta("انتقال", Description = "جابجایی بین انبارها")]
        Transfer = 242,
        [EnumMeta("تعدیل", Description = "اصلاح موجودی")]
        Adjustment = 243,
        [EnumMeta("موجودی اولیه", Description = "ثبت موجودی آغازین")]
        OpeningBalance = 244,
        [EnumMeta("رسید انبارک", Description = "ورود کالا به انبارک")]
        SubStoreReceipt = 245,
        [EnumMeta("حواله انبارک", Description = "خروج کالا از انبارک")]
        SubStoreIssue = 246,
        [EnumMeta("رسید امانی", Description = "ورود به انبار امانی")]
        ConsignmentReceipt = 247,
        [EnumMeta("بازگشت امانی", Description = "خروج از انبار امانی")]
        ConsignmentReturn = 248,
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
