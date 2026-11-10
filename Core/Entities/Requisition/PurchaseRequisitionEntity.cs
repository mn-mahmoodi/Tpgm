
using Core.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Entities
{
    /// <summary>
    /// درخواست خرید (برای شارژ انبار یا تأمین درخواست کالا)
    /// </summary>
    public class PurchaseRequisitionEntity : BaseEntity, IOwnedByUnit
    {
        public string PurchaseRequisitionNumber { get; set; } = string.Empty;
        public DateTime RequisitionDate { get; set; } = DateTime.UtcNow;

        public int RequesterId { get; set; }

        // ===== مالکیت (IOwnedByUnit) =====
        /// <summary>واحد مالک سند؛ پیش‌فرض: واحد اصلی کاربر ثبت‌کننده. دید سند از همین واحد می‌آید.</summary>
        public int? OwnerOrgUnitId { get; set; }
        public PurchaseRequisitionStatus Status { get; set; } = PurchaseRequisitionStatus.Draft;   // ⭐ enum (PurchaseRequisitionStatus) — smallint؛ جایگزین StatusId + navigation
        public RequisitionPriority Priority { get; set; } = RequisitionPriority.Low;   // ⭐ enum (RequisitionPriority) — smallint؛ جایگزین PriorityId + navigation

        public PurchaseRequisitionPurpose Purpose { get; set; } = PurchaseRequisitionPurpose.Restock;   // ⭐ enum (PurchaseRequisitionPurpose) — smallint؛ جایگزین PurposeId + navigation
        public int? WarehouseId { get; set; }        // برای شارژ انبار

        public string? Justification { get; set; }
        public DateTime? RequiredDate { get; set; }

        public int? ApprovedById { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public string? Notes { get; set; }

        public int? ReceivedDocumentId { get; set; } // رسید انبار پس از خرید

        public virtual UserEntity Requester { get; set; } = null!;
        public virtual OrganizationUnitEntity? OwnerOrgUnit { get; set; }
        public virtual UserEntity? ApprovedBy { get; set; }
        public virtual WarehouseEntity? Warehouse { get; set; }
        public virtual StockDocumentEntity? ReceivedDocument { get; set; }

        public virtual ICollection<PurchaseRequisitionItemEntity> Items { get; set; } = new List<PurchaseRequisitionItemEntity>();
        public virtual ICollection<PurchaseRequisitionMaterialRequisitionEntity> MaterialRequisitionLinks { get; set; } = new List<PurchaseRequisitionMaterialRequisitionEntity>();
    }

    /// <summary>وضعیت درخواست خرید. مقدارها = Code رکوردهای SystemEnums (ریشهٔ «PurchaseRequisitionStatus»)؛ در دیتابیس به‌صورت smallint ذخیره می‌شود.</summary>
    [SystemEnumFamily("PurchaseRequisitionStatus", Title = "وضعیت درخواست خرید", Description = "پیش‌نویس، تأیید، خریداری‌شده، لغو")]
    public enum PurchaseRequisitionStatus : short
    {
        [EnumMeta("پیش‌نویس", Description = "در حال تکمیل")]
        Draft = 400,
        [EnumMeta("تأیید", Description = "تأیید برای خرید")]
        Approved = 401,
        [EnumMeta("خریداری‌شده", Description = "خرید انجام شده")]
        Purchased = 402,
        [EnumMeta("لغو", Description = "لغو درخواست")]
        Cancelled = 403,
    }

    /// <summary>هدف درخواست خرید. مقدارها = Code رکوردهای SystemEnums (ریشهٔ «PurchaseRequisitionPurpose»)؛ در دیتابیس به‌صورت smallint ذخیره می‌شود.</summary>
    [SystemEnumFamily("PurchaseRequisitionPurpose", Title = "هدف درخواست خرید", Description = "شارژ انبار، تأمین درخواست کالا")]
    public enum PurchaseRequisitionPurpose : short
    {
        [EnumMeta("شارژ انبار", Description = "تأمین برای ذخیره انبار")]
        Restock = 410,
        [EnumMeta("تأمین درخواست کالا", Description = "تأمین نیاز درخواست‌های کالا")]
        FulfillRequisition = 411,
    }
}
