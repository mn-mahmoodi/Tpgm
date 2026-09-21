using Application.Interfaces.Common;
using Core.Entities;
using Core.Interfaces;
using Infrastructure.Data.Configurations;
using Infrastructure.Data.SeedData;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using System.Security.Cryptography.X509Certificates;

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
        public DbSet<AssetAttributeEntity> AssetAttributes => Set<AssetAttributeEntity>();
        public DbSet<AssetTransactionEntity> AssetTransactions => Set<AssetTransactionEntity>();
        public DbSet<AssetTaggingEntity> AssetTags => Set<AssetTaggingEntity>();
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
        //HSE
        public DbSet<HSEAssessmentEntity> HSEAssessments => Set<HSEAssessmentEntity>();
        public DbSet<HSERecordEntity> HSERecords => Set<HSERecordEntity>();
        public DbSet<HSEClearanceEntity> HSEClearances => Set<HSEClearanceEntity>();
        //Maintenance
        public DbSet<MaintenanceActivityEntity> MaintenanceActivities => Set<MaintenanceActivityEntity>();
        public DbSet<MaintenanceChecklistItemEntity> MaintenanceChecklistItems => Set<MaintenanceChecklistItemEntity>();
        public DbSet<MaintenanceChecklistResultEntity> MaintenanceChecklistResults => Set<MaintenanceChecklistResultEntity>();
        public DbSet<MaintenanceHSERequirementEntity> MaintenanceHSERequirements => Set<MaintenanceHSERequirementEntity>();
        public DbSet<MaintenancePermitRequirementEntity> MaintenancePermitRequirements => Set<MaintenancePermitRequirementEntity>();
        public DbSet<MaintenanceScheduleAssetEntity> MaintenanceScheduleAssets => Set<MaintenanceScheduleAssetEntity>();
        public DbSet<MaintenanceScheduleEntity> MaintenanceSchedules => Set<MaintenanceScheduleEntity>();
        public DbSet<IsolationCertificateEntity> IsolationCertificates => Set<IsolationCertificateEntity>();
        //OperationReport
        public DbSet<EquipmentStatusEntity> EquipmentStatus => Set<EquipmentStatusEntity>();
        public DbSet<OperationReportAttributeEntity> OperationReportAttributes => Set<OperationReportAttributeEntity>();
        public DbSet<OperationReportEntity> OperationReports => Set<OperationReportEntity>();
        public DbSet<OperationReportItemEntity> OperationReportItems => Set<OperationReportItemEntity>();
        public DbSet<OperationVisitEntity> OperationVisits => Set<OperationVisitEntity>();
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
        public DbSet<UserSystemClaimEntity> UserSystemClaims => Set<UserSystemClaimEntity>();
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
        public DbSet<WorkOrderPartEntity> WorkOrderParts => Set<WorkOrderPartEntity>();
        public DbSet<WorkOrderPersonnelEntity> WorkOrderPersonnel => Set<WorkOrderPersonnelEntity>();
        public DbSet<WorkOrderTaskEntity> WorkOrderTasks => Set<WorkOrderTaskEntity>();
        //Library
        public DbSet<FineEntity> Fines => Set<FineEntity>();
        public DbSet<MemberEntity> Members => Set<MemberEntity>();
        public DbSet<ReservationEntity> Reservations => Set<ReservationEntity>();
        public DbSet<RenewalEntity> Renewals => Set<RenewalEntity>();
        public DbSet<BorrowingPolicyEntity> BorrowingPolicies => Set<BorrowingPolicyEntity>();
        //DynamicReport
        public DbSet<ReportFieldDefinitionEntity> ReportFieldDefinitions => Set<ReportFieldDefinitionEntity>();
        public DbSet<ReportFieldValueEntity> ReportFieldValues => Set<ReportFieldValueEntity>();
        public DbSet<ReportActivityDefinitionEntity> ReportActivityDefinitions => Set<ReportActivityDefinitionEntity>();
        public DbSet<ReportActivityResultEntity> ReportActivityResults => Set<ReportActivityResultEntity>();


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
            modelBuilder.ApplyConfiguration(new SystemEnumConfiguration());
            //HSE
            modelBuilder.ApplyConfiguration(new HSEAssessmentConfiguration());
            modelBuilder.ApplyConfiguration(new HSERecordConfiguration());
            modelBuilder.ApplyConfiguration(new HSEClearanceConfiguration());
            //Maintenance
            modelBuilder.ApplyConfiguration(new MaintenanceActivityConfiguration());
            modelBuilder.ApplyConfiguration(new MaintenanceChecklistItemConfiguration());
            modelBuilder.ApplyConfiguration(new MaintenanceChecklistResultConfiguration());
            modelBuilder.ApplyConfiguration(new MaintenanceHSERequirementConfiguration());
            modelBuilder.ApplyConfiguration(new MaintenanceScheduleAssetConfiguration());
            modelBuilder.ApplyConfiguration(new MaintenanceScheduleConfiguration());
            modelBuilder.ApplyConfiguration(new MaintenancePermitRequirementConfiguration());
            modelBuilder.ApplyConfiguration(new IsolationCertificateConfiguration());
            //OperationReport
            modelBuilder.ApplyConfiguration(new EquipmentStatusConfiguration());
            modelBuilder.ApplyConfiguration(new OperationReportConfiguration());
            modelBuilder.ApplyConfiguration(new OperationReportItemConfiguration());
            modelBuilder.ApplyConfiguration(new OperationVisitConfiguration());
            modelBuilder.ApplyConfiguration(new OperationReportAttributeConfiguration());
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
            modelBuilder.ApplyConfiguration(new UserSystemClaimConfiguration());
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
            modelBuilder.ApplyConfiguration(new WorkOrderPartConfiguration());
            modelBuilder.ApplyConfiguration(new WorkOrderPersonnelConfiguration());
            modelBuilder.ApplyConfiguration(new WorkOrderTaskConfiguration());
            //Library
            modelBuilder.ApplyConfiguration(new FineConfiguration());
            modelBuilder.ApplyConfiguration(new MemberConfiguration());
            modelBuilder.ApplyConfiguration(new ReservationConfiguration());
            modelBuilder.ApplyConfiguration(new RenewalConfiguration());
            modelBuilder.ApplyConfiguration(new BorrowingPolicyConfiguration());
            //DynamicReport
            modelBuilder.Entity<ReportFieldDefinitionEntity>(entity =>
            {
                entity.HasIndex(e => e.FieldKey).IsUnique();
                entity.HasIndex(e => new { e.ScopeId, e.UnitNumber, e.IsActive });
                entity.Property(e => e.FieldKey).HasMaxLength(100).IsRequired();
                entity.Property(e => e.Title).HasMaxLength(200).IsRequired();
                entity.HasOne(e => e.FieldType).WithMany().HasForeignKey(e => e.FieldTypeId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(e => e.Scope).WithMany().HasForeignKey(e => e.ScopeId).OnDelete(DeleteBehavior.Restrict);
            });
            modelBuilder.Entity<ReportFieldValueEntity>(entity =>
            {
                entity.HasIndex(e => new { e.OperationReportId, e.FieldDefinitionId });
                entity.HasIndex(e => new { e.OperationReportItemId, e.FieldDefinitionId });
                entity.HasOne(e => e.OperationReport).WithMany(r => r.DynamicFieldValues).HasForeignKey(e => e.OperationReportId).OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(e => e.OperationReportItem).WithMany(i => i.DynamicFieldValues).HasForeignKey(e => e.OperationReportItemId).OnDelete(DeleteBehavior.NoAction);
                entity.HasOne(e => e.FieldDefinition).WithMany(d => d.Values).HasForeignKey(e => e.FieldDefinitionId).OnDelete(DeleteBehavior.Restrict);
            });
            modelBuilder.Entity<ReportActivityDefinitionEntity>(entity =>
            {
                entity.HasIndex(e => e.ActivityKey).IsUnique();
                entity.Property(e => e.ActivityKey).HasMaxLength(100).IsRequired();
                entity.Property(e => e.Title).HasMaxLength(200).IsRequired();
                entity.HasOne(e => e.ActivityType).WithMany().HasForeignKey(e => e.ActivityTypeId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(e => e.Scope).WithMany().HasForeignKey(e => e.ScopeId).OnDelete(DeleteBehavior.Restrict);
            });
            modelBuilder.Entity<ReportActivityResultEntity>(entity =>
            {
                entity.HasIndex(e => new { e.OperationReportId, e.ActivityDefinitionId });
                entity.HasOne(e => e.OperationReport).WithMany(r => r.DynamicActivities).HasForeignKey(e => e.OperationReportId).OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(e => e.OperationReportItem).WithMany(i => i.DynamicActivities).HasForeignKey(e => e.OperationReportItemId).OnDelete(DeleteBehavior.NoAction);
                entity.HasOne(e => e.ActivityDefinition).WithMany(d => d.Results).HasForeignKey(e => e.ActivityDefinitionId).OnDelete(DeleteBehavior.Restrict);
            });

            // ===== Seed Data for Maintenance and HSE =====
            modelBuilder.SeedMaintenanceAndHseData();


            // ===== فیلتر نرم‌حذف برای همه موجودیت‌ها =====
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                if (entityType.ClrType == typeof(UserEntity) ||
                    entityType.ClrType == typeof(RoleEntity) ||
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
                    entity.CreatedBy = _currentUserService.UserId;
                }
                else
                {
                    entity.ModifyDate = currentTime;
                    entity.ModifiedBy = _currentUserService.UserId;
                }
            }
        }
    }
}