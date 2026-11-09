/*
 بله با پیشنهاد دوم یعنی `smallint` + ستون محاسباتی/ویو موافقم. آخرین انتیتی های موجود در پروژه پس از اصلاحات پیشنهاد شده پیوست شده اند. پیشنهاد می کنم enum های مختص هر انتیتی را در کنار همان انتیتی تعریف کن و انتیتی ها مشترک را در بخش Enums.cs تعریف کن.
همچنین سایر اصلاحات مورد نیاز در برنامه و helperهای لازم برای کار کردن با آنها را ارایه بده. 
 */

// ============================================================
//  فایل سرجمع انتیتی‌های پروژه (AllEntities.cs)
//  این فایل به صورت خودکار توسط EntityMerger تولید شده است.
//  تاریخ تولید: 2026-11-09 17:16:56
//  تعداد فایل‌های ورودی: 71
// ============================================================

// ===== usingهای مشترک =====
using Core.Attributes;
using Core.Entities.ActivityReport;
using Core.Entities.Asset;
using Core.Entities.Maintenance;
using Core.Enums;
using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System;

// ============================================================
//  Namespace: Core.Entities
//  تعداد بلاک‌ها: 61
// ============================================================
namespace Core.Entities
{
    // ------------------------------------------------------------
    //  منبع: AssetAttributeEntity.cs
    // ------------------------------------------------------------
    public class AssetAttributeEntity : BaseEntity
        {
            /// <summary>
            /// دارایی مرتبط
            /// </summary>
            public int AssetId { get; set; }
    
            /// <summary>
            /// نوع ویژگی (SystemEnumTypes.AssetAttributeType)
            /// مثلاً: EquipmentGroup ، UnitArea ، Criticality
            /// </summary>
            public int AttributeTypeId { get; set; }
    
            /// <summary>
            /// مقدار ویژگی (یکی از مقادیر زیرمجموعه نوع ویژگی)
            /// مثلاً: Boiler ، Turbine ، Unit1 ، Critical
            /// </summary>
            public int AttributeValueId { get; set; }
    
            /// <summary>
            /// توضیحات تکمیلی (اختیاری)
            /// </summary>
            public string? Remarks { get; set; }
    
            public bool IsActive { get; set; } = true;
            public int DisplayOrder { get; set; }
    
            // ===== روابط =====
            public virtual AssetEntity Asset { get; set; } = null!;
            public virtual SystemEnumEntity AttributeType { get; set; } = null!;
            public virtual SystemEnumEntity AttributeValue { get; set; } = null!;
        }

    // ------------------------------------------------------------
    //  منبع: AssetEntity.cs
    // ------------------------------------------------------------
    public class AssetEntity : BaseEntity, IShareable
        {
            // ===== شناسایی =====
            public int CatalogId { get; set; }
    
            /// <summary>شناسه سیستمی/حسابداری — unique.</summary>
            [Required, MaxLength(50)]
            public string AssetNumber { get; set; } = string.Empty;
    
            /// <summary>شناسه عملیاتی/مهندسی (ISA-5.1) — مثل P-101A. unique (با filter).</summary>
            [MaxLength(50)]
            public string? TagNumber { get; set; }
    
            [Required, MaxLength(200)]
            public string Title { get; set; } = string.Empty;
    
            [MaxLength(100)]
            public string? SerialNumber { get; set; }
    
            [MaxLength(100)]
            public string? LocationBasedCode { get; set; }
    
            [MaxLength(100)]
            public string? Barcode { get; set; }
    
            [MaxLength(100)]
            public string? RFID { get; set; }
    
            [MaxLength(200)]
            public string? QRCode { get; set; }
    
            // ===== سلسله‌مراتب =====
            /// <summary>والد در سلسله‌مراتب تجهیزات (تک‌والدی).</summary>
            public int? ParentAssetId { get; set; }
    
            // ===== موقعیت و متصدی =====
            public int? LocationId { get; set; }
            public int? CurrentHolderId { get; set; }
    
            // ===== طبقه‌بندی =====
            /// <summary>بحرانیت بر اساس FMEA/RCM (SystemEnumTypes.MaintenanceCriticality).</summary>
            public int? CriticalityId { get; set; }
    
            public bool IsSafetyCritical { get; set; }
    
            // ===== وضعیت و شرایط =====
            public int StatusId { get; set; }             // SystemEnumTypes.AssetStatus
            public int? ConditionId { get; set; }          // SystemEnumTypes.Condition
    
            /// <summary>وضعیت چرخه عمر (SystemEnumTypes.LifecycleState: Planned/Installed/Idle/Retired/Disposed).</summary>
            public int? LifecycleStateId { get; set; }
    
            // ===== خرید و تأمین =====
            [MaxLength(200)]
            public string? Supplier { get; set; }          // در فاز بعد به SupplierId تبدیل می‌شود
    
            [MaxLength(100)]
            public string? PurchaseOrderNumber { get; set; }
    
            public decimal? PurchasePrice { get; set; }
            public DateTime? PurchaseDate { get; set; }
            public DateTime? InstallationDate { get; set; }
    
            /// <summary>راه‌اندازی — جدا از Purchase/Installation.</summary>
            public DateTime? CommissioningDate { get; set; }
    
            /// <summary>خارج از سرویس.</summary>
            public DateTime? DecommissionDate { get; set; }
    
            /// <summary>اسقاط.</summary>
            public DateTime? DisposalDate { get; set; }
    
            public DateTime? WarrantyStartDate { get; set; }
            public DateTime? WarrantyEndDate { get; set; }
    
            // ===== شناسنامهٔ تجهیزات =====
            /// <summary>مشخصات فنی (JSON).</summary>
            public string? TechnicalSpecs { get; set; }
    
            [MaxLength(200)]
            public string? Manufacturer { get; set; }
    
            [MaxLength(200)]
            public string? Model { get; set; }
    
            public string? Description { get; set; }
    
            // ===== کالیبراسیون =====
            public bool IsCalibrationRequired { get; set; }
            public int? CalibrationIntervalDays { get; set; }
    
            // ===== نشانهٔ دادهٔ پیش‌فرض سیستم =====
            public bool IsSystemDefault { get; set; }
    
            // ===== مالکیت و دید (IShareable) =====
            public int? OwnerOrgUnitId { get; set; }
            public AssetOrigin Origin { get; set; } = AssetOrigin.Unknown;
            public VisibilityLevel Visibility { get; set; } = VisibilityLevel.Organization;
            public DateTime? VisibilityChangedDate { get; set; }
            public int? VisibilityChangedById { get; set; }
    
            // ===== Denormalized KPI (توسط AssetKpiDenormalizationJob) =====
            public DateTime? LastPMDate { get; set; }
            public DateTime? NextPMDate { get; set; }
            public DateTime? LastCorrectiveDate { get; set; }
            public DateTime? LastFailureDate { get; set; }
            public decimal? CurrentOperatingHours { get; set; }
            public decimal? CurrentOperatingCycles { get; set; }
            public decimal? TotalOperatingHours { get; set; }
            public int? TotalFailureCount { get; set; }
            public decimal? MTBFHours { get; set; }
            public decimal? MTTRHours { get; set; }
            public decimal? AvailabilityPercent { get; set; }
            public decimal? TotalMaintenanceCost { get; set; }
            public int? OpenWorkOrderCount { get; set; }
            public DateTime? LastCalibrationDate { get; set; }
            public DateTime? NextCalibrationDate { get; set; }
            public DateTime? KpiLastUpdated { get; set; }
    
