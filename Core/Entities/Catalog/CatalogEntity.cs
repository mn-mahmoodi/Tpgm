
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities
{


    /// <summary>
    /// کاتالوگ مرکزی تمام اقلام (کالا، کتاب، سند، تجهیزات)
    /// </summary>
    public class CatalogEntity : BaseEntity
    {
        // کلیدهای خارجی به SystemEnum
        public int EntryTypeId { get; set; }          // SystemEnumTypes.EntryType
        public int CirculationModeId { get; set; }    // SystemEnumTypes.CirculationMode
        public int CategoryId { get; set; }
        public int? SubCategoryId { get; set; }

        // شناسه
        public string Code { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? AlternateCodes { get; set; }

        // مشخصات عمومی
        public decimal? Weight { get; set; }
        public decimal? Volume { get; set; }
        public string? Dimensions { get; set; }
        public string? Color { get; set; }
        public string? Material { get; set; }

        // کنترل موجودی
        public bool TrackIndividualUnits { get; set; }
        public bool TrackSerialNumbers { get; set; }
        public bool TrackBatchNumbers { get; set; }
        public bool TrackExpiryDates { get; set; }

        // مدیریت انبار
        public int? PrimaryWarehouseId { get; set; }
        public int? MinStockLevel { get; set; }
        public int? MaxStockLevel { get; set; }
        public int? ReorderPoint { get; set; }
        public int? LeadTimeDays { get; set; }
        public decimal? UnitCost { get; set; }
        public decimal? RetailPrice { get; set; }

        // وضعیت
        public bool IsActive { get; set; } = true;
        public bool IsObsolete { get; set; }
        public DateTime? ObsoleteDate { get; set; }
        public string? ReplacementCode { get; set; }
        public bool IsSystemDefault { get; set; }
        // متادیتای فراتخصصی به صورت JSON
        //[Column(TypeName = "jsonb")]
        [Column(TypeName = "nvarchar(max)")]
        public string? ExtendedMetadataJson { get; set; }

        // روابط
        public virtual SystemEnumEntity EntryType { get; set; } = null!;
        public virtual SystemEnumEntity CirculationMode { get; set; } = null!;
        public virtual CatalogCategoryEntity Category { get; set; } = null!;
        public virtual CatalogCategoryEntity? SubCategory { get; set; }
        public virtual WarehouseEntity? PrimaryWarehouse { get; set; }

        public virtual ICollection<CatalogAttributeValueEntity> AttributeValues { get; set; } = new List<CatalogAttributeValueEntity>();
        public virtual ICollection<AttachmentEntity> Attachments { get; set; } = new List<AttachmentEntity>();
        public virtual ICollection<AssetEntity> Assets { get; set; } = new List<AssetEntity>();
        public virtual ICollection<InventoryBalanceEntity> InventoryBalances { get; set; } = new List<InventoryBalanceEntity>();
        public virtual ICollection<BorrowingPolicyEntity> BorrowingPolicies { get; set; } = new List<BorrowingPolicyEntity>();
        public virtual ICollection<MaintenanceChecklistAssignmentEntity> ChecklistAssignments { get; set; }
            = new List<MaintenanceChecklistAssignmentEntity>();
        public virtual ICollection<MaintenanceActivityEntity> MaintenanceActivities { get; set; } = new List<MaintenanceActivityEntity>();
    }

}