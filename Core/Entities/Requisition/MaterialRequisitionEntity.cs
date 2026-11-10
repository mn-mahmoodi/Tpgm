

using Core.Enums;

namespace Core.Entities
{
    /// <summary>
    /// درخواست کالا از انبار
    /// </summary>
    public class MaterialRequisitionEntity : BaseEntity, IOwnedByUnit
    {
        public string RequisitionNumber { get; set; } = string.Empty;
        public DateTime RequisitionDate { get; set; } = DateTime.UtcNow;

        public int RequesterId { get; set; }
        /// <summary>⚠️ منسوخ‌شونده (بدون FK بود). جایگزین: OwnerOrgUnitId — پس از backfill حذف شود.</summary>
        public int? DepartmentId { get; set; }

        // ===== مالکیت (IOwnedByUnit) =====
        /// <summary>واحد مالک سند؛ پیش‌فرض: واحد اصلی کاربر ثبت‌کننده. دید سند از همین واحد می‌آید.</summary>
        public int? OwnerOrgUnitId { get; set; }
        public int? CostCenterId { get; set; }
        public RequisitionStatus Status { get; set; } = RequisitionStatus.Draft;   // ⭐ enum (RequisitionStatus) — smallint؛ جایگزین StatusId + navigation
        public RequisitionPriority Priority { get; set; } = RequisitionPriority.Low;   // ⭐ enum (RequisitionPriority) — smallint؛ جایگزین PriorityId + navigation
        public int? WarehouseId { get; set; }

        public string? DeliveryAddress { get; set; }
        public DateTime? RequiredDate { get; set; }
        public string? Notes { get; set; }

        public int? ApprovedById { get; set; }
        public DateTime? ApprovedDate { get; set; }

        public virtual UserEntity Requester { get; set; } = null!;
        public virtual OrganizationUnitEntity? OwnerOrgUnit { get; set; }
        public virtual UserEntity? ApprovedBy { get; set; }
        public virtual WarehouseEntity? Warehouse { get; set; }
        public virtual CostCenterEntity? CostCenter { get; set; }
        public virtual ICollection<MaterialRequisitionItemEntity> Items { get; set; } = new List<MaterialRequisitionItemEntity>();
        public virtual ICollection<StockDocumentEntity> IssuedDocuments { get; set; } = new List<StockDocumentEntity>();

        // رابطه چندبه‌چند با PurchaseRequisition
        public virtual ICollection<PurchaseRequisitionMaterialRequisitionEntity> PurchaseRequisitionLinks { get; set; } = new List<PurchaseRequisitionMaterialRequisitionEntity>();
    }

    /// <summary>وضعیت درخواست کالا. مقدارها = Code رکوردهای SystemEnums (ریشهٔ «RequisitionStatus»)؛ در دیتابیس به‌صورت smallint ذخیره می‌شود.</summary>
    [SystemEnumFamily("RequisitionStatus", Title = "وضعیت درخواست کالا", Description = "پیش‌نویس، تأیید، تخصیص، صادرشده، لغو")]
    public enum RequisitionStatus : short
    {
        [EnumMeta("پیش‌نویس", Description = "در حال تکمیل")]
        Draft = 380,
        [EnumMeta("تأیید", Description = "تأیید اولیه")]
        Approved = 381,
        [EnumMeta("تخصیص‌یافته", Description = "موجودی تخصیص داده شده")]
        Allocated = 382,
        [EnumMeta("صادرشده", Description = "کالا تحویل داده شده")]
        Issued = 383,
        [EnumMeta("لغو", Description = "لغو درخواست")]
        Cancelled = 384,
    }

}