            // ===== Computed Column (DB) — همیشه به‌روز و queryable =====
            [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
            public bool IsUnderWarranty { get; private set; }
    
            [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
            public int? AgeInDays { get; private set; }
    
            // ===== NotMapped — فقط نمایش =====
            [NotMapped]
            public string DisplayName => $"{AssetNumber} - {Title}";
    
            [NotMapped]
            public string WarrantyStatusText => IsUnderWarranty ? "Under Warranty" : "Out of Warranty";
    
            // ===== کنترل همزمانی =====
            [Timestamp]
            public byte[]? RowVersion { get; set; }
    
            // ===== روابط =====
            public virtual CatalogEntity Catalog { get; set; } = null!;
            public virtual AssetEntity? ParentAsset { get; set; }
            public virtual ICollection<AssetEntity> ChildAssets { get; set; } = new List<AssetEntity>();
            public virtual LocationEntity? Location { get; set; }
            public virtual MemberEntity? CurrentHolder { get; set; }
            public virtual SystemEnumEntity Status { get; set; } = null!;
            public virtual SystemEnumEntity? Condition { get; set; }
            public virtual SystemEnumEntity? Criticality { get; set; }
            public virtual SystemEnumEntity? LifecycleState { get; set; }
            public virtual OrganizationUnitEntity? OwnerOrgUnit { get; set; }
            public virtual UserEntity? VisibilityChangedBy { get; set; }
    
            public virtual ICollection<AssetLocationHistoryEntity> LocationHistory { get; set; }
                = new List<AssetLocationHistoryEntity>();
    
            public virtual ICollection<AssetStatusHistoryEntity> StatusHistory { get; set; }
                = new List<AssetStatusHistoryEntity>();
    
            public virtual ICollection<MaintenanceActivityAssignmentEntity> MaintenanceActivities { get; set; }
                = new List<MaintenanceActivityAssignmentEntity>();
    
            public virtual ICollection<AssetTransactionEntity> Transactions { get; set; }
                = new List<AssetTransactionEntity>();
    
            public virtual ICollection<ReservationEntity> Reservations { get; set; }
                = new List<ReservationEntity>();
    
            public virtual ICollection<WorkOrderEntity> MaintenanceRecords { get; set; }
                = new List<WorkOrderEntity>();
    
            public virtual ICollection<AssetTaggingEntity> Taggings { get; set; }
                = new List<AssetTaggingEntity>();
    
            public virtual ICollection<AssetAttributeEntity> Attributes { get; set; }
                = new List<AssetAttributeEntity>();
    
            public virtual ICollection<MaintenanceChecklistAssignmentEntity> ChecklistAssignments { get; set; }
                = new List<MaintenanceChecklistAssignmentEntity>();
    
            public virtual ICollection<AssetComponentEntity> Components { get; set; }
                = new List<AssetComponentEntity>();
        }
    
        public enum AssetOrigin
        {
            Unknown = 0,
            Purchased = 1,
            Salvaged = 2,
            Transferred = 3,
            Donated = 4
        }

    // ------------------------------------------------------------
    //  منبع: AssetLocationHistoryEntity.cs
    // ------------------------------------------------------------
    public class AssetLocationHistoryEntity : BaseEntity
        {
            public int AssetId { get; set; }
    
            // ===== سه فیلد تحت پایش (Snapshot در این بازه) =====
            public int? LocationId { get; set; }
    
            /// <summary>کد مبتنی بر مکان (AKS).</summary>
            [MaxLength(100)]
            public string? Code { get; set; }
    
            /// <summary>تحویل‌گیرنده.</summary>
            public int? HolderId { get; set; }
    
            // ===== بازه زمانی اعتبار =====
            /// <summary>شروع بازه اعتبار این رکورد.</summary>
            public DateTime FromDate { get; set; }
    
            /// <summary>پایان بازه اعتبار. null = رکورد جاری (فعال).</summary>
            public DateTime? ToDate { get; set; }
    
            // ===== متادیتا =====
            [MaxLength(1000)]
            public string? Remarks { get; set; }
    
            public int? ChangedById { get; set; }
    
            // ===== روابط =====
            [ForeignKey(nameof(AssetId))]
            public virtual AssetEntity Asset { get; set; } = null!;
    
            [ForeignKey(nameof(LocationId))]
            public virtual LocationEntity? Location { get; set; }
    
            [ForeignKey(nameof(HolderId))]
            public virtual MemberEntity? Holder { get; set; }
    
            [ForeignKey(nameof(ChangedById))]
            public virtual UserEntity? ChangedBy { get; set; }
        }

    // ------------------------------------------------------------
    //  منبع: AssetStatusHistoryEntity.cs
    // ------------------------------------------------------------
    public class AssetStatusHistoryEntity : BaseEntity
        {
            public int AssetId { get; set; }
    
            // ===== وضعیت =====
            /// <summary>وضعیت جدید (SystemEnumTypes.AssetStatus).</summary>
            public int StatusId { get; set; }
    
            /// <summary>وضعیت قبلی (برای ردیابی تغییر).</summary>
            public int? PreviousStatusId { get; set; }
    
            // ===== بازه زمانی اعتبار =====
            /// <summary>شروع بازه اعتبار این وضعیت.</summary>
            public DateTime FromDate { get; set; }
    
            /// <summary>پایان بازه اعتبار. null = رکورد جاری (فعال).</summary>
            public DateTime? ToDate { get; set; }
    
            // ===== منبع تغییر =====
            /// <summary>
            /// نوع منبع تغییر (SystemEnumTypes.AssetStatusChangeSource):
            /// 1=ActivityReport, 2=WorkOrder, 3=Borrow, 4=Return,
            /// 5=Transfer, 6=Disposal, 7=ManualEntry
            /// </summary>
            public int ChangeSourceTypeId { get; set; }
    
            /// <summary>شناسه منبع (polymorphic).</summary>
            public int? SourceId { get; set; }
    
            // ===== ارجاع به گزارش (اگر منبع Report باشد) =====
            public int? ActivityReportId { get; set; }
            public int? ActivityReportItemId { get; set; }
            public int? AttributeId { get; set; }
    
            // ===== ارجاع به نتیجه فعالیت نگهداری =====
            public int? SourceMaintenanceActivityResultId { get; set; }
    
            // ===== متادیتا =====
            [MaxLength(1000)]
            public string? Remarks { get; set; }
    
            public int? ChangedById { get; set; }
            public DateTime ChangedAt { get; set; } = DateTime.UtcNow;
            // ===== روابط =====
            public virtual AssetEntity Asset { get; set; } = null!;
            public virtual SystemEnumEntity Status { get; set; } = null!;
            public virtual SystemEnumEntity? PreviousStatus { get; set; }
            public virtual SystemEnumEntity ChangeSourceType { get; set; } = null!;
            public virtual ActivityReportEntity? ActivityReport { get; set; }
            public virtual ActivityReportItemEntity? ActivityReportItem { get; set; }
            public virtual ActivityReportAttributeEntity? Attribute { get; set; }
            public virtual MaintenanceActivityResultEntity? SourceMaintenanceActivityResult { get; set; }
            public virtual UserEntity? ChangedBy { get; set; }
    
            public virtual ICollection<MaintenanceChecklistResultEntity> ChecklistResults { get; set; }
                = new List<MaintenanceChecklistResultEntity>();
        }

    // ------------------------------------------------------------
    //  منبع: AssetTaggingEntity.cs
    // ------------------------------------------------------------
    public class AssetTaggingEntity : BaseEntity
        {
            public int AssetId { get; set; }
    
            // نوع برچسب (پلاک اموال، AKS، بارکد، RFID و ...)
            public int TagTypeId { get; set; }   // SystemEnumTypes.TagType
    
            // مقدار برچسب (شماره پلاک، کد AKS، ...)
            public string TagValue { get; set; } = string.Empty;
    
            // تاریخ الصاق
            public DateTime TaggingDate { get; set; }
    
            // تاریخ پایان الصاق
            public DateTime? ToDate { get; set; }   // ⭐ nullable: برچسب فعال تاریخ پایان ندارد
    
            // شخص الصاق‌کننده
            public int? TaggedById { get; set; }
    
            // وضعیت (فعال، منسوخ، ...)
            public int StatusId { get; set; }   // SystemEnumTypes.AssetTaggingStatus
            public int? LocationId { get; set; }   // ⭐ nullable: دارایی ممکن است مکان نداشته باشد
    
            // توضیحات
            public string? Notes { get; set; }
    
            // شخص تأییدکننده
            public int? VerifiedById { get; set; }
            public DateTime? VerifiedDate { get; set; }
    
            // روابط
            public virtual AssetEntity Asset { get; set; } = null!;
            public virtual LocationEntity? Location { get; set; }
            public virtual SystemEnumEntity TagType { get; set; } = null!;
            public virtual SystemEnumEntity Status { get; set; } = null!;
            public virtual UserEntity? TaggedBy { get; set; }   // ⭐ nullable (TaggedById هم nullable است)
            public virtual UserEntity? VerifiedBy { get; set; }
        }

    // ------------------------------------------------------------
    //  منبع: AssetTransactionEntity.cs
    // ------------------------------------------------------------
    public class AssetTransactionEntity : BaseEntity
        {
            public int PhysicalAssetId { get; set; }
            public int MemberId { get; set; }
            public int? IssuedById { get; set; }
            public int? ReceivedById { get; set; }
    
            public int TransactionTypeId { get; set; }   // SystemEnumTypes.TransactionType
            public DateTime TransactionDate { get; set; }
            public DateTime? DueDate { get; set; }
            public DateTime? ReturnDate { get; set; }
            public DateTime? ActualReturnDate { get; set; }
    
            public int StatusId { get; set; }            // SystemEnumTypes.TransactionStatus
            public int RenewalCount { get; set; }
            public bool IsOverdue => DueDate.HasValue && DateTime.UtcNow > DueDate && StatusId == SystemEnumIds.TransactionStatus.Active; // ⭐ قبلاً StatusId == 1 (همیشه false) و DateTime.Now بود
            public int? OverdueDays => IsOverdue ? (int)(DateTime.UtcNow - DueDate!.Value).TotalDays : null;
    
            public int? CheckOutConditionId { get; set; }  // SystemEnumTypes.Condition
            public int? CheckInConditionId { get; set; }
            public string? CheckOutNotes { get; set; }
            public string? CheckInNotes { get; set; }
    
            public decimal? LateFee { get; set; }
            public decimal? DamageFee { get; set; }
            public decimal? ProcessingFee { get; set; }
            public bool FeesPaid { get; set; }
    
            public virtual AssetEntity Asset { get; set; } = null!;
            public virtual MemberEntity Member { get; set; } = null!;
            public virtual MemberEntity? IssuedBy { get; set; }
            public virtual MemberEntity? ReceivedBy { get; set; }
            public virtual SystemEnumEntity TransactionType { get; set; } = null!;
            public virtual SystemEnumEntity Status { get; set; } = null!;
            public virtual SystemEnumEntity? CheckOutCondition { get; set; }
            public virtual SystemEnumEntity? CheckInCondition { get; set; }
            public virtual ICollection<RenewalEntity> Renewals { get; set; } = new List<RenewalEntity>();
            public virtual ICollection<FineEntity> Fines { get; set; } = new List<FineEntity>();
    
            /// <summary>
            /// تغییرات وضعیت ناشی از این تراکنش
            /// </summary>
            public virtual ICollection<AssetStatusHistoryEntity> StatusChanges { get; set; }
                = new List<AssetStatusHistoryEntity>();
        }

    // ------------------------------------------------------------
    //  منبع: BaseEntity.cs
    // ------------------------------------------------------------
    public abstract class BaseEntity<TKey> : IAuditable, ISoftDelete
        {
            [Key]
            public TKey Id { get; set; } = default!;
    
            public DateTime CreateDate { get; set; } = DateTime.UtcNow;
    
            public int CreatedBy { get; set; } = 0;
    
            public DateTime? ModifyDate { get; set; }
    
            public int? ModifiedBy { get; set; }
    
            public bool IsDeleted { get; set; } = false;
        }
    
        /// <summary>
        /// کلاس پایه برای موجودیت‌ها با کلید از نوع int
        /// </summary>
        public abstract class BaseEntity : BaseEntity<int> { }
    
        /// <summary>
        /// اینترفیس موجودیت‌های قابل حسابرسی
        /// </summary>
        public interface IAuditable
        {
            DateTime CreateDate { get; set; }
            int CreatedBy { get; set; }
            DateTime? ModifyDate { get; set; }
            int? ModifiedBy { get; set; }
        }
    
        /// <summary>
        /// اینترفیس موجودیت‌های دارای حذف نرم
        /// </summary>
        public interface ISoftDelete
        {
            bool IsDeleted { get; set; }
        }
    
    
        /// <summary>
        /// ردیفی که «واحد مالک» دارد (اسناد تراکنشی مثل دستور کار/تیکت که دید مستقل ندارند و دیدشان از مالک می‌آید).
        /// </summary>
        public interface IOwnedByUnit
        {
            int? OwnerOrgUnitId { get; set; }
            OrganizationUnitEntity? OwnerOrgUnit { get; set; }
        }
    
        /// <summary>
        /// ردیف Master/مرجع که قابل اشتراک‌گذاری بین واحدهاست (کاتالوگ، دارایی، انبار، فعالیت نگهداری، چک‌لیست ...).
        /// تعریف/تغییر Visibility به Organization فقط با claim «{Resource}.ManageShared».
        /// </summary>
        public interface IShareable : IOwnedByUnit
        {
            VisibilityLevel Visibility { get; set; }
            DateTime? VisibilityChangedDate { get; set; }
            int? VisibilityChangedById { get; set; }
            UserEntity? VisibilityChangedBy { get; set; }
        }
    
        /// <summary>
        /// سطح دید یک ردیف (برای هر انتیتی Master که IShareable را پیاده کند).
        /// مقدار پیش‌فرض Organization است تا داده‌های موجود تغییر رفتار ندهند.
        /// </summary>
        public enum VisibilityLevel
        {
            /// <summary>سازمانی (Shared): برای همهٔ واحدها قابل مشاهده/استفاده است.</summary>
            Organization = 1,
            /// <summary>اختصاصی واحد (OwnerOnly): فقط اعضای واحد مالک (و دارندگان Grant) می‌بینند. مالک الزامی است.</summary>
            Unit = 2,
            /// <summary>
            /// محدود: فقط دارندگان Grant صریح (Asset / EntryType / AssetCategory / Warehouse ...) یا claim «ViewAll».
            /// عضویت در واحد مالک و Grantهای OrgUnit این ردیف را «باز نمی‌کنند». مالک (متصدی) الزامی است.
            /// </summary>
            Restricted = 3
        }

    // ------------------------------------------------------------
    //  منبع: CatalogAttributeValue.cs
    // ------------------------------------------------------------
    public class CatalogAttributeValueEntity : BaseEntity
        {
            public int CatalogId { get; set; }
            public int AttributeId { get; set; }
    
            // ذخیره‌سازی چندگانه
            public string? AttributeValue { get; set; }
            public string? Unit { get; set; }
            public decimal? NumericValue { get; set; }
            public bool? BooleanValue { get; set; }
            public DateTime? DateValue { get; set; }
            public string? JsonValue { get; set; }
    
            public int SortOrder { get; set; }
            public bool IsActive { get; set; } = true;
            public bool IsVerified { get; set; }
            public string? ValueSource { get; set; }
            public DateTime? VerifiedDate { get; set; }
            public int? VerifiedById { get; set; }
            public string? Notes { get; set; }
    
            public virtual CatalogEntity CatalogItem { get; set; } = null!;
            public virtual AttributeEntity Attribute { get; set; } = null!;
        }

    // ------------------------------------------------------------
    //  منبع: CatalogCategoryEntity.cs
    // ------------------------------------------------------------
    public class CatalogCategoryEntity : BaseEntity
        {
            public int? ParentId { get; set; }
    
            public int Code { get; set; }
    
            [Required]
            public string Name { get; set; } = string.Empty;
    
            public string Title { get; set; } = string.Empty;
    
            public string? Description { get; set; }
    
            public string? Icon { get; set; }
    
            public string? Color { get; set; }
    
            public int DisplayOrder { get; set; }
    
            public bool IsActive { get; set; } = true;
    
            // کتابخانه‌ای
            public string? DeweyRangeStart { get; set; }
            public string? DeweyRangeEnd { get; set; }
            public string? LibraryOfCongressCode { get; set; }
    
            public virtual CatalogCategoryEntity? Parent { get; set; }
            public virtual ICollection<CatalogCategoryEntity> Children { get; set; } = new List<CatalogCategoryEntity>();
            public virtual ICollection<CatalogEntity> CatalogItems { get; set; } = new List<CatalogEntity>();
            public virtual ICollection<MaintenanceChecklistAssignmentEntity> ChecklistAssignments { get; set; }
                = new List<MaintenanceChecklistAssignmentEntity>();
        }

    // ------------------------------------------------------------
    //  منبع: CatalogEntity.cs
    // ------------------------------------------------------------
    public class CatalogEntity : BaseEntity, IShareable
        {
            // کلیدهای خارجی به SystemEnum
            public CatalogType Type { get; set; } = CatalogType.Materials;
            //public int EntryTypeId { get; set; }          // SystemEnumTypes.EntryType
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
    
            // ===== مالکیت و دید (IShareable) =====
            /// <summary>
            /// واحد مالک/نگهدارنده. برای Visibility ≠ Organization الزامی است (CK_{Table}_Visibility).
            /// برای سازمانی می‌تواند خالی (مرکزی) یا واحد مبدأ باشد.
            /// </summary>
            public int? OwnerOrgUnitId { get; set; }
    
            /// <summary>
            /// سازمانی (Organization) / اختصاصی واحد (Unit) / محدود (Restricted).
            /// تعریف یا تغییر به/از Organization فقط با claim «{Resource}.ManageShared».
            /// </summary>
            public VisibilityLevel Visibility { get; set; } = VisibilityLevel.Organization;
    
            /// <summary>آخرین تغییر سطح دید (ارتقا/تنزل) — برای حسابرسی</summary>
            public DateTime? VisibilityChangedDate { get; set; }
            public int? VisibilityChangedById { get; set; }
            // روابط
            //public virtual SystemEnumEntity EntryType { get; set; } = null!;
            public virtual SystemEnumEntity CirculationMode { get; set; } = null!;
            public virtual CatalogCategoryEntity Category { get; set; } = null!;
            public virtual CatalogCategoryEntity? SubCategory { get; set; }
            public virtual WarehouseEntity? PrimaryWarehouse { get; set; }
            public virtual OrganizationUnitEntity? OwnerOrgUnit { get; set; }
            public virtual UserEntity? VisibilityChangedBy { get; set; }
    
            public virtual ICollection<CatalogAttributeValueEntity> AttributeValues { get; set; } = new List<CatalogAttributeValueEntity>();
            public virtual ICollection<AttachmentEntity> Attachments { get; set; } = new List<AttachmentEntity>();
            public virtual ICollection<AssetEntity> Assets { get; set; } = new List<AssetEntity>();
            public virtual ICollection<InventoryBalanceEntity> InventoryBalances { get; set; } = new List<InventoryBalanceEntity>();
            public virtual ICollection<BorrowingPolicyEntity> BorrowingPolicies { get; set; } = new List<BorrowingPolicyEntity>();
            public virtual ICollection<MaintenanceChecklistAssignmentEntity> ChecklistAssignments { get; set; }
                = new List<MaintenanceChecklistAssignmentEntity>();
            public virtual ICollection<MaintenanceActivityEntity> MaintenanceActivities { get; set; } = new List<MaintenanceActivityEntity>();
        }
    
    
        /// <summary>
        /// نوع ورودی کاتالوگ — «بیت‌مسک» (می‌تواند همزمان چند مقدار داشته باشد؛ مثلاً کالای انبار + تجهیز تولید = 1 + 2 = 3).
        /// مقدارها با Code رکوردهای SystemEnums (ریشهٔ EntryType) یکی است و آن جدول فقط «منبع برچسب» است (بدون کلید خارجی).
        /// </summary>
        [Flags]
        public enum CatalogType
        {
            None = 0,
            Materials = 1,            // کالاهای انبار
            GenerationAssets = 2,     // تجهیزات تولید
            OrganizationAssets = 4,   // اموال سازمانی
            Tools = 8,                // ابزار کار
            Documents = 16            // مستندات
        }

    // ------------------------------------------------------------
    //  منبع: AttachmentEntity.cs
    // ------------------------------------------------------------
    public class AttachmentEntity : BaseEntity
        {
            public int ReferenceTypeId { get; set; }   // SystemEnumTypes (نوع مرجع)
            public int ReferenceId { get; set; }       // کلید مرجع
    
            public int AttachmentTypeId { get; set; }  // SystemEnumTypes (نوع فایل)
    
            public string FileUrl { get; set; } = string.Empty;
            public string? ThumbnailUrl { get; set; }
            public string? FileName { get; set; }
            public string? MimeType { get; set; }
            public long? FileSize { get; set; }
            public int? DurationSeconds { get; set; }
            public int? Width { get; set; }
            public int? Height { get; set; }
    
            public int SortOrder { get; set; }
            public bool IsPrimary { get; set; }
    
            public string? Title { get; set; }
            public string? AltText { get; set; }
            public string? Description { get; set; }
            public string? Tags { get; set; }
    
            // ===== Inheritance =====
            public int? SourceAttachmentId { get; set; }
            public int? OwnerType { get; set; }  // 0=Original, 1=CatalogOwned, 2=AssetOwned
            public bool IsInherited { get; set; }
            public bool IsOverridden { get; set; }
    
            public virtual SystemEnumEntity ReferenceType { get; set; } = null!;
            public virtual SystemEnumEntity AttachmentType { get; set; } = null!;
    
        }

    // ------------------------------------------------------------
    //  منبع: AttributeEntity.cs
    // ------------------------------------------------------------
    public class AttributeEntity : BaseEntity
        {
            public string AttributeName { get; set; } = string.Empty;
            public string? DisplayName { get; set; }
            public string? Description { get; set; }
            public string? Code { get; set; }
            public string? AttributeGroup { get; set; }
            public string? Category { get; set; }
    
            public int DataTypeId { get; set; }   // SystemEnumTypes.AttributeDataType
            public string? DefaultUnit { get; set; }
            public string? AllowedUnits { get; set; }
            public string? ValidationRule { get; set; }
            public string? DefaultValue { get; set; }
            public string? AllowedValues { get; set; }
            public decimal? MinValue { get; set; }
            public decimal? MaxValue { get; set; }
            public int? MaxLength { get; set; }
    
            public int SortOrder { get; set; }
            public bool IsSearchable { get; set; }
            public bool IsFilterable { get; set; }
            public bool IsMandatory { get; set; }
            public bool IsVisibleInList { get; set; }
            public bool IsVisibleInDetail { get; set; }
            public bool IsVisibleInReports { get; set; }
            public string? Placeholder { get; set; }
            public string? HelpText { get; set; }
            public string? Icon { get; set; }
    
            public string? ApplicableEntryTypes { get; set; }   // JSON array
            public string? ApplicableCategories { get; set; }
            public bool IsGlobal { get; set; }
            public bool IsActive { get; set; } = true;
            public bool IsSystemDefined { get; set; }
            public bool AllowCustomValues { get; set; }
            public bool IsMultiValue { get; set; }
    
            public virtual SystemEnumEntity DataType { get; set; } = null!;
            public virtual ICollection<CatalogAttributeValueEntity> AttributeValues { get; set; } = new List<CatalogAttributeValueEntity>();
        }

    // ------------------------------------------------------------
    //  منبع: CostCenterEntity.cs
    // ------------------------------------------------------------
    public class CostCenterEntity : BaseEntity
        {
            public string Code { get; set; } = string.Empty;
            public string Name { get; set; } = string.Empty;
            public string? Description { get; set; }
    
            // نوع مرکز هزینه (از SystemEnumTypes.CostCenterType)
            public int TypeId { get; set; }
    
            public bool IsActive { get; set; } = true;
    
            // انبارک مرتبط (اختیاری)
            public int? SubStoreWarehouseId { get; set; }
    
            // والد (برای ساختار سلسله‌مراتبی)
            public int? ParentCostCenterId { get; set; }
    
            // مسئول مرکز هزینه
            public int? ManagerId { get; set; }
    
            // روابط
            public virtual SystemEnumEntity Type { get; set; } = null!;
            public virtual WarehouseEntity? SubStoreWarehouse { get; set; }
            public virtual CostCenterEntity? ParentCostCenter { get; set; }
            public virtual UserEntity? Manager { get; set; }
    
            public virtual ICollection<CostCenterEntity> ChildCostCenters { get; set; } = new List<CostCenterEntity>();
    
            // مجموعه درخواست‌های کالا و حواله‌ها
            public virtual ICollection<MaterialRequisitionEntity> MaterialRequisitions { get; set; } = new List<MaterialRequisitionEntity>();
            public virtual ICollection<StockDocumentEntity> StockDocuments { get; set; } = new List<StockDocumentEntity>();
        }

    // ------------------------------------------------------------
    //  منبع: FiscalYearEntity.cs
    // ------------------------------------------------------------
    public class FiscalYearEntity : BaseEntity
        {
            public int Year { get; set; }
            public DateTime StartDate { get; set; }
            public DateTime EndDate { get; set; }
            public bool IsActive { get; set; } = false;
            public bool IsClosed { get; set; } = false;
            public DateTime? ClosedDate { get; set; }
            public string? ClosedBy { get; set; }
            public string? Description { get; set; }
        }

    // ------------------------------------------------------------
    //  منبع: LocationEntity.cs
    // ------------------------------------------------------------
    public class LocationEntity : BaseEntity
        {
            // کد منحصربه‌فرد مکان (می‌تواند AKS باشد)
            public string Code { get; set; } = string.Empty;
    
            // نام مکان
            public string Name { get; set; } = string.Empty;
    
            // توضیحات
            public string? Description { get; set; }
    
            // نوع مکان (انبار، واحد تولیدی، آزمایشگاه، ...)
            public int TypeId { get; set; }   // SystemEnumTypes.LocationType
    
            // ارجاع به انبار (اختیاری) – فقط در صورتی که مکان از نوع انبار باشد
            public int? WarehouseId { get; set; }
    
            // ساختار سلسله‌مراتبی (مکان والد)
            public int? ParentId { get; set; }
    
    
            // اطلاعات تکمیلی (مختصات، نقشه، ...)
            public string? Metadata { get; set; }
    
            // وضعیت
            public bool IsActive { get; set; } = true;
    
            // ظرفیت (در صورت نیاز)
            public decimal? Capacity { get; set; }
            public decimal? UsedCapacity { get; set; }
    
            // روابط
            public virtual SystemEnumEntity Type { get; set; } = null!;
            public virtual WarehouseEntity? Warehouse { get; set; }
            public virtual LocationEntity? Parent { get; set; }
            public virtual ICollection<LocationEntity> ChildLocations { get; set; } = new List<LocationEntity>();
    
            // مجموعه دارایی‌های مستقر در این مکان
            public virtual ICollection<AssetEntity> Assets { get; set; } = new List<AssetEntity>();
    
            // مجموعه موجودی‌ها (در صورت انبار بودن)
            public virtual ICollection<InventoryBalanceEntity> InventoryBalances { get; set; } = new List<InventoryBalanceEntity>();
    
            // مجموعه محل‌های مصرف (در صورت لزوم)
            public virtual ICollection<CostCenterEntity> CostCenters { get; set; } = new List<CostCenterEntity>();
        }

    // ------------------------------------------------------------
    //  منبع: OrganizationUnitEntity.cs
    // ------------------------------------------------------------
    public class OrganizationUnitEntity : BaseEntity
        {
            /// <summary>کد یکتا (برای کاتالوگ اختصاصی پیشوند U{Code}- ساخته می‌شود)</summary>
            [Required, MaxLength(50)]
            public string Code { get; set; } = string.Empty;
    
            [Required, MaxLength(200)]
            public string Name { get; set; } = string.Empty;
    
            public int? ParentId { get; set; }
    
            /// <summary>
            /// مسیر مادّی‌شده مثل "/1/4/9/" برای کوئری زیردرخت بدون بازگشت (StartsWith).
            /// توسط سرویس هنگام ایجاد/جابجایی به‌روز می‌شود.
            /// </summary>
            [Required, MaxLength(450)]
            public string Path { get; set; } = "/";
    
            public int Depth { get; set; }
    
            /// <summary>مسئول واحد</summary>
            public int? ManagerUserId { get; set; }
    
            /// <summary>مرکز هزینهٔ متناظر (اختیاری)</summary>
            public int? CostCenterId { get; set; }
    
            public bool IsActive { get; set; } = true;
    
            public virtual OrganizationUnitEntity? Parent { get; set; }
            public virtual ICollection<OrganizationUnitEntity> Children { get; set; } = new List<OrganizationUnitEntity>();
            public virtual UserEntity? Manager { get; set; }
            public virtual CostCenterEntity? CostCenter { get; set; }
            public virtual ICollection<UserOrganizationUnitEntity> Members { get; set; } = new List<UserOrganizationUnitEntity>();
        }

    // ------------------------------------------------------------
    //  منبع: PeopleEntity.cs
    // ------------------------------------------------------------
    public class PeopleEntity : BaseEntity
        {
            [Required]
            [MaxLength(100)]
            public string Name { get; set; } = string.Empty;
    
            [Required]
            [MaxLength(100)]
            public string LastName { get; set; } = string.Empty;
    
            public int GenderId { get; set; }
    
            [MaxLength(20)]
            public string? Mobile { get; set; }
    
            [MaxLength(256)]
            public string? Email { get; set; }
    
            [MaxLength(20)]
            public string? Phone { get; set; }
    
            [MaxLength(500)]
            public string? Address { get; set; }
    
            public virtual ICollection<UserEntity> Users { get; set; } = new List<UserEntity>();
        }

    // ------------------------------------------------------------
    //  منبع: SystemEnumEntity.cs
    // ------------------------------------------------------------
    public class SystemEnumEntity : BaseEntity
        {
            public int? ParentId { get; set; }
            public int Code { get; set; }
            public string Name { get; set; } = string.Empty;
            public string? Title { get; set; }
            public string? Description { get; set; }
            public int DisplayOrder { get; set; }
            public bool IsActive { get; set; } = true;
    
            /// <summary>
            /// آیا مقدار سیستمی است و قابل حذف نیست؟
            /// </summary>
            public bool IsSystem { get; set; } = true;
            public string? Icon { get; set; }
            public string? Color { get; set; }
    
            /// <summary>
            /// رنگ نشانگر وضعیت
            /// </summary>
            public string? BadgeColor { get; set; }
    
            /// <summary>
            /// متادیتای اضافی به صورت JSON
            /// </summary>
            public string? Metadata { get; set; }
    
            /// <summary>
            /// کلید بومی‌سازی
            /// </summary>
            public string? LocalizationKey { get; set; }
    
            // روابط
            public virtual SystemEnumEntity? Parent { get; set; }
            public virtual ICollection<SystemEnumEntity> Children { get; set; } = new List<SystemEnumEntity>();
        }
    
        /// <summary>
        /// شناسهٔ ثابت مقادیر SystemEnum (به‌جای عدد خام در کد). با کاتالوگ DatabaseSeeder هم‌خوان است.
        /// </summary>
        public static class SystemEnumIds
        {
            public static class EntryType
            {
                public const int Materials = 1000, GenerationAssets = 1001, OrganizationAssets = 1002,
                Tools = 1003, Documents = 1004, Custom = 1005;
            }
        
            
            public static class AssetStatus
            {
                public const int Available = 1020, CheckedOut = 1021, UnderRepair = 1022, Lost = 1023,
                Damaged = 1024, Reserved = 1025, InTransit = 1026;
            }
            public static class TransactionStatus
            {
                public const int Active = 1070, Returned = 1071, Renewed = 1072;
            }
            public static class ReferenceType
            {
                public const int Catalogs = 1670, Assets = 1671, OperationReports = 1672,
                MaintenanceActivities = 1673, Hse = 1674;
            }
            public static class AttachmentType
            {
                public const int Image = 1680, Video = 1681, Voice = 1682, Signature = 1683, Document = 1684;
            }
        }
    
    
        /// <summary>
        /// ثابت‌های کد Enumها برای استفاده در کوئری‌ها
        /// </summary>
        public static class SystemEnumTypes
        {
            public const string EntryType = "EntryType";
            public const string CirculationMode = "CirculationMode";
            public const string AssetStatus = "AssetStatus";
            public const string Condition = "Condition";
            public const string MemberType = "MemberType";
            public const string MemberStatus = "MemberStatus";
            public const string TransactionType = "TransactionType";
            public const string TransactionStatus = "TransactionStatus";
            public const string ReservationStatus = "ReservationStatus";
            public const string FineType = "FineType";
            public const string MaintenanceType = "MaintenanceType";
            public const string MaintenanceStatus = "MaintenanceStatus";
            public const string NotificationMethod = "NotificationMethod";
            public const string DocumentStatus = "DocumentStatus";
            public const string StockDocumentType = "StockDocumentType";
            public const string WarehouseType = "WarehouseType";
            public const string LocationType = "LocationType";
            public const string InventoryCountType = "InventoryCountType";
            public const string InventoryCountStatus = "InventoryCountStatus";
            public const string VarianceResolution = "VarianceResolution";
            public const string AdjustmentType = "AdjustmentType";
            public const string AdjustmentReason = "AdjustmentReason";
            public const string AttributeDataType = "AttributeDataType";
            public const string TicketCategory = "TicketCategory";
            public const string TicketPriority = "TicketPriority";
            public const string TicketStatus = "TicketStatus";
            public const string WorkOrderStatus = "WorkOrderStatus";
            public const string WorkOrderTaskStatus = "WorkOrderTaskStatus";
            public const string RequisitionStatus = "RequisitionStatus";
            public const string RequisitionPriority = "RequisitionPriority";
            public const string PurchaseRequisitionStatus = "PurchaseRequisitionStatus";
            public const string PurchaseRequisitionPurpose = "PurchaseRequisitionPurpose";
            public const string AssetTaggingStatus = "AssetTaggingStatus";
            public const string ScheduleType = "ScheduleType";
            public const string ScheduleInstanceStatus = "ScheduleInstanceStatus";
            public const string SkillLevel = "SkillLevel";
            public const string WorkOrderReason = "WorkOrderReason";
            public const string FuelType = "FuelType";
            public const string OperationShift = "OperationShift";
            public const string ShiftType = "ShiftType";
            public const string EquipmentStatus = "EquipmentStatus";
            public const string VisitType = "VisitType";
            public const string SootBlowerArea = "SootBlowerArea";
            public const string TagType = "TagType";
            public const string CostCenterType = "CostCenterType";
            public const string WorkflowActionType = "WorkflowActionType";
            public const string WorkflowInstanceStatus = "WorkflowInstanceStatus";
            public const string WorkflowTaskStatus = "WorkflowTaskStatus";
            public const string HSEClearanceType = "HSEClearanceType";
            public const string HSEClearanceStatus = "HSEClearanceStatus";
            public const string DocumentType = "DocumentType";
            public const string AuthenticationType = "AuthenticationType";
            public const string AssetAttributeType = "AssetAttributeType";
            public const string ReportRequirementType = "ReportRequirementType";
            // ==== انواع جدید برای نگهداری و HSE ====
            public const string MaintenanceActivityType = "MaintenanceActivityType";
            public const string MaintenanceTriggerType = "MaintenanceTriggerType";
            public const string MaintenanceCriticality = "MaintenanceCriticality";
            public const string MaintenanceExecutionLevel = "MaintenanceExecutionLevel";
            public const string PermitType = "PermitType";
            public const string RiskLevel = "RiskLevel";
            public const string IsolationType = "IsolationType";
            public const string IsolationStatus = "IsolationStatus";
            public const string GasTestType = "GasTestType";
            public const string MaintenanceTaskType = "MaintenanceTaskType";
            // ==== انواع جدید برای سیستم گزارش پویا ====
            public const string ReportFieldType = "ReportFieldType";
            public const string ReportFieldScope = "ReportFieldScope";
            public const string ReportActivityType = "ReportActivityType";
            // ==== انواع جدید برای نتیجه فعالیت نگهداری ====
            public const string MaintenanceResultSourceType = "MaintenanceResultSourceType";
            public const string MaintenanceResultStatus = "MaintenanceResultStatus";
            // ===== ثابت‌های جدید برای گزارش پویا =====
            public const string AssetStatusChangeSource = "AssetStatusChangeSource";
        }

    // ------------------------------------------------------------
    //  منبع: HSEAssessmentEntity.cs
    // ------------------------------------------------------------
    public class HSEAssessmentEntity : BaseEntity
        {
            public int PeopleId { get; set; }
    
            public DateTime AssessmentMonth { get; set; }
    
            public decimal ComplianceRate { get; set; }
            public int StatusId { get; set; }            // SystemEnumTypes
    
            public int TotalRecords { get; set; }
            public int CompliantRecords { get; set; }
    
            public bool SalaryImpact { get; set; }
            public decimal? SalaryDeduction { get; set; }
            public DateTime? SentToFinanceDate { get; set; }
    
            public virtual PeopleEntity People { get; set; } = null!;
            public virtual SystemEnumEntity Status { get; set; } = null!;
        }

    // ------------------------------------------------------------
    //  منبع: HSEClearanceEntity.cs
    // ------------------------------------------------------------
    public class HSEClearanceEntity : BaseEntity
        {
            public int WorkOrderId { get; set; }
            public int ClearanceTypeId { get; set; }   // SystemEnumTypes.HSEClearanceType
            public DateTime? StartDate { get; set; }
            public DateTime? ExpiryDate { get; set; }
            public int StatusId { get; set; }          // SystemEnumTypes.HSEClearanceStatus (Requested, Approved, Rejected, Cancelled, NotRequired)
            public string? Conditions { get; set; }
            public int? RequestedById { get; set; }    // User
            public int? ApprovedById { get; set; }     // User
            public DateTime? ApprovedDate { get; set; }
            public string? Remarks { get; set; }
    
            // ===== ارتباط با نیازمندی پرمیت =====
            public int? PermitRequirementId { get; set; }
    
            // ===== ارتباط با گواهی ایزولاسیون =====
            public int? IsolationCertificateId { get; set; }
    
            // ===== تست گاز =====
            public bool GasTestCompleted { get; set; }
            public DateTime? GasTestDate { get; set; }
            public string? GasTestResults { get; set; }
    
            // ===== SIMOPS =====
            public bool IsSIMOPSConflict { get; set; }
            public string? SIMOPSResolution { get; set; }
    
            // ===== نفرات ویژه =====
            public int? FireWatchPersonId { get; set; }
            public int? StandbyPersonId { get; set; }
    
            // ===== طرح نجات =====
            public bool RescuePlanApproved { get; set; }
    
            public virtual WorkOrderEntity WorkOrder { get; set; } = null!;
            public virtual SystemEnumEntity ClearanceType { get; set; } = null!;
            public virtual SystemEnumEntity Status { get; set; } = null!;
            public virtual UserEntity? RequestedBy { get; set; }
            public virtual UserEntity? ApprovedBy { get; set; }
            public virtual UserEntity? FireWatchPerson { get; set; }
            public virtual UserEntity? StandbyPerson { get; set; }
            public virtual MaintenanceRequirementEntity? PermitRequirement { get; set; }
        }

    // ------------------------------------------------------------
    //  منبع: HSERecordEntity.cs
    // ------------------------------------------------------------
    public class HSERecordEntity : BaseEntity
        {
            public int PeopleId { get; set; }
            public int SafetyOfficerId { get; set; }
    
            public DateTime RecordDate { get; set; }
            public DateTime Month { get; set; }
    
            public bool HelmetCompliant { get; set; }
            public bool SafetyShoesCompliant { get; set; }
            public bool HeadphonesCompliant { get; set; }
            public bool WorkClothesCompliant { get; set; }
    
            public string Comments { get; set; } = string.Empty;
            public int StatusId { get; set; }            // SystemEnumTypes (Pending, Approved, Rejected, SentToFinance)
    
            public int? ApprovedByManagerId { get; set; }
            public DateTime? ManagerApprovalDate { get; set; }
            public string? ManagerComments { get; set; }
    
            public virtual PeopleEntity People { get; set; } = null!;
            public virtual UserEntity SafetyOfficer { get; set; } = null!;
            public virtual UserEntity? ApprovedByManager { get; set; }
            public virtual SystemEnumEntity Status { get; set; } = null!;
        }

    // ------------------------------------------------------------
    //  منبع: MemberEntity.cs
    // ------------------------------------------------------------
    public class MemberEntity : BaseEntity
        {
            public int PeopleId { get; set; }
            public int? AssignedWarehouseId { get; set; }
    
            public string MemberNumber { get; set; } = string.Empty;
            public string? EmployeeId { get; set; }
            public string? StudentId { get; set; }
            public string? Department { get; set; }
            public string? Position { get; set; }
            public string? Company { get; set; }
    
            public int MemberTypeId { get; set; }        // SystemEnumTypes.MemberType
            public DateTime MembershipStart { get; set; }
            public DateTime? MembershipEnd { get; set; }
            public int StatusId { get; set; }            // SystemEnumTypes.MemberStatus
    
            public int MaxBorrowLimit { get; set; } = 10;
            public int CurrentBorrowedCount { get; set; }
            public bool HasOverdueItems { get; set; }
            public bool HasFines { get; set; }
            public decimal TotalFinesBalance { get; set; }
    
            public string? CardNumber { get; set; }
            public string? PIN { get; set; }
            public string? RFID { get; set; }
    
            public int NotificationPreferencesId { get; set; } // SystemEnumTypes.NotificationMethod
            public string? PreferredLanguage { get; set; }
    
            public virtual PeopleEntity People { get; set; } = null!;
            public virtual WarehouseEntity? AssignedWarehouse { get; set; }
            public virtual SystemEnumEntity MemberType { get; set; } = null!;
            public virtual SystemEnumEntity Status { get; set; } = null!;
            public virtual SystemEnumEntity NotificationPreferences { get; set; } = null!;
    
            public virtual ICollection<AssetTransactionEntity> Transactions { get; set; } = new List<AssetTransactionEntity>();
            public virtual ICollection<ReservationEntity> Reservations { get; set; } = new List<ReservationEntity>();
            public virtual ICollection<FineEntity> Fines { get; set; } = new List<FineEntity>();
            public virtual ICollection<BorrowingPolicyEntity> BorrowingPolicies { get; set; } = new List<BorrowingPolicyEntity>();
        }
    
        /// <summary>
        /// سیاست امانت
        /// </summary>
        public class BorrowingPolicyEntity : BaseEntity
        {
            public int? CatalogItemId { get; set; }
            public int? CategoryId { get; set; }
            public int? MemberTypeId { get; set; }
    
            public int BorrowingPeriodDays { get; set; } = 14;
            public int MaxRenewals { get; set; } = 2;
            public int RenewalPeriodDays { get; set; } = 14;
            public int MaxItemsPerMember { get; set; } = 10;
            public int MaxReservationsPerMember { get; set; } = 5;
            public int ReservationHoldDays { get; set; } = 3;
    
            public decimal DailyLateFee { get; set; }
            public decimal MaxLateFee { get; set; }
            public decimal DamageFeeMultiplier { get; set; } = 1.5m;
            public decimal LostItemFeeMultiplier { get; set; } = 2.0m;
    
            public bool AllowRenewals { get; set; } = true;
            public bool AllowReservations { get; set; } = true;
            public bool AllowHolds { get; set; } = true;
            public int MinimumMembershipDays { get; set; } = 0;
    
            public virtual CatalogEntity? CatalogItem { get; set; }
            public virtual CatalogCategoryEntity? Category { get; set; }
            public virtual SystemEnumEntity? MemberType { get; set; }
        }
    
        /// <summary>
        /// جریمه
        /// </summary>
        public class FineEntity : BaseEntity
        {
            public int MemberId { get; set; }
            public int? TransactionId { get; set; }
            public int? PhysicalAssetId { get; set; }
    
            public int FineTypeId { get; set; }        // SystemEnumTypes.FineType
            public decimal Amount { get; set; }
            public decimal AmountPaid { get; set; }
    
            public DateTime IssuedDate { get; set; }
            public DateTime? DueDate { get; set; }
            public DateTime? PaidDate { get; set; }
    
            public string Description { get; set; } = string.Empty;
            public string? Notes { get; set; }
    
            public bool IsWaived { get; set; }
            public string? WaivedReason { get; set; }
            public int? WaivedById { get; set; }
            public DateTime? WaivedDate { get; set; }
    
            [NotMapped] public decimal Balance => Amount - AmountPaid;
    
            public virtual MemberEntity Member { get; set; } = null!;
            public virtual AssetTransactionEntity? Transaction { get; set; }
            public virtual AssetEntity? Asset { get; set; }
            public virtual MemberEntity? WaivedBy { get; set; }
            public virtual SystemEnumEntity FineType { get; set; } = null!;
        }
    
        /// <summary>
        /// تمدید امانت
        /// </summary>
        public class RenewalEntity : BaseEntity
        {
            public int TransactionId { get; set; }
            public int RenewalNumber { get; set; }
            public DateTime OldDueDate { get; set; }
            public DateTime NewDueDate { get; set; }
            public int RenewedById { get; set; }
            public string? Reason { get; set; }
            public bool IsAutomatic { get; set; }
    
            public virtual AssetTransactionEntity Transaction { get; set; } = null!;
            public virtual MemberEntity RenewedBy { get; set; } = null!;
        }
    
        /// <summary>
        /// رزرو
        /// </summary>
        public class ReservationEntity : BaseEntity
        {
            public int CatalogId { get; set; }
            public int? PhysicalAssetId { get; set; }
            public int MemberId { get; set; }
    
            public DateTime ReservationDate { get; set; }
            public DateTime? NotifyByDate { get; set; }
            public DateTime? PickupByDate { get; set; }
            public DateTime? CancellationDate { get; set; }
    
            public int StatusId { get; set; }          // SystemEnumTypes.ReservationStatus
            public int PositionInQueue { get; set; }
            public string? Notes { get; set; }
    
            public bool NotificationSent { get; set; }
            public DateTime? NotificationDate { get; set; }
            public int NotificationMethodId { get; set; } // SystemEnumTypes.NotificationMethod
    
            public virtual CatalogEntity Catalog { get; set; } = null!;
            public virtual AssetEntity? Asset { get; set; }
            public virtual MemberEntity Member { get; set; } = null!;
            [ForeignKey(nameof(StatusId))] 
            public virtual SystemEnumEntity Status { get; set; } = null!;
            [ForeignKey(nameof(NotificationMethodId))] 
            public virtual SystemEnumEntity NotificationMethod { get; set; } = null!;
        }

    // ------------------------------------------------------------
    //  منبع: MaintenanceActivityAssignmentEntity.cs
    // ------------------------------------------------------------
    public class MaintenanceActivityAssignmentEntity : BaseEntity
        {
            public int MaintenanceActivityId { get; set; }
    
            // ===== مالکیت (فقط یکی مقدار می‌گیرد) =====
            public int? CatalogCategoryId { get; set; }
            public int? CatalogId { get; set; }
            public int? AssetId { get; set; }
    
            // ===== ویژگی‌های خاص این انتساب =====
            public bool IsOverridden { get; set; }
    
            /// <summary>SystemEnumTypes.MaintenanceTriggerType.</summary>
            public int TriggerTypeId { get; set; }
    
            public int? IntervalValue { get; set; }
    
            /// <summary>SystemEnumTypes.IntervalUnit (Day/Month/Year/Hour/Cycle).</summary>
            public int? IntervalUnitId { get; set; }
    
            public decimal? IntervalOperatingHours { get; set; }
            public int? IntervalCycles { get; set; }
    
            [MaxLength(500)]
            public string? ConditionCriteria { get; set; }
    
            public int? EventTypeId { get; set; }
    
            public int SortOrder { get; set; }
            public bool IsActive { get; set; } = true;
    
            [MaxLength(1000)]
            public string? Remarks { get; set; }
    
            // ===== روابط =====
            public virtual MaintenanceEventTypeEntity? EventType { get; set; }
    
            [ForeignKey(nameof(MaintenanceActivityId))]
            public virtual MaintenanceActivityEntity MaintenanceActivity { get; set; } = null!;
    
            public virtual CatalogCategoryEntity? CatalogCategory { get; set; }
    
            [ForeignKey(nameof(CatalogId))]
            public virtual CatalogEntity? Catalog { get; set; }
    
            [ForeignKey(nameof(AssetId))]
            public virtual AssetEntity? Asset { get; set; }
        }

    // ------------------------------------------------------------
    //  منبع: MaintenanceActivityEntity.cs
    // ------------------------------------------------------------
    public class MaintenanceActivityEntity : BaseEntity
        {
            // ===== اطلاعات پایه =====
            [Required, MaxLength(200)]
            public string Name { get; set; } = string.Empty;
    
            [MaxLength(50)]
            public string? ActivityCode { get; set; }
    
            public string? Description { get; set; }
    
            public int? EstimatedDurationMinutes { get; set; }
    
            /// <summary>SystemEnumTypes.SkillLevel.</summary>
            public int? RequiredSkillLevelId { get; set; }
    
            /// <summary>SystemEnumTypes.MaintenanceExecutionLevel.</summary>
            public int? ExecutionLevelId { get; set; }
    
            public int? CrewSize { get; set; }
            public int SortOrder { get; set; }
    
            // ===== نوع و طبقه‌بندی =====
            /// <summary>SystemEnumTypes.MaintenanceActivityType.</summary>
            public int? ActivityTypeId { get; set; }
    
            /// <summary>SystemEnumTypes.MaintenanceTaskType.</summary>
            public int? TaskTypeId { get; set; }
    
            /// <summary>SystemEnumTypes.MaintenanceCriticality.</summary>
            public int? CriticalityId { get; set; }
    
            // ===== محرک اجرا (Trigger) — تعریف پایه =====
            /// <summary>SystemEnumTypes.MaintenanceTriggerType.</summary>
            public int? TriggerTypeId { get; set; }
    
            public int? IntervalHours { get; set; }
            public int? IntervalDays { get; set; }
            public int? IntervalMonths { get; set; }
            public int? IntervalCycles { get; set; }
    
            [MaxLength(500)]
            public string? ConditionCriteria { get; set; }
    
            // ===== ابزار و تجهیزات =====
            public string? RequiredTools { get; set; }
            public string? SpecialTools { get; set; }
            public string? MeasuringInstruments { get; set; }
    
            [MaxLength(500)]
            public string? RequiredPPE { get; set; }
    
            // ===== مواد مصرفی و قطعات =====
            public string? Consumables { get; set; }
            public string? SpareParts { get; set; }
    
            // ===== مرجع و مستندات =====
            [MaxLength(200)]
            public string? ReferenceDocument { get; set; }
    
            public string? ProcedureSteps { get; set; }
            public string? AcceptanceCriteria { get; set; }
    
            // ===== وراثت و سفارشی‌سازی =====
            public int? SourceActivityId { get; set; }
            public bool IsInherited { get; set; }
            public bool IsOverridden { get; set; }
            public bool IsActive { get; set; } = true;
    
            // ===== روابط =====
            public virtual ICollection<MaintenanceActivityAssignmentEntity> Assignments { get; set; }
                = new List<MaintenanceActivityAssignmentEntity>();
    
            public virtual MaintenanceActivityEntity? SourceActivity { get; set; }
    
            public virtual ICollection<MaintenanceActivityEntity> InheritedActivities { get; set; }
                = new List<MaintenanceActivityEntity>();
    
            public virtual SystemEnumEntity? ActivityType { get; set; }
            public virtual SystemEnumEntity? TaskType { get; set; }
            public virtual SystemEnumEntity? TriggerType { get; set; }
            public virtual SystemEnumEntity? Criticality { get; set; }
            public virtual SystemEnumEntity? RequiredSkillLevel { get; set; }
            public virtual SystemEnumEntity? ExecutionLevel { get; set; }
    
            public virtual ICollection<MaintenanceRequirementEntity> Requirements { get; set; }
                = new List<MaintenanceRequirementEntity>();
    
            public virtual ICollection<MaintenanceActivityResultEntity> Results { get; set; }
                = new List<MaintenanceActivityResultEntity>();
    
            public virtual ICollection<MaintenanceChecklistAssignmentEntity> ChecklistAssignments { get; set; }
                = new List<MaintenanceChecklistAssignmentEntity>();
        }

    // ------------------------------------------------------------
    //  منبع: MaintenanceActivityResultEntity.cs
    // ------------------------------------------------------------
    public class MaintenanceActivityResultEntity : BaseEntity
        {
            public int? MaintenanceActivityId { get; set; }
            public int? AssetId { get; set; }
    
            // ===== تغییر وضعیت دارایی ناشی از فعالیت =====
            /// <summary>ارجاع به رکورد AssetStatusHistory (نه مقدار enum).</summary>
            public int? AssetStatusHistoryId { get; set; }
    
            /// <summary>SystemEnumTypes.AssetStatus.</summary>
            public int? PreviousStatusValueId { get; set; }
    
            /// <summary>SystemEnumTypes.AssetStatus.</summary>
            public int? NewStatusValueId { get; set; }
    
            // ===== منبع ثبت نتیجه =====
            /// <summary>SystemEnumTypes.MaintenanceResultSource:
            /// 1=ReportActivity, 2=ReportInspection, 3=WorkOrderTask, 4=DirectEntry</summary>
            public int SourceTypeId { get; set; }
    
            public int? SourceId { get; set; }
            public int? AttributeId { get; set; }
    
            // ===== اطلاعات اجرا =====
            public DateTime? StartTime { get; set; }
            public DateTime? EndTime { get; set; }
    
            /// <summary>محاسبه‌شده در SaveChanges از StartTime/EndTime.</summary>
            public int? DurationMinutes { get; set; }
    
            // ===== نتیجه =====
            /// <summary>SystemEnumTypes.MaintenanceResultStatus:
            /// 1=Success, 2=Failed, 3=PartiallyCompleted, 4=Pending, 5=Cancelled, 6=Deferred</summary>
            public int ResultStatusId { get; set; }
    
            public string? Findings { get; set; }
            public string? Actions { get; set; }
            public string? Recommendations { get; set; }
            public string? Notes { get; set; }
    
            // ===== مجری و تأییدکننده =====
            public int? PerformedById { get; set; }
            public int? VerifiedById { get; set; }
            public DateTime? VerifiedAt { get; set; }
    
            // ===== هزینه (denormalized از PartUsages + PersonnelUsages) =====
            public decimal? TotalCost { get; set; }
    
            // ===== خرابی (برای RCA — در فاز بعد به MaintenanceFailureMode متصل می‌شود) =====
            public int? FailureModeId { get; set; }
    
            // ===== روابط =====
            public virtual MaintenanceActivityEntity? MaintenanceActivity { get; set; }
            public virtual AssetEntity? Asset { get; set; }
            public virtual AssetStatusHistoryEntity? AssetStatusHistory { get; set; }
            public virtual SystemEnumEntity? PreviousStatusValue { get; set; }
            public virtual SystemEnumEntity? NewStatusValue { get; set; }
            public virtual ActivityReportAttributeEntity? Attribute { get; set; }
            public virtual SystemEnumEntity SourceType { get; set; } = null!;
            public virtual SystemEnumEntity ResultStatus { get; set; } = null!;
            public virtual UserEntity? PerformedBy { get; set; }
            public virtual UserEntity? VerifiedBy { get; set; }
    
            public virtual ICollection<MaintenancePartUsageEntity> PartUsages { get; set; }
                = new List<MaintenancePartUsageEntity>();
    
            public virtual ICollection<MaintenancePersonnelUsageEntity> PersonnelUsages { get; set; }
                = new List<MaintenancePersonnelUsageEntity>();
    
            public virtual ICollection<MaintenanceChecklistResultEntity> ChecklistResults { get; set; }
                = new List<MaintenanceChecklistResultEntity>();
        }

    // ------------------------------------------------------------
    //  منبع: MaintenanceChecklistAssignmentEntity.cs
    // ------------------------------------------------------------
    public class MaintenanceChecklistAssignmentEntity : BaseEntity
        {
            public int MaintenanceChecklistId { get; set; }
    
            // ===== مالکیت (فقط یکی) =====
            public int? CatalogCategoryId { get; set; }
            public int? CatalogId { get; set; }
            public int? AssetId { get; set; }
            public int? MaintenanceActivityId { get; set; }
    
            // ===== محل نمایش در گزارش (اختیاری — نه مالکیت) =====
            public int? ActivityReportAttributeId { get; set; }
    
            // ===== وراثت =====
            public int? InheritedFromAssignmentId { get; set; }
            public bool IsCustomized { get; set; }
    
            // ===== چیدمان =====
            public int DisplayOrder { get; set; }
            public bool IsActive { get; set; } = true;
            public int SortOrder { get; set; }
    
            // ===== روابط =====
            public virtual MaintenanceChecklistEntity MaintenanceChecklist { get; set; } = null!;
            public virtual CatalogCategoryEntity? CatalogCategory { get; set; }
            public virtual CatalogEntity? Catalog { get; set; }
            public virtual AssetEntity? Asset { get; set; }
            public virtual MaintenanceActivityEntity? MaintenanceActivity { get; set; }
            public virtual ActivityReportAttributeEntity? ActivityReportAttribute { get; set; }
            public virtual MaintenanceChecklistAssignmentEntity? InheritedFromAssignment { get; set; }
        }

    // ------------------------------------------------------------
    //  منبع: MaintenanceChecklistEntity.cs
    // ------------------------------------------------------------
    public class MaintenanceChecklistEntity : BaseEntity
        {
            [Required, MaxLength(500)]
            public string Text { get; set; } = string.Empty;
    
            /// <summary>SystemEnumTypes.ChecklistInputType: 1=Boolean, 2=Number, 3=Text.</summary>
            public int InputTypeId { get; set; }
    
            [MaxLength(50)]
            public string? Unit { get; set; }
    
            public decimal? MinValue { get; set; }
            public decimal? MaxValue { get; set; }
    
            public bool IsRequired { get; set; } = true;
            public int SortOrder { get; set; }
            public bool IsActive { get; set; } = true;
    
            // ===== روابط =====
            public virtual ICollection<MaintenanceChecklistAssignmentEntity> Assignments { get; set; }
                = new List<MaintenanceChecklistAssignmentEntity>();
    
            public virtual ICollection<MaintenanceChecklistResultEntity> Results { get; set; }
                = new List<MaintenanceChecklistResultEntity>();
        }

    // ------------------------------------------------------------
    //  منبع: MaintenanceChecklistResultEntity.cs
    // ------------------------------------------------------------
    public class MaintenanceChecklistResultEntity : BaseEntity
        {
            public int MaintenanceChecklistId { get; set; }
    
            // ===== بستر (فقط یکی) =====
            public int? MaintenanceActivityResultId { get; set; }
            public int? AssetStatusHistoryId { get; set; }
            public int? ActivityReportAttributeValueId { get; set; }
    
            // ===== پاسخ‌ها =====
            public bool? BooleanValue { get; set; }
            public decimal? NumericValue { get; set; }
            public string? TextValue { get; set; }
    
            [MaxLength(1000)]
            public string? Note { get; set; }
    
            // ===== روابط =====
            public virtual MaintenanceChecklistEntity MaintenanceChecklist { get; set; } = null!;
            public virtual MaintenanceActivityResultEntity? MaintenanceActivityResult { get; set; }
            public virtual AssetStatusHistoryEntity? AssetStatusHistory { get; set; }
            public virtual ActivityReportAttributeValueEntity? ActivityReportAttributeValue { get; set; }
        }

    // ------------------------------------------------------------
    //  منبع: MaintenancePartUsageEntity.cs
    // ------------------------------------------------------------
    public class MaintenancePartUsageEntity : BaseEntity
        {
            // ===== مالکیت (فقط یکی) =====
            public int? WorkOrderId { get; set; }
            public int? MaintenanceActivityResultId { get; set; }
    
            // ===== اطلاعات قطعه =====
            public int CatalogId { get; set; }
            public decimal Quantity { get; set; }
            public decimal? UnitCost { get; set; }
    
            [MaxLength(100)]
            public string? BatchNumber { get; set; }
    
            /// <summary>اگر قطعه سریال‌دار است، ارجاع به Asset (یا InventoryItem در فاز بعد).</summary>
            public int? SerialAssetId { get; set; }
    
            // ===== انبار (در فاز بعد به انتیتی متصل می‌شود) =====
            public int? WarehouseId { get; set; }
            public int? StockTransactionId { get; set; }
    
            [MaxLength(500)]
            public string? Remarks { get; set; }
    
            // ===== روابط =====
            public virtual WorkOrderEntity? WorkOrder { get; set; }
            public virtual MaintenanceActivityResultEntity? MaintenanceActivityResult { get; set; }
            public virtual CatalogEntity Catalog { get; set; } = null!;
            public virtual AssetEntity? SerialAsset { get; set; }
        }

    // ------------------------------------------------------------
    //  منبع: MaintenancePersonnelUsageEntity.cs
    // ------------------------------------------------------------
    public class MaintenancePersonnelUsageEntity : BaseEntity
        {
            // ===== مالکیت (فقط یکی) =====
            public int? WorkOrderId { get; set; }
            public int? MaintenanceActivityResultId { get; set; }
    
            // ===== اطلاعات پرسنل =====
            public int UserId { get; set; }
    
            /// <summary>SystemEnumTypes.CrewRole.</summary>
            public int? RoleId { get; set; }
    
            public decimal? HoursWorked { get; set; }
            public decimal? OvertimeHours { get; set; }
            public decimal? HourlyRate { get; set; }
    
            [MaxLength(500)]
            public string? Notes { get; set; }
    
            // ===== روابط =====
            public virtual WorkOrderEntity? WorkOrder { get; set; }
            public virtual MaintenanceActivityResultEntity? MaintenanceActivityResult { get; set; }
            public virtual UserEntity User { get; set; } = null!;
            public virtual SystemEnumEntity? Role { get; set; }
        }

    // ------------------------------------------------------------
    //  منبع: MaintenanceRequirementEntity.cs
    // ------------------------------------------------------------
    public class MaintenanceRequirementEntity : BaseEntity
        {
            public int MaintenanceActivityId { get; set; }
    
            /// <summary>SystemEnumTypes.RequirementType (Permit / HSE / GasTest / JSA / ...).</summary>
            public int RequirementTypeId { get; set; }
    
            /// <summary>نوع پرمیت در صورت RequirementType = Permit (SystemEnumTypes.PermitType).</summary>
            public int? PermitTypeId { get; set; }
    
            /// <summary>نوع مجوز HSE در صورت RequirementType = HSE (SystemEnumTypes.HSEClearanceType).</summary>
            public int? HSEClearanceTypeId { get; set; }
    
            public bool IsMandatory { get; set; } = true;
    
            [MaxLength(500)]
            public string? Condition { get; set; }
    
            public int? ValidityHours { get; set; }
            public int? DefaultExpiryHours { get; set; }
    
            // ===== الزامات همراه =====
            public bool RequiresGasTest { get; set; }
            public bool RequiresFireWatch { get; set; }
            public bool RequiresStandbyPerson { get; set; }
            public bool RequiresRescuePlan { get; set; }
            public bool RequiresJSA { get; set; }
    
            /// <summary>SystemEnumTypes.RiskLevel.</summary>
            public int? RiskLevelId { get; set; }
    
            [MaxLength(1000)]
            public string? Notes { get; set; }
    
            public int Priority { get; set; }
            public bool IsActive { get; set; } = true;
    
            // ===== روابط =====
            public virtual MaintenanceActivityEntity Activity { get; set; } = null!;
            public virtual SystemEnumEntity RequirementType { get; set; } = null!;
            public virtual SystemEnumEntity? PermitType { get; set; }
            public virtual SystemEnumEntity? HSEClearanceType { get; set; }
            public virtual SystemEnumEntity? RiskLevel { get; set; }
        }

    // ------------------------------------------------------------
    //  منبع: MaterialRequisitionEntity.cs
    // ------------------------------------------------------------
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
            public int StatusId { get; set; }            // SystemEnumTypes.RequisitionStatus
            public int PriorityId { get; set; }          // SystemEnumTypes.RequisitionPriority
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
            public virtual SystemEnumEntity Status { get; set; } = null!;
            public virtual SystemEnumEntity Priority { get; set; } = null!;
            public virtual CostCenterEntity? CostCenter { get; set; }
            public virtual ICollection<MaterialRequisitionItemEntity> Items { get; set; } = new List<MaterialRequisitionItemEntity>();
            public virtual ICollection<StockDocumentEntity> IssuedDocuments { get; set; } = new List<StockDocumentEntity>();
    
            // رابطه چندبه‌چند با PurchaseRequisition
            public virtual ICollection<PurchaseRequisitionMaterialRequisitionEntity> PurchaseRequisitionLinks { get; set; } = new List<PurchaseRequisitionMaterialRequisitionEntity>();
        }

