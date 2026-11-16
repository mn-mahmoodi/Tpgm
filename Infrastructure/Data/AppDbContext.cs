using Application.Interfaces.Common;
using Core.Entities;
using Core.Entities.ActivityReport;
using Core.Entities.Asset;
using Core.Entities.Maintenance;
using Core.Interfaces;
using Infrastructure.Data.Configurations;
using Infrastructure.Data.Seed;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Infrastructure.Data
{
    public class AppDbContext : IdentityDbContext<UserEntity, RoleEntity, int>
    {
        private readonly ICurrentUserService _currentUserService;

        public AppDbContext(DbContextOptions<AppDbContext> options, ICurrentUserService currentUserService)
            : base(options)
        {
            _currentUserService = currentUserService;
        }

        // ===== DbSet =====
        //Asset
        public DbSet<AssetEntity> Assets => Set<AssetEntity>();
        public DbSet<AssetLocationHistoryEntity> AssetLocationHistories { get; set; }
        public DbSet<AssetAttributeEntity> AssetAttributes => Set<AssetAttributeEntity>();
        public DbSet<AssetTransactionEntity> AssetTransactions => Set<AssetTransactionEntity>();
        public DbSet<AssetStatusHistoryEntity> AssetStatuses => Set<AssetStatusHistoryEntity>();
        public DbSet<AssetTaggingEntity> AssetTags => Set<AssetTaggingEntity>();
        public DbSet<AssetComponentEntity> AssetComponents { get; set; }
        //Catalog
        public DbSet<CatalogCategoryEntity> CatalogCategories => Set<CatalogCategoryEntity>();
        public DbSet<CatalogEntity> Catalogs => Set<CatalogEntity>();
        public DbSet<CatalogAttributeValueEntity> CatalogAttributeValues => Set<CatalogAttributeValueEntity>();
        //Common
        public DbSet<AttachmentEntity> Attachments => Set<AttachmentEntity>();
        public DbSet<AttributeEntity> Attributes => Set<AttributeEntity>();
        public DbSet<CostCenterEntity> CostCenters => Set<CostCenterEntity>();
        public DbSet<FiscalYearEntity> FiscalYears => Set<FiscalYearEntity>();
        public DbSet<LocationEntity> Locations => Set<LocationEntity>();
        public DbSet<PeopleEntity> People => Set<PeopleEntity>();
        public DbSet<SystemEnumEntity> SystemEnums => Set<SystemEnumEntity>();
        public DbSet<OrganizationUnitEntity> OrganizationUnits => Set<OrganizationUnitEntity>();
        public DbSet<UserOrganizationUnitEntity> UserOrganizationUnits => Set<UserOrganizationUnitEntity>();
        //HSE
        public DbSet<HSEAssessmentEntity> HSEAssessments => Set<HSEAssessmentEntity>();
        public DbSet<HSERecordEntity> HSERecords => Set<HSERecordEntity>();
        public DbSet<HSEClearanceEntity> HSEClearances => Set<HSEClearanceEntity>();

        //Maintenance
        public DbSet<MaintenanceActivityEntity> MaintenanceActivities => Set<MaintenanceActivityEntity>();
        public DbSet<MaintenanceActivityAssignmentEntity> MaintenanceActivityAssignments => Set<MaintenanceActivityAssignmentEntity>();
        public DbSet<MaintenanceEventTypeEntity> MaintenanceEventTypes { get; set; }
        public DbSet<MaintenanceRequirementEntity> MaintenanceRequirements { get; set; }
        public DbSet<MaintenanceChecklistAssignmentEntity> MaintenanceChecklistAssignments { get; set; }
        public DbSet<MaintenanceChecklistEntity> MaintenanceChecklists { get; set; }
        public DbSet<MaintenanceChecklistResultEntity> MaintenanceChecklistResults { get; set; }
        //ActivityReport
        public DbSet<ActivityReportAttributeEntity> ActivityReportAttributes => Set<ActivityReportAttributeEntity>();
        public DbSet<ActivityReportAttributeValueEntity> ActivityReportAttributeValues => Set<ActivityReportAttributeValueEntity>();
        public DbSet<ActivityReportTypeEntity> ActivityReportTypes => Set<ActivityReportTypeEntity>();
        public DbSet<ActivityReportEntity> ActivityReports => Set<ActivityReportEntity>();
        public DbSet<ActivityReportItemEntity> ActivityReportItems => Set<ActivityReportItemEntity>();
        //Requisition
        public DbSet<MaterialRequisitionEntity> MaterialRequisitions => Set<MaterialRequisitionEntity>();
        public DbSet<MaterialRequisitionItemEntity> MaterialRequisitionItems => Set<MaterialRequisitionItemEntity>();
        public DbSet<PurchaseRequisitionEntity> PurchaseRequisitions => Set<PurchaseRequisitionEntity>();
        public DbSet<PurchaseRequisitionItemEntity> PurchaseRequisitionItems => Set<PurchaseRequisitionItemEntity>();
        public DbSet<PurchaseRequisitionMaterialRequisitionEntity> PurchaseMaterialRequisitions => Set<PurchaseRequisitionMaterialRequisitionEntity>();
        //Security
        public DbSet<OAuth2AuthorizationCodeEntity> OAuth2AuthorizationCodes => Set<OAuth2AuthorizationCodeEntity>();
        public DbSet<OAuth2ClientEntity> OAuth2Clients => Set<OAuth2ClientEntity>();
        public DbSet<OAuth2RefreshTokenEntity> OAuth2RefreshTokens => Set<OAuth2RefreshTokenEntity>();
        public DbSet<RoleEntity> Roles => Set<RoleEntity>();
        public DbSet<RoleSystemClaimEntity> RoleSystemClaims => Set<RoleSystemClaimEntity>();
        public DbSet<SystemClaimEntity> SystemClaims => Set<SystemClaimEntity>();
        public DbSet<UserEntity> Users => Set<UserEntity>();
        public DbSet<UserAccessEntity> UserAccesses => Set<UserAccessEntity>();
        //Ticketing
        public DbSet<CommentEntity> Comments => Set<CommentEntity>();
        public DbSet<TicketEntity> Tickets => Set<TicketEntity>();
        //Warehouse
        public DbSet<InventoryBalanceEntity> InventoryBalances => Set<InventoryBalanceEntity>();
        public DbSet<PhysicalInventoryEntity> PhysicalInventories => Set<PhysicalInventoryEntity>();
        public DbSet<PhysicalInventoryItemEntity> PhysicalInventoryItems => Set<PhysicalInventoryItemEntity>();
        public DbSet<StockDocumentEntity> StockDocuments => Set<StockDocumentEntity>();
        public DbSet<StockDocumentItemEntity> StockDocumentItems => Set<StockDocumentItemEntity>();
        public DbSet<WarehouseEntity> Warehouses => Set<WarehouseEntity>();
        //WorkFlow
        public DbSet<WorkflowActionEntity> WorkflowActions => Set<WorkflowActionEntity>();
        public DbSet<WorkflowDefinitionEntity> WorkflowDefinitions => Set<WorkflowDefinitionEntity>();
        public DbSet<WorkflowInstanceEntity> WorkflowInstances => Set<WorkflowInstanceEntity>();
        public DbSet<WorkflowStepEntity> WorkflowSteps => Set<WorkflowStepEntity>();
        public DbSet<WorkflowTaskEntity> WorkflowTasks => Set<WorkflowTaskEntity>();
        public DbSet<WorkflowTransitionEntity> WorkflowTransitions => Set<WorkflowTransitionEntity>();
        //Workorder
        public DbSet<WorkOrderEntity> WorkOrders => Set<WorkOrderEntity>();
        public DbSet<WorkOrderTaskEntity> WorkOrderTasks => Set<WorkOrderTaskEntity>();
        //Library
        public DbSet<FineEntity> Fines => Set<FineEntity>();
        public DbSet<MemberEntity> Members => Set<MemberEntity>();
        public DbSet<ReservationEntity> Reservations => Set<ReservationEntity>();
        public DbSet<RenewalEntity> Renewals => Set<RenewalEntity>();
        public DbSet<BorrowingPolicyEntity> BorrowingPolicies => Set<BorrowingPolicyEntity>();

        //MaintenanceResult (Polymorphic)
        public DbSet<MaintenanceActivityResultEntity> MaintenanceActivityResults => Set<MaintenanceActivityResultEntity>();
        public DbSet<MaintenancePartUsageEntity> MaintenancePartUsages => Set<MaintenancePartUsageEntity>();
        public DbSet<MaintenancePersonnelUsageEntity> MaintenancePersonnelUsages => Set<MaintenancePersonnelUsageEntity>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.UseCollation("Persian_100_CI_AS");

            modelBuilder.Ignore<IdentityUserRole<int>>();
            modelBuilder.Ignore<IdentityUserClaim<int>>();
            modelBuilder.Ignore<IdentityRoleClaim<int>>();

            // ===== پیکربندی‌های موجود =====
            modelBuilder.ApplyConfiguration(new AssetConfiguration());
            modelBuilder.ApplyConfiguration(new AssetAttributeConfiguration());
            modelBuilder.ApplyConfiguration(new AssetStatusConfiguration());
            modelBuilder.ApplyConfiguration(new AssetTransactionConfiguration());
            modelBuilder.ApplyConfiguration(new AssetTaggingConfiguration());
            //Catalog
            modelBuilder.ApplyConfiguration(new CatalogCategoryConfiguration());
            modelBuilder.ApplyConfiguration(new CatalogConfiguration());
            modelBuilder.ApplyConfiguration(new CatalogAttributeValueConfiguration());
            //Common
            modelBuilder.ApplyConfiguration(new AttachmentConfiguration());
            modelBuilder.ApplyConfiguration(new AttributeConfiguration());
            modelBuilder.ApplyConfiguration(new CostCenterConfiguration());
            modelBuilder.ApplyConfiguration(new FiscalYearConfiguration());
            modelBuilder.ApplyConfiguration(new LocationConfiguration());           
            modelBuilder.ApplyConfiguration(new PeopleConfiguration());
            modelBuilder.ApplyConfiguration(new OrganizationUnitConfiguration());
            modelBuilder.ApplyConfiguration(new UserOrganizationUnitConfiguration());
            modelBuilder.ApplyConfiguration(new SystemEnumConfiguration());
            //HSE
            modelBuilder.ApplyConfiguration(new HSEAssessmentConfiguration());
            modelBuilder.ApplyConfiguration(new HSERecordConfiguration());
            modelBuilder.ApplyConfiguration(new HSEClearanceConfiguration());
            //Maintenance
            modelBuilder.ApplyConfiguration(new MaintenanceActivityConfiguration());
            modelBuilder.ApplyConfiguration(new MaintenanceActivityAssignmentConfiguration());
            modelBuilder.ApplyConfiguration(new MaintenanceActivityResultConfiguration());
            modelBuilder.ApplyConfiguration(new MaintenanceRequirementConfiguration());
            //ActivityReport
            modelBuilder.ApplyConfiguration(new ActivityReportConfiguration());
            modelBuilder.ApplyConfiguration(new ActivityReportItemConfiguration());
            modelBuilder.ApplyConfiguration(new ActivityReportAttributeConfiguration());
            //Requisition
            modelBuilder.ApplyConfiguration(new MaterialRequisitionConfiguration());
            modelBuilder.ApplyConfiguration(new MaterialRequisitionItemConfiguration());
            modelBuilder.ApplyConfiguration(new PurchaseRequisitionConfiguration());
            modelBuilder.ApplyConfiguration(new PurchaseRequisitionItemConfiguration());
            modelBuilder.ApplyConfiguration(new PurchaseMaterialRequisitionConfiguration());
            //Security
            modelBuilder.ApplyConfiguration(new OAuth2AuthorizationCodeConfiguration());
            modelBuilder.ApplyConfiguration(new OAuth2ClientConfiguration());
            modelBuilder.ApplyConfiguration(new OAuth2RefreshTokenConfiguration());
            modelBuilder.ApplyConfiguration(new RoleConfiguration());
            modelBuilder.ApplyConfiguration(new RoleSystemClaimConfiguration());
            modelBuilder.ApplyConfiguration(new SystemClaimConfiguration());
            modelBuilder.ApplyConfiguration(new UserConfiguration());
            modelBuilder.ApplyConfiguration(new UserAccessConfiguration());
            //Ticketing
            modelBuilder.ApplyConfiguration(new CommentConfiguration());
            modelBuilder.ApplyConfiguration(new TicketConfiguration());
            //Warehouse
            modelBuilder.ApplyConfiguration(new InventoryBalanceConfiguration());
            modelBuilder.ApplyConfiguration(new PhysicalInventoryConfiguration());
            modelBuilder.ApplyConfiguration(new PhysicalInventoryItemConfiguration());
            modelBuilder.ApplyConfiguration(new StockDocumentConfiguration());
            modelBuilder.ApplyConfiguration(new StockDocumentItemConfiguration());
            modelBuilder.ApplyConfiguration(new WarehouseConfiguration());
            //WorkFlow
            modelBuilder.ApplyConfiguration(new WorkflowActionConfiguration());
            modelBuilder.ApplyConfiguration(new WorkflowDefinitionConfiguration());
            modelBuilder.ApplyConfiguration(new WorkflowInstanceConfiguration());
            modelBuilder.ApplyConfiguration(new WorkflowStepConfiguration());
            modelBuilder.ApplyConfiguration(new WorkflowTaskConfiguration());
            modelBuilder.ApplyConfiguration(new WorkflowTransitionConfiguration());
            //Workorder
            modelBuilder.ApplyConfiguration(new WorkOrderConfiguration());
            modelBuilder.ApplyConfiguration(new WorkOrderTaskConfiguration());
            //Library
            modelBuilder.ApplyConfiguration(new FineConfiguration());
            modelBuilder.ApplyConfiguration(new MemberConfiguration());
            modelBuilder.ApplyConfiguration(new ReservationConfiguration());
            modelBuilder.ApplyConfiguration(new RenewalConfiguration());
            modelBuilder.ApplyConfiguration(new BorrowingPolicyConfiguration());


            // =====================================================================
            // ⭐ DynamicReport — RequirementType و FieldType حالا enum هستند
            //     (FK به SystemEnum حذف شد)
            // =====================================================================
            modelBuilder.Entity<ActivityReportAttributeEntity>(entity =>
            {
                entity.HasIndex(e => e.AttributeKey).IsUnique();

                // ⚠️ HasOne برای RequirementType و FieldType حذف شد — enum شدند
                //entity.HasOne(e => e.RequirementType).WithMany()
                //    .HasForeignKey(e => e.RequirementTypeId).OnDelete(DeleteBehavior.Restrict);
                //entity.HasOne(e => e.FieldType).WithMany()
                //    .HasForeignKey(e => e.FieldTypeId).OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.MaintenanceActivity).WithMany()
                    .HasForeignKey(e => e.MaintenanceActivityId).OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(e => e.StatusType).WithMany()
                    .HasForeignKey(e => e.StatusTypeId).OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Asset).WithMany()
                    .HasForeignKey(e => e.AssetId).OnDelete(DeleteBehavior.SetNull);
            });

            // ===== روابط چند-به-چند: Attribute ↔ (ReportType, Scope) با تنظیمات چیدمان =====
            modelBuilder.Entity<ActivityReportAttributeAssignmentEntity>(entity =>
            {
                entity.ToTable("ActivityReportAttributeAssignments");
                entity.HasIndex(e => new { e.AttributeId, e.ReportTypeId, e.ScopeId }).IsUnique();

                entity.HasOne(e => e.Attribute).WithMany(a => a.Assignments)
                    .HasForeignKey(e => e.AttributeId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(e => e.ReportType).WithMany(t => t.AttributeAssignments)
                    .HasForeignKey(e => e.ReportTypeId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(e => e.Scope).WithMany()
                    .HasForeignKey(e => e.ScopeId).OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<ActivityReportAttributeValueEntity>(entity =>
            {
                entity.HasIndex(e => new { e.ActivityReportId, e.AttributeId });
                entity.HasIndex(e => new { e.ActivityReportItemId, e.AttributeId });

                entity.HasOne(e => e.ActivityReport).WithMany(r => r.AttributeValues)
                    .HasForeignKey(e => e.ActivityReportId).OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.ActivityReportItem).WithMany(i => i.AttributeValues)
                    .HasForeignKey(e => e.ActivityReportItemId).OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Attribute).WithMany(a => a.Values)
                    .HasForeignKey(e => e.AttributeId).OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<ActivityReportTypeEntity>(entity =>
            {
                entity.HasIndex(e => e.TypeKey).IsUnique();

                entity.HasOne(e => e.Department).WithMany()
                    .HasForeignKey(e => e.DepartmentId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(e => e.Permission).WithMany()
                    .HasForeignKey(e => e.PermissionId).OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<ActivityReportEntity>(entity =>
            {
                entity.HasOne(e => e.ReportType).WithMany(r => r.Reports)
                    .HasForeignKey(e => e.ReportTypeId).OnDelete(DeleteBehavior.SetNull);
                // ⚠️ Shift و ShiftType حالا enum هستند — FK حذف شد
            });

            // =====================================================================
            // ⭐ AssetStatusHistoryEntity — Status/PreviousStatus/ChangeSourceType حالا enum
            // =====================================================================
            modelBuilder.Entity<AssetStatusHistoryEntity>(entity =>
            {
                // ⭐ ایندکس از ChangeSourceTypeId به ChangeSourceType تغییر کرد (enum → smallint)
                entity.HasIndex(e => new { e.ChangeSourceType, e.SourceId });

                entity.HasOne(e => e.Asset).WithMany(a => a.StatusHistory)
                    .HasForeignKey(e => e.AssetId).OnDelete(DeleteBehavior.Restrict);

                // ⚠️ HasOne برای Status, PreviousStatus, ChangeSourceType حذف شد — enum شدند
                //entity.HasOne(e => e.Status).WithMany()
                //    .HasForeignKey(e => e.StatusId).OnDelete(DeleteBehavior.Restrict);
                //entity.HasOne(e => e.PreviousStatus).WithMany()
                //    .HasForeignKey(e => e.PreviousStatusId).OnDelete(DeleteBehavior.Restrict);
                //entity.HasOne(e => e.ChangeSourceType).WithMany()
                //    .HasForeignKey(e => e.ChangeSourceTypeId).OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.ActivityReport).WithMany(r => r.AssetStatuses)
                    .HasForeignKey(e => e.ActivityReportId).OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.ActivityReportItem).WithMany(i => i.AssetStatuses)
                    .HasForeignKey(e => e.ActivityReportItemId).OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Attribute).WithMany(a => a.AssetStatuses)
                    .HasForeignKey(e => e.AttributeId).OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(e => e.ChangedBy).WithMany()
                    .HasForeignKey(e => e.ChangedById).OnDelete(DeleteBehavior.SetNull);
            });

            // =====================================================================
            // ⭐ AssetComponentEntity — نام واقعی FK: CatalogId (نه CatalogItemId)
            // =====================================================================
            modelBuilder.Entity<AssetComponentEntity>(entity =>
            {
                entity.HasOne(e => e.ParentAsset)
                      .WithMany(a => a.Components)
                      .HasForeignKey(e => e.ParentAssetId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Catalog)
                      .WithMany()
                      .HasForeignKey(e => e.CatalogId)         // ⭐ تغییر یافت
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.ChildAsset)
                      .WithMany()
                      .HasForeignKey(e => e.ChildAssetId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // ⭐ رابطه انتساب با دارایی
            modelBuilder.Entity<MaintenanceActivityAssignmentEntity>()
                .HasOne(m => m.Asset)
                .WithMany(a => a.MaintenanceActivities)
                .HasForeignKey(m => m.AssetId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<MaintenanceActivityAssignmentEntity>()
                .HasOne(m => m.MaintenanceActivity)
                .WithMany(a => a.Assignments)
                .HasForeignKey(m => m.MaintenanceActivityId);

            // =====================================================================
            // ⭐ MaintenanceActivityResultEntity — SourceType و ResultStatus حالا enum
            // =====================================================================
            modelBuilder.Entity<MaintenanceActivityResultEntity>(entity =>
            {
                entity.HasIndex(e => new { e.MaintenanceActivityId, e.StartTime });
                entity.HasIndex(e => new { e.AssetId, e.StartTime });
                entity.HasIndex(e => new { e.ResultStatus, e.StartTime });   // ⭐ از ResultStatusId
                entity.HasIndex(e => new { e.SourceType, e.SourceId });      // ⭐ از SourceTypeId
                entity.HasIndex(e => e.AttributeId);

                entity.HasOne(e => e.MaintenanceActivity)
                    .WithMany(a => a.Results)
                    .HasForeignKey(e => e.MaintenanceActivityId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Asset).WithMany()
                    .HasForeignKey(e => e.AssetId).OnDelete(DeleteBehavior.SetNull);

                // ⚠️ HasOne برای SourceType و ResultStatus حذف شد — enum شدند
                //entity.HasOne(e => e.SourceType).WithMany()
                //    .HasForeignKey(e => e.SourceTypeId).OnDelete(DeleteBehavior.Restrict);
                //entity.HasOne(e => e.ResultStatus).WithMany()
                //    .HasForeignKey(e => e.ResultStatusId).OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.PerformedBy).WithMany()
                    .HasForeignKey(e => e.PerformedById).OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(e => e.VerifiedBy).WithMany()
                    .HasForeignKey(e => e.VerifiedById).OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Attribute).WithMany(a => a.ActivityResults)
                    .HasForeignKey(e => e.AttributeId).OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(e => e.AssetStatusHistory).WithMany()
                    .HasForeignKey(e => e.AssetStatusHistoryId).OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<MaintenancePartUsageEntity>(entity =>
            {
                entity.HasIndex(e => e.WorkOrderId);
                entity.HasIndex(e => e.MaintenanceActivityResultId);
                entity.HasIndex(e => e.CatalogId);

                entity.HasCheckConstraint(
                    "CK_MaintenancePartUsage_OneOwner",
                    "(CASE WHEN WorkOrderId IS NULL THEN 0 ELSE 1 END + " +
                    " CASE WHEN MaintenanceActivityResultId IS NULL THEN 0 ELSE 1 END) <= 1");

                entity.HasOne(e => e.WorkOrder).WithMany(w => w.PartUsages)
                    .HasForeignKey(e => e.WorkOrderId).OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.MaintenanceActivityResult).WithMany(r => r.PartUsages)
                    .HasForeignKey(e => e.MaintenanceActivityResultId).OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Catalog).WithMany()
                    .HasForeignKey(e => e.CatalogId).OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.SerialAsset).WithMany()
                    .HasForeignKey(e => e.SerialAssetId).OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<MaintenancePersonnelUsageEntity>(entity =>
            {
                entity.HasIndex(e => e.WorkOrderId);
                entity.HasIndex(e => e.MaintenanceActivityResultId);
                entity.HasIndex(e => e.UserId);

                entity.HasCheckConstraint(
                    "CK_MaintenancePersonnelUsage_OneOwner",
                    "(CASE WHEN WorkOrderId IS NULL THEN 0 ELSE 1 END + " +
                    " CASE WHEN MaintenanceActivityResultId IS NULL THEN 0 ELSE 1 END) <= 1");

                entity.HasOne(e => e.WorkOrder).WithMany(w => w.PersonnelUsages)
                    .HasForeignKey(e => e.WorkOrderId).OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.MaintenanceActivityResult).WithMany(r => r.PersonnelUsages)
                    .HasForeignKey(e => e.MaintenanceActivityResultId).OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.User).WithMany()
                    .HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Role).WithMany()
                    .HasForeignKey(e => e.RoleId).OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<WorkOrderTaskEntity>(entity =>
            {
                entity.HasOne(e => e.MaintenanceActivity).WithMany()
                    .HasForeignKey(e => e.MaintenanceActivityId).OnDelete(DeleteBehavior.SetNull);
                entity.HasOne(e => e.MaintenanceActivityResult).WithMany()
                    .HasForeignKey(e => e.MaintenanceActivityResultId).OnDelete(DeleteBehavior.SetNull);
            });

            //AssetLocationHistory
            modelBuilder.Entity<AssetLocationHistoryEntity>(entity =>
            {
                entity.HasOne(e => e.Asset)
                      .WithMany(a => a.LocationHistory)
                      .HasForeignKey(e => e.AssetId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Location)
                      .WithMany()
                      .HasForeignKey(e => e.LocationId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Holder)
                      .WithMany()
                      .HasForeignKey(e => e.HolderId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.ChangedBy)
                      .WithMany()
                      .HasForeignKey(e => e.ChangedById)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // ===== Seed Data for Maintenance and HSE =====
            //modelBuilder.SeedActivityReportAttributes();

            // =====================================================================
            // ⭐ (اختیاری، توصیه‌شده) — افزودن CHECK constraint خودکار + ستون محاسباتی {Prop}Name
            //    برای همه enumها. اگر فعال کنید، در migration بعدی این ستون‌ها اضافه می‌شوند.
            //    (فایل EnumModelBuilderExtensions.cs باید در پروژه باشد)
            // =====================================================================
            // modelBuilder.ApplyEnumConventions(addNameColumns: true);

            // =====================================================================
            // ⭐ پیکربندی خودکار کلیدهای خارجی CreatedBy و ModifiedBy برای همه انتیتی‌ها
            // =====================================================================
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                if (typeof(BaseEntity).IsAssignableFrom(entityType.ClrType) ||
                    (entityType.ClrType.BaseType != null &&
                     entityType.ClrType.BaseType.IsGenericType &&
                     entityType.ClrType.BaseType.GetGenericTypeDefinition() == typeof(BaseEntity<>)))
                {
                    var builder = modelBuilder.Entity(entityType.ClrType);

                    // رابطه CreatedByUser
                    builder.HasOne(typeof(UserEntity), nameof(BaseEntity.CreatedBy))
                           .WithMany()
                           .HasForeignKey(nameof(BaseEntity.CreatedById)) // ⭐ اصلاح شد
                           .OnDelete(DeleteBehavior.Restrict);

                    // رابطه ModifiedByUser
                    builder.HasOne(typeof(UserEntity), nameof(BaseEntity.ModifiedBy))
                           .WithMany()
                           .HasForeignKey(nameof(BaseEntity.ModifiedById)) // ⭐ اصلاح شد
                           .OnDelete(DeleteBehavior.Restrict);
                }
            }
            // ===== فیلتر نرم‌حذف برای همه موجودیت‌ها =====
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                if (//entityType.ClrType == typeof(UserEntity) ||
                    //entityType.ClrType == typeof(RoleEntity) ||
                    entityType.ClrType == typeof(IdentityUserRole<int>) ||
                    entityType.ClrType == typeof(IdentityUserLogin<int>) ||
                    entityType.ClrType == typeof(IdentityUserToken<int>))
                {
                    continue;
                }

                if (typeof(ISoftDelete).IsAssignableFrom(entityType.ClrType))
                {
                    var parameter = Expression.Parameter(entityType.ClrType, "e");
                    var property = Expression.Property(parameter, "IsDeleted");
                    var condition = Expression.Equal(property, Expression.Constant(false));
                    var lambda = Expression.Lambda(condition, parameter);

                    var entityBuilder = modelBuilder.Entity(entityType.ClrType);
                    var hasQueryFilterMethod = entityBuilder.GetType()
                        .GetMethod("HasQueryFilter", new[] { typeof(LambdaExpression) });

                    hasQueryFilterMethod?.Invoke(entityBuilder, new[] { lambda });
                }
            }
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            UpdateAuditFields();
            return await base.SaveChangesAsync(cancellationToken);
        }

        private void UpdateAuditFields()
        {
            var entries = ChangeTracker.Entries()
                .Where(e => e.Entity is IAuditable &&
                           (e.State == EntityState.Added || e.State == EntityState.Modified));

            var currentTime = DateTime.UtcNow;

            foreach (var entry in entries)
            {
                var entity = (IAuditable)entry.Entity;

                if (entry.State == EntityState.Added)
                {
                    entity.CreateDate = currentTime;
                    entity.CreatedById = _currentUserService.UserId;
                }
                else
                {
                    entity.ModifyDate = currentTime;
                    entity.ModifiedById = _currentUserService.UserId;
                }
            }
        }
    }
}