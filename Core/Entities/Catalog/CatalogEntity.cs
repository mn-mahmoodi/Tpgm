
using Core.Entities.Asset;
using Core.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities
{


    // ============================================================
    //  CatalogEntity.cs  (نسخه بهبود یافته)
    // ============================================================

    public class CatalogEntity : BaseEntity, IShareable
    {
        public CatalogType Type { get; set; } = CatalogType.Materials;
        public string Code { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;

        public int OwnerOrgUnitId { get; set; }
        public VisibilityLevel Visibility { get; set; } = VisibilityLevel.Organization;
        public DateTime? VisibilityChangedDate { get; set; }
        public int? VisibilityChangedById { get; set; }

        public CirculationMode CirculationMode { get; set; } = CirculationMode.Consumable;
        public int CategoryId { get; set; }
        public int? SubCategoryId { get; set; }

        public string? Description { get; set; }
        public string? AlternateCodes { get; set; }

        public decimal? Weight { get; set; }
        public decimal? Volume { get; set; }
        public string? Dimensions { get; set; }
        public string? Color { get; set; }
        public string? Material { get; set; }

        public bool TrackIndividualUnits { get; set; }
        public bool TrackSerialNumbers { get; set; }
        public bool TrackBatchNumbers { get; set; }
        public bool TrackExpiryDates { get; set; }

        public int? PrimaryWarehouseId { get; set; }
        public int? MinStockLevel { get; set; }
        public int? MaxStockLevel { get; set; }
        public int? ReorderPoint { get; set; }
        public int? LeadTimeDays { get; set; }
        public decimal? UnitCost { get; set; }
        public decimal? RetailPrice { get; set; }

        public bool IsActive { get; set; } = true;
        public bool IsObsolete { get; set; }
        public DateTime? ObsoleteDate { get; set; }
        public string? ReplacementCode { get; set; }
        public bool IsSystemDefault { get; set; }

        [Column(TypeName = "nvarchar(max)")]
        public string? ExtendedMetadataJson { get; set; }

        // روابط
        public virtual CatalogCategoryEntity Category { get; set; } = null!;
        public virtual CatalogCategoryEntity? SubCategory { get; set; }
        public virtual WarehouseEntity? PrimaryWarehouse { get; set; }
        public virtual OrganizationUnitEntity? OwnerOrgUnit { get; set; }
        public virtual UserEntity? VisibilityChangedBy { get; set; }

        public virtual ICollection<CatalogAttributeValueEntity> AttributeValues { get; set; } = new List<CatalogAttributeValueEntity>();
        public virtual ICollection<AssetEntity> Assets { get; set; } = new List<AssetEntity>();
        public virtual ICollection<InventoryBalanceEntity> InventoryBalances { get; set; } = new List<InventoryBalanceEntity>();
        public virtual ICollection<LoanTransactionEntity> Loans { get; set; } = new List<LoanTransactionEntity>();
    }

    [Flags]
    public enum CatalogType : short
    {
        [EnumMeta("")]
        None = 0,
        [EnumMeta("مواد")]
        Materials = 1,
        [EnumMeta("تجهیزات تولید")]
        GenerationAssets = 2,
        [EnumMeta("اموال")]
        OrganizationAssets = 4,
        [EnumMeta("ابزار")]
        Tools = 8,
        [EnumMeta("اسناد")]
        Documents = 16
    }

    public enum CirculationMode : short
    {
        [EnumMeta("مصرفی")]
        Consumable = 1010,

        [EnumMeta("برگشت‌پذیر")]
        Returnable = 1011,

        [EnumMeta("مرجع (فقط مطالعه در محل)")]
        ReferenceOnly = 1012
    }
}