    // ------------------------------------------------------------
    //  منبع: MaterialRequisitionItemEntity.cs
    // ------------------------------------------------------------
    public class MaterialRequisitionItemEntity : BaseEntity
        {
            public int MaterialRequisitionId { get; set; }
            public int CatalogId { get; set; }
    
            public decimal QuantityRequested { get; set; }
            public decimal QuantityApproved { get; set; }
            public decimal QuantityIssued { get; set; }
    
            public string? UnitOfMeasure { get; set; }
            public string? Remarks { get; set; }
    
            public virtual MaterialRequisitionEntity Requisition { get; set; } = null!;
            public virtual CatalogEntity Catalog { get; set; } = null!;
        }

    // ------------------------------------------------------------
    //  منبع: PurchaseRequisitionEntity.cs
    // ------------------------------------------------------------
    public class PurchaseRequisitionEntity : BaseEntity, IOwnedByUnit
        {
            public string PurchaseRequisitionNumber { get; set; } = string.Empty;
            public DateTime RequisitionDate { get; set; } = DateTime.UtcNow;
    
            public int RequesterId { get; set; }
    
            // ===== مالکیت (IOwnedByUnit) =====
            /// <summary>واحد مالک سند؛ پیش‌فرض: واحد اصلی کاربر ثبت‌کننده. دید سند از همین واحد می‌آید.</summary>
            public int? OwnerOrgUnitId { get; set; }
            public int StatusId { get; set; }            // SystemEnumTypes.PurchaseRequisitionStatus
            public int PriorityId { get; set; }          // SystemEnumTypes.RequisitionPriority
    
            public int PurposeId { get; set; }           // SystemEnumTypes.PurchaseRequisitionPurpose (Restock / FulfillRequisition)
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
            public virtual SystemEnumEntity Status { get; set; } = null!;
            public virtual SystemEnumEntity Priority { get; set; } = null!;
            public virtual SystemEnumEntity Purpose { get; set; } = null!;
            public virtual StockDocumentEntity? ReceivedDocument { get; set; }
    
            public virtual ICollection<PurchaseRequisitionItemEntity> Items { get; set; } = new List<PurchaseRequisitionItemEntity>();
            public virtual ICollection<PurchaseRequisitionMaterialRequisitionEntity> MaterialRequisitionLinks { get; set; } = new List<PurchaseRequisitionMaterialRequisitionEntity>();
        }

    // ------------------------------------------------------------
    //  منبع: PurchaseRequisitionItemEntity.cs
    // ------------------------------------------------------------
    public class PurchaseRequisitionItemEntity : BaseEntity
        {
            public int PurchaseRequisitionId { get; set; }
            public int CatalogId { get; set; }
    
            public decimal Quantity { get; set; }
            public decimal EstimatedUnitCost { get; set; }
            public string? UnitOfMeasure { get; set; }
            public string? Remarks { get; set; }
    
            public virtual PurchaseRequisitionEntity Requisition { get; set; } = null!;
            public virtual CatalogEntity Catalog { get; set; } = null!;
        }

    // ------------------------------------------------------------
    //  منبع: PurchaseRequisitionMaterialRequisitionEntity.cs
    // ------------------------------------------------------------
    public class PurchaseRequisitionMaterialRequisitionEntity : BaseEntity
        {
            public int PurchaseRequisitionId { get; set; }
            public int MaterialRequisitionId { get; set; }
    
            public decimal QuantityAllocated { get; set; }
            public string? Remarks { get; set; }
    
            public virtual PurchaseRequisitionEntity PurchaseRequisition { get; set; } = null!;
            public virtual MaterialRequisitionEntity MaterialRequisition { get; set; } = null!;
        }

    // ------------------------------------------------------------
    //  منبع: OAuth2AuthorizationCodeEntity.cs
    // ------------------------------------------------------------
    public class OAuth2AuthorizationCodeEntity : BaseEntity<int>
        {
            public string Code { get; set; } = string.Empty;
            public string ClientId { get; set; } = string.Empty;
            public int UserId { get; set; }
            public string RedirectUri { get; set; } = string.Empty;
            public string Scopes { get; set; } = string.Empty;
            public string? CodeChallenge { get; set; }
            public string? CodeChallengeMethod { get; set; }
            public DateTime ExpiresAt { get; set; }
            public bool IsUsed { get; set; }
            public DateTime? UsedAt { get; set; }
        }

    // ------------------------------------------------------------
    //  منبع: OAuth2ClientEntity.cs
    // ------------------------------------------------------------
    public class OAuth2ClientEntity : BaseEntity<int>
        {
            public string ClientId { get; set; } = string.Empty;
            public string ClientSecretHash { get; set; } = string.Empty;
            public string Name { get; set; } = string.Empty;
            public string? Description { get; set; }
            public string RedirectUris { get; set; } = string.Empty;
            public string AllowedGrantTypes { get; set; } = "authorization_code,refresh_token";
            public string AllowedScopes { get; set; } = "read,write";
            public bool RequirePkce { get; set; } = true;
            public bool IsActive { get; set; } = true;
            public int? AccessTokenLifetimeMinutes { get; set; }
            public int? RefreshTokenLifetimeDays { get; set; }
        }

    // ------------------------------------------------------------
    //  منبع: OAuth2RefreshTokenEntity.cs
    // ------------------------------------------------------------
    public class OAuth2RefreshTokenEntity : BaseEntity<int>
        {
            public string TokenHash { get; set; } = string.Empty;
            public string ClientId { get; set; } = string.Empty;
            public int? UserId { get; set; }
            public string Scopes { get; set; } = string.Empty;
            public DateTime ExpiresAt { get; set; }
            public bool IsRevoked { get; set; }
            public DateTime? RevokedAt { get; set; }
            public string? IpAddress { get; set; }
            public string? UserAgent { get; set; }
            public string? Platform { get; set; }
            public string? Browser { get; set; }
            public string? DeviceType { get; set; }
            public DateTime? LastUsedAt { get; set; }
        }

    // ------------------------------------------------------------
    //  منبع: RoleEntity.cs
    // ------------------------------------------------------------
    public class RoleEntity : IdentityRole<int>
        {
            [Required]
            [StringLength(100)]
            public string Description { get; set; } = string.Empty;
    
            public virtual ICollection<UserAccessEntity> UserAccesses { get; set; } = new List<UserAccessEntity>();
        }

    // ------------------------------------------------------------
    //  منبع: RoleSystemClaimEntity.cs
    // ------------------------------------------------------------
    public class RoleSystemClaimEntity : BaseEntity
        {
            public int RoleId { get; set; }
            public int SystemClaimId { get; set; }
    
            public virtual RoleEntity Role { get; set; } = null!;
            public virtual SystemClaimEntity SystemClaim { get; set; } = null!;
        }

    // ------------------------------------------------------------
    //  منبع: SystemClaimEntity.cs
    // ------------------------------------------------------------
    public class SystemClaimEntity : BaseEntity
        {
            public int Code { get; set; }
    
            [Required]
            [MaxLength(50)]
            public string Name { get; set; } = string.Empty;
    
            [MaxLength(50)]
            public string? Title { get; set; }
    
            [MaxLength(200)]
            public string? Description { get; set; }
    
            public virtual ICollection<RoleSystemClaimEntity> RoleSystemClaims { get; set; } = new List<RoleSystemClaimEntity>();
            public virtual ICollection<UserAccessEntity> UserAccesses { get; set; } = new List<UserAccessEntity>();
        }

    // ------------------------------------------------------------
    //  منبع: UserAccessEntity.cs
    // ------------------------------------------------------------
    public class UserAccessEntity : BaseEntity
        {
            public int UserId { get; set; }
    
            /// <summary>نقش (فقط یکی از RoleId / SystemClaimId)</summary>
            public int? RoleId { get; set; }
    
            /// <summary>ادعای مستقیم (فقط یکی از RoleId / SystemClaimId)</summary>
            public int? SystemClaimId { get; set; }
    
            public DateTime? FromDate { get; set; }
            public DateTime? ToDate { get; set; }
    
            // ⭐ دامنه
            /// <summary>نوع دامنه. Global = بدون محدودیت</summary>
            public AccessScopeType ScopeType { get; set; } = AccessScopeType.Global;
    
            /// <summary>شناسهٔ دامنه؛ برای Global باید null باشد، برای بقیه الزامی</summary>
            public int? ScopeId { get; set; }
    
            /// <summary>فقط برای ScopeType = OrgUnit: زیرمجموعه‌های واحد هم شامل شوند</summary>
            public bool IncludeChildren { get; set; } = true;
    
            /// <summary>
            /// محدودکنندهٔ اختیاری «نوع دارایی» (SystemEnum از EntryType) برای تقاطع «واحد × نوع».
            /// مثال: مسئول IT واحد A → ScopeType=OrgUnit, ScopeId=A, EntryTypeId=1005 (اقلام اختصاصی).
            /// فقط با ScopeType ∈ {Global, OrgUnit, AssetCategory} معتبر است.
            /// </summary>
            public int? EntryTypeId { get; set; }
    
            public virtual UserEntity User { get; set; } = null!;
            public virtual RoleEntity? Role { get; set; }
            public virtual SystemClaimEntity? SystemClaim { get; set; }
            public virtual SystemEnumEntity? EntryType { get; set; }
        }
    
        /// <summary>
        /// نوع دامنهٔ یک سطر دسترسی (UserAccess). مقدار پیش‌فرض Global است تا ردیف‌های موجود سراسری بمانند.
        /// </summary>
        public enum AccessScopeType
        {
            /// <summary>سراسری (ScopeId باید null باشد)</summary>
            Global = 0,
            /// <summary>واحد سازمانی (ScopeId = OrganizationUnit.Id؛ با IncludeChildren زیرمجموعه‌ها هم شامل می‌شوند)</summary>
            OrgUnit = 1,
            /// <summary>نوع ورودی کاتالوگ (ScopeId = SystemEnum از EntryType، مثل 1005 = اقلام اختصاصی/IT)</summary>
            EntryType = 2,
            /// <summary>دستهٔ کاتالوگ (ScopeId = CatalogCategory.Id)</summary>
            AssetCategory = 3,
            /// <summary>یک دارایی مشخص (ScopeId = Asset.Id) — مناسب دسترسی موقت پیمانکار/تیم دیگر</summary>
            Asset = 4,
            /// <summary>یک انبار (ScopeId = Warehouse.Id)</summary>
            Warehouse = 5,
            /// <summary>یک نوع گزارش فعالیت (ScopeId = ActivityReportType.Id)</summary>
            ReportType = 6,
            /// <summary>یک آیتم کاتالوگ مشخص (ScopeId = Catalog.Id) — برای دیدن آیتم‌های Restricted</summary>
            Catalog = 7
        }

    // ------------------------------------------------------------
    //  منبع: UserEntity.cs
    // ------------------------------------------------------------
    public class UserEntity : IdentityUser<int>, IAuditable, ISoftDelete
        {
            /// <summary>
            /// کلید خارجی به People
            /// </summary>
            public int? PeopleId { get; set; }
            public AuthenticationType AuthenticationType { get; set; } = AuthenticationType.Database;
            public bool IsActive { get; set; } = true;
    
            public DateTime? LastLogin { get; set; }
    
            // توکن رفرش برای چرخش توکن
            public string? RefreshToken { get; set; }
            public DateTime? RefreshTokenExpiry { get; set; }
    
            // فیلدهای حسابرسی
            public DateTime CreateDate { get; set; } = DateTime.UtcNow;
            public int CreatedBy { get; set; } = 0;
            public DateTime? ModifyDate { get; set; }
            public int? ModifiedBy { get; set; }
    
            // حذف نرم
            public bool IsDeleted { get; set; } = false;
    
            // روابط
            public virtual PeopleEntity? People { get; set; }
            public virtual ICollection<UserAccessEntity> UserAccesses { get; set; } = new List<UserAccessEntity>();
        }

    // ------------------------------------------------------------
    //  منبع: UserOrganizationUnitEntity.cs
    // ------------------------------------------------------------
    public class UserOrganizationUnitEntity : BaseEntity
        {
            public int UserId { get; set; }
            public int OrganizationUnitId { get; set; }
    
            /// <summary>واحد اصلی کاربر</summary>
            public bool IsPrimary { get; set; }
    
            public DateTime? FromDate { get; set; }
            public DateTime? ToDate { get; set; }
    
            public virtual UserEntity User { get; set; } = null!;
            public virtual OrganizationUnitEntity OrganizationUnit { get; set; } = null!;
        }

    // ------------------------------------------------------------
    //  منبع: CommentEntity.cs
    // ------------------------------------------------------------
    public class CommentEntity : BaseEntity
        {
            /// <summary>
            /// نوع موجودیت مرجع (از SystemEnumTypes.EntityType)
            /// </summary>
            public int ReferenceTypeId { get; set; }
    
            /// <summary>
            /// شناسه موجودیت مرجع
            /// </summary>
            public int ReferenceId { get; set; }
    
            /// <summary>
            /// متن نظر یا توضیح
            /// </summary>
            public string Comment { get; set; } = string.Empty;
    
            /// <summary>
            /// لیست شناسه‌های پیوست‌ها (آپلود شده در AttachmentEntity)
            /// </summary>
            public bool HasAttachments { get; set; } = false;
    
            /// <summary>
            /// آیا نظر داخلی است (فقط برای کاربران خاص قابل مشاهده است)؟
            /// </summary>
            public bool IsInternal { get; set; } = false;
    
            /// <summary>
            /// آیا این نظر یک اقدام رسمی گردش کار است؟ (در غیر این صورت غیررسمی)
            /// </summary>
            public bool IsWorkflowAction { get; set; } = false;
    
            /// <summary>
            /// متادیتای اضافی (JSON) برای ذخیره اطلاعات ساختاریافته (مانند مدل کالا، نقشه، مشخصات فنی)
            /// </summary>
            public string? MetadataJson { get; set; }
    
            // روابط
            public virtual SystemEnumEntity ReferenceType { get; set; } = null!;
            public virtual ICollection<AttachmentEntity> Attachments { get; set; } = new List<AttachmentEntity>();
        }

    // ------------------------------------------------------------
    //  منبع: TicketEntity.cs
    // ------------------------------------------------------------
    public class TicketEntity : BaseEntity, IOwnedByUnit
        {
            public string Title { get; set; } = string.Empty;
            public string Description { get; set; } = string.Empty;
    
            public int CategoryId { get; set; }          // SystemEnumTypes.TicketCategory
            public int PriorityId { get; set; }          // SystemEnumTypes.TicketPriority
            public int StatusId { get; set; }            // SystemEnumTypes.TicketStatus
    
            public DateTime? DueDate { get; set; }
    
            public int? AssignedToId { get; set; }
            public int? AssetId { get; set; }
            public int? CatalogId { get; set; }
    
            public string? Location { get; set; }        // مکان خرابی
            public int? WorkOrderId { get; set; }        // ارجاع به WorkOrder
    
            public string? Resolution { get; set; }
            public DateTime? ResolvedDate { get; set; }
            public DateTime? ClosedDate { get; set; }
    
            // ===== مالکیت (IOwnedByUnit) =====
            /// <summary>واحد مالک سند؛ پیش‌فرض: واحد اصلی کاربر ثبت‌کننده. دید سند از همین واحد می‌آید.</summary>
            public int? OwnerOrgUnitId { get; set; }
    
            public int? CreatedById { get; set; }
            public int? WorkflowInstanceId { get; set; }
            public virtual WorkflowInstanceEntity? WorkflowInstance { get; set; }
            public virtual OrganizationUnitEntity? OwnerOrgUnit { get; set; }
            public virtual SystemEnumEntity Category { get; set; } = null!;
            public virtual SystemEnumEntity Priority { get; set; } = null!;
            public virtual SystemEnumEntity Status { get; set; } = null!;
            public virtual UserEntity? AssignedTo { get; set; }
            public virtual AssetEntity? Asset { get; set; }
            public virtual CatalogEntity? Catalog { get; set; }
            public virtual WorkOrderEntity? WorkOrder { get; set; }
    
            public virtual ICollection<CommentEntity> Comments { get; set; } = new List<CommentEntity>();
            public virtual ICollection<AttachmentEntity> Attachments { get; set; } = new List<AttachmentEntity>();
        }

    // ------------------------------------------------------------
    //  منبع: InventoryBalanceEntity.cs
    // ------------------------------------------------------------
    public class InventoryBalanceEntity : BaseEntity
        {
            public int CatalogId { get; set; }
            public int WarehouseId { get; set; }
            public int? LocationId { get; set; }
    
            public string? BatchNumber { get; set; }
            public string? LotNumber { get; set; }
            public DateTime? ExpiryDate { get; set; }
            public DateTime? ManufactureDate { get; set; }
            public int? AssetId { get; set; }          // برای کالاهای سریالی
    
            public decimal QuantityOnHand { get; set; }
            public decimal QuantityReserved { get; set; }
            public decimal QuantityInTransit { get; set; }
    
            public decimal UnitCost { get; set; }
            public string? CostMethod { get; set; }    // FIFO, LIFO, Average
    
            public DateTime LastReceiptDate { get; set; }
            public DateTime LastIssueDate { get; set; }
            public DateTime LastCountDate { get; set; }
    
            [NotMapped]
            public decimal QuantityAvailable => QuantityOnHand - QuantityReserved;
    
            [NotMapped]
            public decimal TotalValue => QuantityOnHand * UnitCost;
    
            public virtual CatalogEntity Catalog { get; set; } = null!;
            public virtual WarehouseEntity Warehouse { get; set; } = null!;
            public virtual LocationEntity? StorageLocation { get; set; }
            public virtual AssetEntity? Asset { get; set; }
        }

    // ------------------------------------------------------------
    //  منبع: PhysicalInventoryEntity.cs
    // ------------------------------------------------------------
    public class PhysicalInventoryEntity : BaseEntity
        {
            public string CountNumber { get; set; } = string.Empty;
            public DateTime CountDate { get; set; }
            public int WarehouseId { get; set; }
            public int? LocationId { get; set; }
    
            public int CountTypeId { get; set; }        // SystemEnumTypes.InventoryCountType
            public DateTime? ScheduledDate { get; set; }
            public int? FiscalYearId { get; set; }
    
            public int StatusId { get; set; }           // SystemEnumTypes.InventoryCountStatus
    
            public int CountById { get; set; }
            public string? CountByName { get; set; }
            public int? VerifiedById { get; set; }
            public string? VerifiedByName { get; set; }
            public int? ApprovedById { get; set; }
            public string? ApprovedByName { get; set; }
    
            public int TotalItemsCounted { get; set; }
            public int ItemsWithVariance { get; set; }
            public decimal TotalVarianceValue { get; set; }
            public decimal VariancePercentage { get; set; }
            public bool IsBlindCount { get; set; } = false;
    
            public DateTime? StartedDate { get; set; }
            public DateTime? CompletedDate { get; set; }
            public DateTime? VerifiedDate { get; set; }
            public DateTime? ApprovedDate { get; set; }
            public DateTime? PostedDate { get; set; }
    
            public bool FreezeStockMovements { get; set; } = false;
            public DateTime? FreezeStartDate { get; set; }
            public DateTime? FreezeEndDate { get; set; }
            public DateTime? CutoffDateTime { get; set; }
            public int? LastTransactionId { get; set; }
    
            public string? Remarks { get; set; }
            public string? Conclusion { get; set; }
            public string? AttachmentIds { get; set; }
    
            public virtual WarehouseEntity Warehouse { get; set; } = null!;
            public virtual LocationEntity? Location { get; set; }
            public virtual FiscalYearEntity? FiscalYear { get; set; }
            public virtual SystemEnumEntity CountType { get; set; } = null!;
            public virtual SystemEnumEntity Status { get; set; } = null!;
            public virtual ICollection<PhysicalInventoryItemEntity> Items { get; set; } = new List<PhysicalInventoryItemEntity>();
        }

    // ------------------------------------------------------------
    //  منبع: PhysicalInventoryItemEntity.cs
    // ------------------------------------------------------------
    public class PhysicalInventoryItemEntity : BaseEntity
        {
            public int PhysicalInventoryId { get; set; }
            public int CatalogId { get; set; }
            public int InventoryBalanceId { get; set; }
            public int? StorageLocationId { get; set; }
    
            public string? BatchNumber { get; set; }
            public string? LotNumber { get; set; }
            public string? SerialNumbers { get; set; }
    
            public decimal SystemQuantity { get; set; }
            public decimal PhysicalQuantity { get; set; }
            public decimal UnitCost { get; set; }
    
            public bool IsRecounted { get; set; } = false;
            public int RecountNumber { get; set; } = 0;
            public decimal? OriginalCountQuantity { get; set; }
            public string? RecountReason { get; set; }
    
            public int? VarianceResolutionId { get; set; }   // SystemEnumTypes.VarianceResolution
            public string? VarianceExplanation { get; set; }
            public bool RequiresApproval { get; set; } = false;
            public bool IsApproved { get; set; } = false;
            public bool AdjustmentCreated { get; set; } = false;
            public int? StockAdjustmentDocumentId { get; set; }
    
            public DateTime? CountedDate { get; set; }
            public string? CountedBy { get; set; }
            public DateTime? VerifiedDate { get; set; }
            public string? VerifiedBy { get; set; }
    
            public int? ItemConditionId { get; set; }     // SystemEnumTypes.Condition
            public DateTime? ExpiryDate { get; set; }
            public string? Remarks { get; set; }
    
            [NotMapped] public decimal Variance => PhysicalQuantity - SystemQuantity;
            [NotMapped] public decimal VariancePercentage => SystemQuantity > 0 ? (Variance / SystemQuantity) * 100 : 0;
            [NotMapped] public decimal AbsoluteVariance => Math.Abs(Variance);
            [NotMapped] public decimal SystemValue => SystemQuantity * UnitCost;
            [NotMapped] public decimal PhysicalValue => PhysicalQuantity * UnitCost;
            [NotMapped] public decimal VarianceValue => Variance * UnitCost;
    
            public virtual PhysicalInventoryEntity PhysicalInventory { get; set; } = null!;
            public virtual CatalogEntity Catalog { get; set; } = null!;
            public virtual InventoryBalanceEntity InventoryBalance { get; set; } = null!;
            public virtual LocationEntity? StorageLocation { get; set; }
            public virtual StockDocumentEntity? StockAdjustmentDocument { get; set; }
            public virtual SystemEnumEntity? VarianceResolution { get; set; }
            public virtual SystemEnumEntity? ItemCondition { get; set; }
        }

    // ------------------------------------------------------------
    //  منبع: StockDocumentEntity.cs
    // ------------------------------------------------------------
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

    // ------------------------------------------------------------
    //  منبع: StockDocumentItemEntity.cs
    // ------------------------------------------------------------
    public class StockDocumentItemEntity : BaseEntity
        {
            public int StockDocumentId { get; set; }
            public int LineNumber { get; set; }
            public int CatalogId { get; set; }
    
            public decimal Quantity { get; set; }          // مثبت = رسید، منفی = حواله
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
    
            public int? InventoryBalanceId { get; set; }   // موجودی قبل از تغییر
    
            // برای رسید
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

    // ------------------------------------------------------------
    //  منبع: WarehouseEntity.cs
    // ------------------------------------------------------------
    public class WarehouseEntity : BaseEntity, IShareable
        {
            public string Code { get; set; } = string.Empty;
            public string Name { get; set; } = string.Empty;
            public string? Description { get; set; }
            public string? Address { get; set; }
            public string? City { get; set; }
            public string? State { get; set; }
            public string? ZipCode { get; set; }
            public string? Country { get; set; }
            public string? ContactPerson { get; set; }
            public string? Phone { get; set; }
            public string? Email { get; set; }
    
            public decimal TotalCapacity { get; set; }
            public decimal UsedCapacity { get; set; }
    
            public bool IsActive { get; set; } = true;
    
            public int WarehouseTypeId { get; set; }   // Main, Consignment, SubStore
            public int? ParentWarehouseId { get; set; } // برای انبارک
            /// <summary>⚠️ منسوخ‌شونده: رشتهٔ غیرقابل کوئری ("Project:123" / "Department:IT"). جایگزین: OwnerOrgUnitId</summary>
            public string? AssignedToEntity { get; set; }
    
            // ===== مالکیت و دید (IShareable) =====
            /// <summary>
            /// واحد مالک/نگهدارنده. برای Visibility ≠ Organization الزامی است (CK_{Table}_Visibility).
            /// برای سازمانی می‌تواند خالی (مرکزی) یا واحد مبدأ باشد.
            /// </summary>
            public int? OwnerOrgUnitId { get; set; }
    
            /// <summary>
            /// سازمانی (Organization) / اختصاصی واحد (Unit) / محدود (Restricted).
            /// تعریف یا تغییر به/از Organization فقط با claim «{Resource}.ManageShared».
            /// </summary>
            public VisibilityLevel Visibility { get; set; } = VisibilityLevel.Organization;
    
            /// <summary>آخرین تغییر سطح دید (ارتقا/تنزل) — برای حسابرسی</summary>
            public DateTime? VisibilityChangedDate { get; set; }
            public int? VisibilityChangedById { get; set; }
    
    
            public virtual SystemEnumEntity WarehouseType { get; set; } = null!;
            public virtual OrganizationUnitEntity? OwnerOrgUnit { get; set; }
            public virtual UserEntity? VisibilityChangedBy { get; set; }
            public virtual WarehouseEntity? ParentWarehouse { get; set; }
            public virtual ICollection<WarehouseEntity> ChildWarehouses { get; set; } = new List<WarehouseEntity>();
            public virtual ICollection<LocationEntity> Locations { get; set; } = new List<LocationEntity>();
            public virtual ICollection<InventoryBalanceEntity> InventoryBalances { get; set; } = new List<InventoryBalanceEntity>();
            public virtual ICollection<MemberEntity> Staff { get; set; } = new List<MemberEntity>();
        }

    // ------------------------------------------------------------
    //  منبع: WorkflowActionEntity.cs
    // ------------------------------------------------------------
    public class WorkflowActionEntity : BaseEntity
        {
            public int WorkflowTaskId { get; set; }
            public int ActionTypeId { get; set; }        // SystemEnumTypes.WorkflowActionType (Comment, RequestInfo, etc.)
            public int? ActionById { get; set; }
            public string? Comment { get; set; }
            public DateTime ActionDate { get; set; } = DateTime.UtcNow;
            public string? Metadata { get; set; }        // اطلاعات اضافی (JSON)
    
            public virtual WorkflowTaskEntity Task { get; set; } = null!;
            public virtual SystemEnumEntity ActionType { get; set; } = null!;
            public virtual UserEntity? ActionBy { get; set; }
        }

    // ------------------------------------------------------------
    //  منبع: WorkflowDefinitionEntity.cs
    // ------------------------------------------------------------
    public class WorkflowDefinitionEntity : BaseEntity
        {
            public string Name { get; set; } = string.Empty;
            public string Titke { get; set; } = string.Empty;
            public string? Description { get; set; }
            public int DocumentTypeId { get; set; }   // SystemEnumTypes.DocumentType
            public bool IsActive { get; set; } = true;
            public int? DefaultPriority { get; set; }
    
            // روابط
            public virtual SystemEnumEntity DocumentType { get; set; } = null!;
            public virtual ICollection<WorkflowStepEntity> Steps { get; set; } = new List<WorkflowStepEntity>();
            public virtual ICollection<WorkflowInstanceEntity> Instances { get; set; } = new List<WorkflowInstanceEntity>();
        }

    // ------------------------------------------------------------
    //  منبع: WorkflowInstanceEntity.cs
    // ------------------------------------------------------------
    public class WorkflowInstanceEntity : BaseEntity
        {
            public int WorkflowDefinitionId { get; set; }
            public int DocumentId { get; set; }
            public int DocumentTypeId { get; set; }          // نوع سند
            public int StatusId { get; set; }                // Running, Completed, Cancelled
            public DateTime? StartedDate { get; set; }
            public DateTime? CompletedDate { get; set; }
    
            // ارتباط با فرآیند والد (برای زنجیره‌ای کردن)
            public int? ParentWorkflowInstanceId { get; set; }
    
            // روابط
            public virtual WorkflowDefinitionEntity Definition { get; set; } = null!;
            public virtual SystemEnumEntity Status { get; set; } = null!;
            public virtual WorkflowInstanceEntity? ParentInstance { get; set; }
            public virtual ICollection<WorkflowInstanceEntity> ChildInstances { get; set; } = new List<WorkflowInstanceEntity>();
            public virtual ICollection<WorkflowTaskEntity> Tasks { get; set; } = new List<WorkflowTaskEntity>();
        }

    // ------------------------------------------------------------
    //  منبع: WorkflowStepEntity.cs
    // ------------------------------------------------------------
    public class WorkflowStepEntity : BaseEntity
        {
            public int WorkflowDefinitionId { get; set; }
            public string Name { get; set; } = string.Empty;
            public string? Description { get; set; }
            public int StepOrder { get; set; }          // ترتیب نمایش (برای گام‌های هم‌سطح)
    
            // خودارجاعی برای ساختار سلسله‌مراتبی (زیرگام‌ها)
            public int? ParentStepId { get; set; }
    
            // شرط ورود به این گام (اختیاری)
            public string? EntryCondition { get; set; } // مثلاً "Amount > 1000"
    
            // نقش/دسترسی مورد نیاز برای انجام این گام
            public int? RequiredRoleId { get; set; }
            public int? RequiredClaimId { get; set; }
    
            // آیا این گام موازی است؟ (چندین تسک همزمان)
            public bool IsParallel { get; set; } = false;
    
            // زمان انتظار برای تکمیل (ساعت)
            public int? TimeoutHours { get; set; }
    
            // روابط
            public virtual WorkflowDefinitionEntity Definition { get; set; } = null!;
            public virtual SystemEnumEntity? RequiredRole { get; set; }
            public virtual SystemEnumEntity? RequiredClaim { get; set; }
            public virtual WorkflowStepEntity? ParentStep { get; set; }
            public virtual ICollection<WorkflowStepEntity> ChildSteps { get; set; } = new List<WorkflowStepEntity>();
    
            // انتقال‌های شرطی از این گام
            public virtual ICollection<WorkflowTransitionEntity> Transitions { get; set; } = new List<WorkflowTransitionEntity>();
    
            // تسک‌های مربوط به این گام (در نمونه‌های در حال اجرا)
            public virtual ICollection<WorkflowTaskEntity> Tasks { get; set; } = new List<WorkflowTaskEntity>();
        }

    // ------------------------------------------------------------
    //  منبع: WorkflowTaskEntity.cs
    // ------------------------------------------------------------
    public class WorkflowTaskEntity : BaseEntity
        {
            public int WorkflowInstanceId { get; set; }
            public int WorkflowStepId { get; set; }
    
            public int StatusId { get; set; }                // Pending, InProgress, Completed, Skipped, Cancelled
            public DateTime? StartedDate { get; set; }
            public DateTime? CompletedDate { get; set; }
    
            // انتساب صریح
            public int? AssignedToId { get; set; }
    
            // نقش مورد نیاز برای انتساب غیرصریح (از Step گرفته می‌شود، اما برای سرعت کوئری ذخیره می‌شود)
            public int? RequiredRoleId { get; set; }
    
            // اطلاعات تکمیل (در صورت انجام)
            public int? ActionById { get; set; }
            public int? ActionTypeId { get; set; }
            public string? ActionComment { get; set; }
            public DateTime? ActionDate { get; set; }
    
            // خودارجاعی برای گام‌های موازی (زیرتسک‌ها)
            public int? ParentTaskId { get; set; }
    
            // روابط
            public virtual WorkflowInstanceEntity Instance { get; set; } = null!;
            public virtual WorkflowStepEntity Step { get; set; } = null!;
            public virtual SystemEnumEntity Status { get; set; } = null!;
            public virtual UserEntity? AssignedTo { get; set; }
            public virtual SystemEnumEntity? RequiredRole { get; set; }
            public virtual UserEntity? ActionBy { get; set; }
            public virtual SystemEnumEntity? ActionType { get; set; }
            public virtual WorkflowTaskEntity? ParentTask { get; set; }
            public virtual ICollection<WorkflowTaskEntity> ChildTasks { get; set; } = new List<WorkflowTaskEntity>();
    
            // اقدامات غیرتکمیل‌کننده (نظرات، درخواست اطلاعات)
            public virtual ICollection<WorkflowActionEntity> Actions { get; set; } = new List<WorkflowActionEntity>();
        }

    // ------------------------------------------------------------
    //  منبع: WorkflowTransitionEntity.cs
    // ------------------------------------------------------------
    public class WorkflowTransitionEntity : BaseEntity
        {
            public int FromStepId { get; set; }          // گام مبدأ
            public int? ToStepId { get; set; }           // گام مقصد (در صورت null، فرآیند پایان می‌یابد)
            public string? ConditionExpression { get; set; } // شرط انتقال (مثلاً "ActionType = 'Approved'")
            public int? Priority { get; set; }           // در صورت تطابق چند شرط، اولویت بالاتر انتخاب می‌شود
            public string? Label { get; set; }           // برچسب برای نمایش (مثلاً "تأیید", "رد")
    
            // روابط
            public virtual WorkflowStepEntity FromStep { get; set; } = null!;
            public virtual WorkflowStepEntity? ToStep { get; set; }
        }

    // ------------------------------------------------------------
    //  منبع: WorkOrderEntity.cs
    // ------------------------------------------------------------
    public class WorkOrderEntity : BaseEntity, IOwnedByUnit
        {
            // ===== اطلاعات پایه =====
            public string WorkOrderNumber { get; set; } = string.Empty;
            public string Title { get; set; } = string.Empty;
            public string Description { get; set; } = string.Empty;
    
            // ===== علت و نوع =====
            public int WorkOrderReasonId { get; set; }      // SystemEnumTypes.WorkOrderReason
            public int? MaintenanceTypeId { get; set; }     // SystemEnumTypes.MaintenanceType (اختیاری)
    
            // ===== ارجاعات =====
            public int? TicketId { get; set; }
            public int? AssetId { get; set; }
            public int? CatalogId { get; set; }
            /// <summary>⚠️ MaintenanceScheduleEntity در مدل فعلی وجود ندارد؛ فقط ستون نگه داشته شده (بدون navigation) تا داده از دست نرود. تصمیم: حذف ستون یا بازگرداندن انتیتی.</summary>
            public int? MaintenanceScheduleId { get; set; }
    
            // ===== اولویت و وضعیت =====
            public int PriorityId { get; set; }             // SystemEnumTypes.TicketPriority
            public int StatusId { get; set; }               // SystemEnumTypes.WorkOrderStatus
    
            // ===== زمان‌بندی =====
            public DateTime? ScheduledStart { get; set; }
            public DateTime? ScheduledEnd { get; set; }
            public DateTime? ActualStart { get; set; }
            public DateTime? ActualEnd { get; set; }
    
            // ===== شرایط قبل و بعد =====
            public int? ConditionBeforeId { get; set; }     // SystemEnumTypes.Condition
            public int? ConditionAfterId { get; set; }      // SystemEnumTypes.Condition
    
            // ===== اطلاعات تکمیلی =====
            public string? IssuesFound { get; set; }        // مشکلات یافت شده
            public string? WorkPerformed { get; set; }      // کار انجام شده
            public string? Notes { get; set; }
    
            // ===== مسئول =====
            public int? SupervisorId { get; set; }          // User
            public int? WorkflowInstanceId { get; set; }
    
            // ===== مالکیت (IOwnedByUnit) =====
            /// <summary>واحد مالک سند؛ پیش‌فرض: واحد اصلی کاربر ثبت‌کننده. دید سند از همین واحد می‌آید.</summary>
            public int? OwnerOrgUnitId { get; set; }
    
            // ===== روابط =====
            public virtual WorkflowInstanceEntity? WorkflowInstance { get; set; }
            public virtual SystemEnumEntity WorkOrderReason { get; set; } = null!;
            public virtual SystemEnumEntity? MaintenanceType { get; set; }
            public virtual SystemEnumEntity Priority { get; set; } = null!;
            public virtual SystemEnumEntity Status { get; set; } = null!;
            public virtual SystemEnumEntity? ConditionBefore { get; set; }
            public virtual SystemEnumEntity? ConditionAfter { get; set; }
    
            public virtual OrganizationUnitEntity? OwnerOrgUnit { get; set; }
            public virtual TicketEntity? Ticket { get; set; }
            public virtual AssetEntity? Asset { get; set; }
            public virtual CatalogEntity? Catalog { get; set; }
            public virtual UserEntity? Supervisor { get; set; }
    
            // ===== مجموعه‌ها =====
            public virtual ICollection<WorkOrderTaskEntity> Tasks { get; set; } = new List<WorkOrderTaskEntity>();
            public virtual ICollection<MaintenancePartUsageEntity> PartUsages { get; set; }
                = new List<MaintenancePartUsageEntity>();
            public virtual ICollection<MaintenancePersonnelUsageEntity> PersonnelUsages { get; set; }
                = new List<MaintenancePersonnelUsageEntity>();
            public virtual ICollection<AttachmentEntity> Attachments { get; set; } = new List<AttachmentEntity>();
            public virtual ICollection<StockDocumentEntity> StockDocuments { get; set; } = new List<StockDocumentEntity>();
            public virtual ICollection<HSEClearanceEntity> HSEClearances { get; set; } = new List<HSEClearanceEntity>();
        }

    // ------------------------------------------------------------
    //  منبع: WorkOrderTaskEntity.cs
    // ------------------------------------------------------------
    public class WorkOrderTaskEntity : BaseEntity
        {
            public int WorkOrderId { get; set; }
            public string Description { get; set; } = string.Empty;
    
            public int? AssignedToId { get; set; }
            public int StatusId { get; set; }            // SystemEnumTypes.WorkOrderTaskStatus
    
            public DateTime? ScheduledStart { get; set; }
            public DateTime? ScheduledEnd { get; set; }
            public DateTime? ActualStart { get; set; }
            public DateTime? ActualEnd { get; set; }
    
            public string? CompletionNotes { get; set; }
    
            public int? MaintenanceActivityResultId { get; set; }
    
            // ===== پیوند با فعالیت نگهداری (برای ایجاد خودکار نتیجه) =====
            public int? MaintenanceActivityId { get; set; }
    
            public virtual WorkOrderEntity WorkOrder { get; set; } = null!;
            public virtual UserEntity? AssignedTo { get; set; }
            public virtual SystemEnumEntity Status { get; set; } = null!;
            public virtual MaintenanceActivityResultEntity? MaintenanceActivityResult { get; set; }
            public virtual MaintenanceActivityEntity? MaintenanceActivity { get; set; }
            public virtual ICollection<StockDocumentEntity> StockDocuments { get; set; } = new List<StockDocumentEntity>();
        }

}

// ============================================================
//  Namespace: Core.Entities.ActivityReport
//  تعداد بلاک‌ها: 6
// ============================================================
namespace Core.Entities.ActivityReport
{
    // ------------------------------------------------------------
    //  منبع: ActivityReportAttributeAssignmentEntity.cs
    // ------------------------------------------------------------
    public class ActivityReportAttributeAssignmentEntity : BaseEntity
        {
            public int AttributeId { get; set; }
            public int ReportTypeId { get; set; }
            public int ScopeId { get; set; }
    
            // ===== تنظیمات نمایش و چیدمان (مخصوص این ترکیب) =====
            public string? DisplayGroup { get; set; }
            public int DisplayOrder { get; set; } = 0;
            public bool IsActive { get; set; } = true;
            public string? VisibilityConditionJson { get; set; }
            public string? Remarks { get; set; }
    
            [Range(1, 12)] public int GridCols { get; set; } = 6;
            [Range(1, 12)] public int GridRows { get; set; } = 1;
            public bool GridBreakBefore { get; set; } = false;
            public bool GridMobileFullWidth { get; set; } = true;
            public int GridOrder { get; set; } = 0;
    
            // ===== روابط =====
            public virtual ActivityReportAttributeEntity Attribute { get; set; } = null!;
            public virtual ActivityReportTypeEntity ReportType { get; set; } = null!;
            public virtual SystemEnumEntity Scope { get; set; } = null!;
        }

    // ------------------------------------------------------------
    //  منبع: ActivityReportAttributeEntity.cs
    // ------------------------------------------------------------
    public class ActivityReportAttributeEntity : BaseEntity
        {
            /// <summary>
            /// نوع نیازمندی (SystemEnumTypes.ReportRequirementType)
            /// 7011 = ReportField (فیلد پویا)
            /// 7012 = ReportActivity (فعالیت نگهداری)
            /// 7013 = AssetStatus (وضعیت تجهیز)
            /// 7014 = Visit (بازدید)
            /// </summary>
            public int RequirementTypeId { get; set; }
    
            // ===== مالکیت =====
            public int? AssetId { get; set; }
            public int? UnitNumber { get; set; }
            public int? DepartmentId { get; set; }
    
            // ===== اطلاعات پایه =====
            [Required, MaxLength(100)]
            public string AttributeKey { get; set; } = string.Empty;
    
            [Required, MaxLength(200)]
            public string Title { get; set; } = string.Empty;
    
            [MaxLength(1000)]
            public string? Description { get; set; }
    
            [MaxLength(50)]
            public string? Icon { get; set; }
    
            // ===== فیلد پویا =====
            public int? FieldTypeId { get; set; }        // SystemEnumTypes.ReportFieldType
            public string? DefaultValue { get; set; }
            public string? Unit { get; set; }
            public decimal? MinValue { get; set; }
            public decimal? MaxValue { get; set; }
            public decimal? Step { get; set; }
            public int? MaxLength { get; set; }
            public string? EnumTypeName { get; set; }
            public bool AllowMultipleValues { get; set; }
            public bool IsRequired { get; set; }
            public bool IsReadOnly { get; set; }
            public string? Placeholder { get; set; }
            public string? HelpText { get; set; }
    
            // ===== فعالیت/بازدید =====
            /// <summary>
            /// ارجاع به MaintenanceActivityEntity (اختیاری)
            /// اگر پر باشد، این Attribute یک فعالیت نگهداری یا یک بازدید مشخص است.
            /// برای فعالیت‌های نگهداری: RequirementTypeId = 7012
            /// برای بازدیدها: RequirementTypeId = 1511
            /// تشخیص اینکه این MaintenanceActivity یک بازدید است یا فعالیتِ جاری،
            /// از روی فیلد ActivityTypeId در MaintenanceActivityEntity انجام می‌شود:
            /// 5613 = بازدید (Visit)، 5617 = فعالیت نگهداری جاری (Ongoing Operation) و ...
            /// </summary>
            public int? MaintenanceActivityId { get; set; }
    
            public bool RequiresPerformedFlag { get; set; } = true;
            public bool RequiresNote { get; set; } = true;
            public bool RequiresDuration { get; set; } = false;
            public bool RequiresNumericValue { get; set; } = false;
            public bool RequiresTime { get; set; } = false;
            public bool RequiresDoer { get; set; } = false;
            public string? NumericFieldLabel { get; set; }
            public string? NumericFieldUnit { get; set; }
    
            // ===== تجهیز =====
            /// <summary>
            /// شناسه وضعیت والد مجاز (FK به SystemEnum)
            /// - اگر پر باشد، وضعیت‌های مجاز برای این Attribute،
            ///   همه Childهای این وضعیت والد هستند.
            /// - مثال: اگر AllowedStatusId = "AssetStatus" (والد) باشد،
            ///   وضعیت‌های مجاز شامل Available, CheckedOut, UnderRepair, ...
            /// - توجه: لیست دقیق وضعیت‌های مجاز هر دارایی از
            ///   AssetAttributeEntity خوانده می‌شود.
            /// </summary>
            public int? AllowedStatusId { get; set; }
    
            // ===== روابط =====
            public virtual SystemEnumEntity RequirementType { get; set; } = null!;
            public virtual SystemEnumEntity? FieldType { get; set; }
            public virtual SystemEnumEntity? AllowedStatus { get; set; }
            public virtual SystemEnumEntity? Department { get; set; }
            public virtual MaintenanceActivityEntity? MaintenanceActivity { get; set; }
            public virtual AssetEntity? Asset { get; set; }
    
            /// <summary>
            /// ⭐ انتساب‌های این Attribute به ترکیب‌های (ReportType, Scope)
            /// تنظیمات چیدمان و نمایش (DisplayOrder, GridCols, IsActive, ...) در هر
            /// انتساب به صورت مستقل ذخیره می‌شود.
            /// </summary>
            public virtual ICollection<ActivityReportAttributeAssignmentEntity> Assignments { get; set; }
                = new List<ActivityReportAttributeAssignmentEntity>();
    
            /// <summary>
            /// مقادیر ثبت‌شده در گزارش‌ها
            /// </summary>
            public virtual ICollection<ActivityReportAttributeValueEntity> Values { get; set; }
                = new List<ActivityReportAttributeValueEntity>();
    
            /// <summary>
            /// نتایج فعالیت‌ها
            /// </summary>
            public virtual ICollection<MaintenanceActivityResultEntity> ActivityResults { get; set; }
                = new List<MaintenanceActivityResultEntity>();
    
            /// <summary>
            /// تغییرات وضعیت دارایی
            /// </summary>
            public virtual ICollection<AssetStatusHistoryEntity> AssetStatuses { get; set; }
                = new List<AssetStatusHistoryEntity>();
    
            public virtual ICollection<MaintenanceChecklistAssignmentEntity> ChecklistAssignments { get; set; }
                = new List<MaintenanceChecklistAssignmentEntity>();
        }

    // ------------------------------------------------------------
    //  منبع: ActivityReportAttributeValueEntity.cs
    // ------------------------------------------------------------
    public class ActivityReportAttributeValueEntity : BaseEntity
        {
            /// <summary>
            /// گزارش اصلی
            /// </summary>
            public int ActivityReportId { get; set; }
    
            /// <summary>
            /// آیتم گزارش (اگر فیلد در سطح واحد/بخش باشد)
            /// اگر null باشد → فیلد در سطح گزارش است
            /// </summary>
            public int? ActivityReportItemId { get; set; }
    
            /// <summary>
            /// تعریف فیلد
            /// </summary>
            public int AttributeId { get; set; }
    
            // ===== مقادیر به تفکیک نوع =====
            public string? StringValue { get; set; }
            public decimal? NumericValue { get; set; }
            public bool? BooleanValue { get; set; }
            public DateTime? DateValue { get; set; }
            public TimeSpan? TimeValue { get; set; }
            public string? JsonValue { get; set; }
    
            /// <summary>
            /// توضیحات تکمیلی
            /// </summary>
            public string? Note { get; set; }
    
            // ===== روابط =====
            public virtual ActivityReportEntity ActivityReport { get; set; } = null!;
            public virtual ActivityReportItemEntity? ActivityReportItem { get; set; }
            public virtual ActivityReportAttributeEntity Attribute { get; set; } = null!;
            public virtual ICollection<MaintenanceChecklistResultEntity> ChecklistResults { get; set; }
                = new List<MaintenanceChecklistResultEntity>();
        }

    // ------------------------------------------------------------
    //  منبع: ActivityReportEntity.cs
    // ------------------------------------------------------------
    public class ActivityReportEntity : BaseEntity, IOwnedByUnit
        {
            // ===== نوع گزارش =====
            /// <summary>
            /// نوع گزارش (FK به ActivityReportTypeEntity)
            /// </summary>
            public int? ReportTypeId { get; set; }
    
            /// <summary>
            /// بخش مرتبط (SystemEnumTypes.HotelDepartment)
            /// </summary>
            public int? DepartmentId { get; set; }
    
            // ===== مالکیت (IOwnedByUnit) =====
            /// <summary>واحد مالک سند؛ پیش‌فرض: واحد اصلی کاربر ثبت‌کننده. دید سند از همین واحد می‌آید.</summary>
            public int? OwnerOrgUnitId { get; set; }
    
            // ===== اطلاعات شیفت =====
            public int ShiftId { get; set; }
            public int? ShiftTypeId { get; set; }
    
            [ForeignKey(nameof(ShiftEngineerId))]
            public int ShiftEngineerId { get; set; }
    
            public DateTime ReportDate { get; set; } = DateTime.UtcNow;
            public string WorkReport { get; set; } = string.Empty;
            public string NextShiftRemarks { get; set; } = string.Empty;
            public string? Summary { get; set; }
    
            // ⚠️ MealCount و OutsideCalls حذف شدند (به AttributeValue منتقل شدند)
    
            // ===== وضعیت تأیید =====
            public bool IsApproved { get; set; } = false;
            public DateTime? ApprovedDate { get; set; }
            public int? ApprovedById { get; set; }
    
            // ===== روابط =====
            public virtual ActivityReportTypeEntity? ReportType { get; set; }
            public virtual OrganizationUnitEntity? OwnerOrgUnit { get; set; }
            public virtual SystemEnumEntity? Department { get; set; }
            public virtual SystemEnumEntity ShiftType { get; set; } = null!;
            [ForeignKey("ShiftId")]
            public virtual SystemEnumEntity Shift { get; set; } = null!;
            [ForeignKey("ShiftEngineerId")]
            public virtual UserEntity ShiftEngineer { get; set; } = null!;
            public virtual UserEntity? ApprovedBy { get; set; }
    
            /// <summary>
            /// آیتم‌های گزارش (یک رکورد برای هر واحد/بخش)
            /// </summary>
            public virtual ICollection<ActivityReportItemEntity> ReportItems { get; set; }
                = new List<ActivityReportItemEntity>();
    
            /// <summary>
            /// مقادیر فیلدهای پویا (سطح گزارش)
            /// </summary>
            public virtual ICollection<ActivityReportAttributeValueEntity> AttributeValues { get; set; }
                = new List<ActivityReportAttributeValueEntity>();
    
            /// <summary>
            /// نتایج فعالیت‌ها (سطح گزارش - شامل بازدیدها)
            /// </summary>
            public virtual ICollection<MaintenanceActivityResultEntity> ActivityResults { get; set; }
                = new List<MaintenanceActivityResultEntity>();
    
            /// <summary>
            /// تغییرات وضعیت دارایی‌ها
            /// </summary>
            public virtual ICollection<AssetStatusHistoryEntity> AssetStatuses { get; set; }
                = new List<AssetStatusHistoryEntity>();
    
            /// <summary>
            /// پیوست‌های گزارش
            /// </summary>
            public virtual ICollection<AttachmentEntity> Attachments { get; set; }
                = new List<AttachmentEntity>();
        }

    // ------------------------------------------------------------
    //  منبع: ActivityReportItemEntity.cs
    // ------------------------------------------------------------
    public class ActivityReportItemEntity : BaseEntity
        {
            public int ActivityReportId { get; set; }
    
            /// <summary>
            /// شماره واحد/بخش
            /// </summary>
            public int UnitNumber { get; set; }
    
            /// <summary>
            /// بخش مرتبط (SystemEnumTypes.Department)
            /// </summary>
            public int? DepartmentId { get; set; }
    
            /// <summary>
            /// شماره طبقه (اختیاری)
            /// </summary>
            public int? FloorNumber { get; set; }
    
            /// <summary>
            /// توضیحات کلی واحد
            /// </summary>
            public string? GeneralNote { get; set; }
    
            // ===== روابط =====
            public virtual ActivityReportEntity ActivityReport { get; set; } = null!;
            public virtual SystemEnumEntity? Department { get; set; }
    
            /// <summary>
            /// مقادیر فیلدهای پویا این آیتم (سطح واحد)
            /// </summary>
            public virtual ICollection<ActivityReportAttributeValueEntity> AttributeValues { get; set; }
                = new List<ActivityReportAttributeValueEntity>();
    
            /// <summary>
            /// نتایج فعالیت‌های این آیتم
            /// </summary>
            public virtual ICollection<MaintenanceActivityResultEntity> ActivityResults { get; set; }
                = new List<MaintenanceActivityResultEntity>();
    
            /// <summary>
            /// تغییرات وضعیت دارایی‌های این واحد
            /// </summary>
            public virtual ICollection<AssetStatusHistoryEntity> AssetStatuses { get; set; }
                = new List<AssetStatusHistoryEntity>();
        }

    // ------------------------------------------------------------
    //  منبع: ActivityReportTypeEntity.cs
    // ------------------------------------------------------------
    public class ActivityReportTypeEntity : BaseEntity
        {
            /// <summary>
            /// کلید یکتا (مثلاً "OperationDaily", "HousekeepingDaily")
            /// </summary>
            [Required, MaxLength(100)]
            public string TypeKey { get; set; } = string.Empty;
    
            /// <summary>
            /// عنوان نمایشی
            /// </summary>
            [Required, MaxLength(200)]
            public string Title { get; set; } = string.Empty;
    
            [MaxLength(1000)]
            public string? Description { get; set; }
    
            [MaxLength(50)]
            public string? Icon { get; set; }
    
            /// <summary>
            /// بخش مرتبط (اختیاری) - SystemEnumTypes.HotelDepartment
            /// </summary>
            public int? DepartmentId { get; set; }
    
            /// <summary>
            /// آیا این گزارش نیاز به تأیید دارد؟
            /// </summary>
            public bool RequiresApproval { get; set; } = true;
    
            /// <summary>
            /// ارجاع به SystemClaimEntity برای کنترل دسترسی
            /// کاربران فقط گزارش‌هایی را می‌بینند که مجوز آن را دارند
            /// </summary>
            public int? PermissionId { get; set; }
    
            public bool IsActive { get; set; } = true;
            public int DisplayOrder { get; set; }
    
            // ===== روابط =====
            public virtual SystemEnumEntity? Department { get; set; }
            public virtual SystemClaimEntity? Permission { get; set; }
    
            /// <summary>
            /// گزارش‌های این نوع
            /// </summary>
            public virtual ICollection<ActivityReportEntity> Reports { get; set; }
                = new List<ActivityReportEntity>();
    
            /// <summary>
            /// انتساب‌های Attribute به این نوع گزارش (چند-به-چند از طریق ActivityReportAttributeAssignments)
            /// </summary>
            public virtual ICollection<ActivityReportAttributeAssignmentEntity> AttributeAssignments { get; set; }
                = new List<ActivityReportAttributeAssignmentEntity>();
        }

}

// ============================================================
//  Namespace: Core.Entities.Asset
//  تعداد بلاک‌ها: 1
// ============================================================
namespace Core.Entities.Asset
{
    // ------------------------------------------------------------
    //  منبع: AssetComponentEntity.cs
    // ------------------------------------------------------------
    public class AssetComponentEntity : BaseEntity
        {
            /// <summary>کلید خارجی به دارایی اصلی</summary>
            public int ParentAssetId { get; set; }
    
            /// <summary>نوع قطعه (کاتالوگ یا زیردارایی)</summary>
            public AssetComponentType ComponentType { get; set; }
    
            /// <summary>شناسه کاتالوگ (در صورت انتخاب از کاتالوگ)</summary>
            public int? CatalogItemId { get; set; }
    
            /// <summary>شناسه زیردارایی (در صورت انتخاب دارایی)</summary>
            public int? ChildAssetId { get; set; }
    
            /// <summary>تعداد (فقط برای قطعات کاتالوگی معنا دارد)</summary>
            public int Quantity { get; set; } = 1;
    
            public string? Notes { get; set; }
    
            // ===== روابط =====
            [ForeignKey(nameof(ParentAssetId))]
            public virtual AssetEntity ParentAsset { get; set; } = null!;
    
            [ForeignKey(nameof(CatalogItemId))]
            public virtual CatalogEntity? CatalogItem { get; set; }
    
            [ForeignKey(nameof(ChildAssetId))]
            public virtual AssetEntity? ChildAsset { get; set; }
        }
    
        public enum AssetComponentType
        {
            [Display(Name = "کاتالوگ")]
            CatalogItem = 1,
    
            [Display(Name = "دارایی")]
            SubAsset = 2
        }

}

// ============================================================
//  Namespace: Core.Entities.Catalog
//  تعداد بلاک‌ها: 1
// ============================================================
namespace Core.Entities.Catalog
{
    // ------------------------------------------------------------
    //  منبع: CatalogCodeSequenceEntity.cs
    // ------------------------------------------------------------
    public class CatalogCodeSequenceEntity : BaseEntity
        {
            /// <summary>null = توالی سراسری (واحد کدینگ سازمان)</summary>
            public int? OrganizationUnitId { get; set; }
    
            [Required, MaxLength(20)]
            public string Prefix { get; set; } = string.Empty;
    
            public int LastNumber { get; set; }
    
            /// <summary>تعداد ارقام شمارنده (مثلاً 6 → 000123)</summary>
            public int Padding { get; set; } = 6;
    
            [Timestamp]
            public byte[]? RowVersion { get; set; }
    
            public virtual OrganizationUnitEntity? OrganizationUnit { get; set; }
        }

}

// ============================================================
//  Namespace: Core.Entities.Common
//  تعداد بلاک‌ها: 1
// ============================================================
namespace Core.Entities.Common
{
    // ------------------------------------------------------------
    //  منبع: Enums.cs
    // ------------------------------------------------------------
    internal class Enums
        {
        }

}

// ============================================================
//  Namespace: Core.Entities.Maintenance
//  تعداد بلاک‌ها: 1
// ============================================================
namespace Core.Entities.Maintenance
{
    // ------------------------------------------------------------
    //  منبع: MaintenanceEventTypeEntity.cs
    // ------------------------------------------------------------
    public class MaintenanceEventTypeEntity : BaseEntity
        {
            [Required, MaxLength(50)]
            public string Code { get; set; } = string.Empty;
    
            [Required, MaxLength(200)]
            public string Title { get; set; } = string.Empty;
    
            public string? Description { get; set; }
    
            /// <summary>آیا این رویداد یک «خرابی» است یا صرفاً Condition؟</summary>
            public bool IsFailure { get; set; }
    
            /// <summary>SystemEnumTypes.FailureCategory (Mechanical/Electrical/Instrumentation/...).</summary>
            public int? FailureCategoryId { get; set; }
    
            /// <summary>SystemEnumTypes.Severity.</summary>
            public int? SeverityId { get; set; }
    
            public bool IsActive { get; set; } = true;
    
            // ===== روابط =====
            public virtual SystemEnumEntity? FailureCategory { get; set; }
            public virtual SystemEnumEntity? Severity { get; set; }
        }

}

