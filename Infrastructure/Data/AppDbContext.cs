using Application.Interfaces.Common;
using Core.Entities;
using Core.Exceptions;
using Core.Interfaces;
using Infrastructure.Data.Configurations;
using Infrastructure.Data.Seed;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Infrastructure.Data;

public partial class AppDbContext : IdentityDbContext<UserEntity, RoleEntity, int>
{
    private readonly ICurrentUserService _currentUserService;

    public AppDbContext(DbContextOptions<AppDbContext> options, ICurrentUserService currentUserService)
        : base(options)
    {
        _currentUserService = currentUserService;
    }

    // ===== DbSet =====
    // Asset
    public DbSet<AssetEntity> Assets => Set<AssetEntity>();
    public DbSet<AssetLocationHistoryEntity> AssetLocationHistories => Set<AssetLocationHistoryEntity>();
    public DbSet<AssetAttributeEntity> AssetAttributes => Set<AssetAttributeEntity>();
    public DbSet<LoanTransactionEntity> LoanTransactions => Set<LoanTransactionEntity>();
    public DbSet<AssetStatusHistoryEntity> AssetStatusHistories => Set<AssetStatusHistoryEntity>();
    public DbSet<AssetTaggingEntity> AssetTags => Set<AssetTaggingEntity>();
    public DbSet<AssetComponentEntity> AssetComponents => Set<AssetComponentEntity>();

    // Catalog
    public DbSet<CatalogCategoryEntity> CatalogCategories => Set<CatalogCategoryEntity>();
    public DbSet<CatalogEntity> Catalogs => Set<CatalogEntity>();
    public DbSet<CatalogAttributeValueEntity> CatalogAttributeValues => Set<CatalogAttributeValueEntity>();

    // Common
    public DbSet<AttachmentEntity> Attachments => Set<AttachmentEntity>();
    public DbSet<AttributeEntity> Attributes => Set<AttributeEntity>();
    public DbSet<CostCenterEntity> CostCenters => Set<CostCenterEntity>();
    public DbSet<FiscalYearEntity> FiscalYears => Set<FiscalYearEntity>();
    public DbSet<LocationEntity> Locations => Set<LocationEntity>();
    public DbSet<PeopleEntity> People => Set<PeopleEntity>();
    public DbSet<SystemEnumEntity> SystemEnums => Set<SystemEnumEntity>();
    public DbSet<OrganizationUnitEntity> OrganizationUnits => Set<OrganizationUnitEntity>();
    public DbSet<UserOrganizationUnitEntity> UserOrganizationUnits => Set<UserOrganizationUnitEntity>();

    // HSE
    public DbSet<HSEAssessmentEntity> HSEAssessments => Set<HSEAssessmentEntity>();
    public DbSet<HSERecordEntity> HSERecords => Set<HSERecordEntity>();
    public DbSet<HSEClearanceEntity> HSEClearances => Set<HSEClearanceEntity>();

    // Maintenance
    public DbSet<MaintenanceActivityEntity> MaintenanceActivities => Set<MaintenanceActivityEntity>();
    public DbSet<MaintenanceActivityAssignmentEntity> MaintenanceActivityAssignments => Set<MaintenanceActivityAssignmentEntity>();
    public DbSet<MaintenanceEventTypeEntity> MaintenanceEventTypes => Set<MaintenanceEventTypeEntity>();
    public DbSet<MaintenanceRequirementEntity> MaintenanceRequirements => Set<MaintenanceRequirementEntity>();
    public DbSet<MaintenanceChecklistAssignmentEntity> MaintenanceChecklistAssignments => Set<MaintenanceChecklistAssignmentEntity>();
    public DbSet<MaintenanceChecklistEntity> MaintenanceChecklists => Set<MaintenanceChecklistEntity>();
    public DbSet<MaintenanceChecklistResultEntity> MaintenanceChecklistResults => Set<MaintenanceChecklistResultEntity>();

    // ActivityReport
    public DbSet<ActivityReportAttributeEntity> ActivityReportAttributes => Set<ActivityReportAttributeEntity>();
    public DbSet<ActivityReportAttributeValueEntity> ActivityReportAttributeValues => Set<ActivityReportAttributeValueEntity>();
    public DbSet<ActivityReportTypeEntity> ActivityReportTypes => Set<ActivityReportTypeEntity>();
    public DbSet<ActivityReportEntity> ActivityReports => Set<ActivityReportEntity>();

    // Requisition
    public DbSet<MaterialRequisitionEntity> MaterialRequisitions => Set<MaterialRequisitionEntity>();
    public DbSet<MaterialRequisitionItemEntity> MaterialRequisitionItems => Set<MaterialRequisitionItemEntity>();
    public DbSet<PurchaseRequisitionEntity> PurchaseRequisitions => Set<PurchaseRequisitionEntity>();
    public DbSet<PurchaseRequisitionItemEntity> PurchaseRequisitionItems => Set<PurchaseRequisitionItemEntity>();
    public DbSet<PurchaseRequisitionMaterialRequisitionEntity> PurchaseMaterialRequisitions => Set<PurchaseRequisitionMaterialRequisitionEntity>();

    // Security
    public DbSet<OAuth2AuthorizationCodeEntity> OAuth2AuthorizationCodes => Set<OAuth2AuthorizationCodeEntity>();
    public DbSet<OAuth2ClientEntity> OAuth2Clients => Set<OAuth2ClientEntity>();
    public DbSet<OAuth2RefreshTokenEntity> OAuth2RefreshTokens => Set<OAuth2RefreshTokenEntity>();
    public DbSet<RoleEntity> Roles => Set<RoleEntity>();
    public DbSet<RoleSystemClaimEntity> RoleSystemClaims => Set<RoleSystemClaimEntity>();
    public DbSet<SystemClaimEntity> SystemClaims => Set<SystemClaimEntity>();
    public DbSet<UserEntity> Users => Set<UserEntity>();
    public DbSet<UserAccessEntity> UserAccesses => Set<UserAccessEntity>();

    // Ticketing
    public DbSet<CommentEntity> Comments => Set<CommentEntity>();
    public DbSet<TicketEntity> Tickets => Set<TicketEntity>();

    // Warehouse
    public DbSet<InventoryBalanceEntity> InventoryBalances => Set<InventoryBalanceEntity>();
    public DbSet<PhysicalInventoryEntity> PhysicalInventories => Set<PhysicalInventoryEntity>();
    public DbSet<PhysicalInventoryItemEntity> PhysicalInventoryItems => Set<PhysicalInventoryItemEntity>();
    public DbSet<StockDocumentEntity> StockDocuments => Set<StockDocumentEntity>();
    public DbSet<StockDocumentItemEntity> StockDocumentItems => Set<StockDocumentItemEntity>();
    public DbSet<WarehouseEntity> Warehouses => Set<WarehouseEntity>();

    // WorkFlow
    public DbSet<WorkflowActionEntity> WorkflowActions => Set<WorkflowActionEntity>();
    public DbSet<WorkflowDefinitionEntity> WorkflowDefinitions => Set<WorkflowDefinitionEntity>();
    public DbSet<WorkflowInstanceEntity> WorkflowInstances => Set<WorkflowInstanceEntity>();
    public DbSet<WorkflowStepEntity> WorkflowSteps => Set<WorkflowStepEntity>();
    public DbSet<WorkflowTaskEntity> WorkflowTasks => Set<WorkflowTaskEntity>();
    public DbSet<WorkflowTransitionEntity> WorkflowTransitions => Set<WorkflowTransitionEntity>();

    // Workorder
    public DbSet<WorkOrderEntity> WorkOrders => Set<WorkOrderEntity>();
    public DbSet<WorkOrderTaskEntity> WorkOrderTasks => Set<WorkOrderTaskEntity>();

    // MaintenanceResult (Polymorphic)
    public DbSet<MaintenanceActivityResultEntity> MaintenanceActivityResults => Set<MaintenanceActivityResultEntity>();
    public DbSet<MaintenancePartUsageEntity> MaintenancePartUsages => Set<MaintenancePartUsageEntity>();
    public DbSet<MaintenancePersonnelUsageEntity> MaintenancePersonnelUsages => Set<MaintenancePersonnelUsageEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.UseCollation("Persian_100_CI_AS");

        // حذف جداول پیش‌فرض Identity که استفاده نمی‌شوند
        modelBuilder.Ignore<IdentityUserRole<int>>();
        modelBuilder.Ignore<IdentityUserClaim<int>>();
        modelBuilder.Ignore<IdentityRoleClaim<int>>();

        // ===== اعمال Configuration های IEntityTypeConfiguration =====
        // به جای ثبت دستی، از Assembly Scan استفاده کنید
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        // ===== پیکربندی خودکار enum conventions (با ستون‌های محاسباتی XxxName) =====
        modelBuilder.ApplyEnumConventions(addNameColumns: true);

        // ===== پیکربندی خودکار روابط CreatedBy و ModifiedBy =====
        ConfigureAuditRelationships(modelBuilder);

        // ===== اعمال فیلتر نرم‌حذف (Soft Delete) به همه موجودیت‌ها =====
        ConfigureSoftDeleteFilter(modelBuilder);
    }

    /// <summary>
    /// پیکربندی خودکار رابطه CreatedBy و ModifiedBy برای همه موجودیت‌های BaseEntity
    /// </summary>
    private static void ConfigureAuditRelationships(ModelBuilder modelBuilder)
    {
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            // بررسی اینکه آیا از BaseEntity یا BaseEntity<TKey> ارث‌بری کرده
            if (typeof(BaseEntity).IsAssignableFrom(entityType.ClrType) ||
                (entityType.ClrType.BaseType != null &&
                 entityType.ClrType.BaseType.IsGenericType &&
                 entityType.ClrType.BaseType.GetGenericTypeDefinition() == typeof(BaseEntity<>)))
            {
                var builder = modelBuilder.Entity(entityType.ClrType);

                // رابطه CreatedByUser
                builder.HasOne(typeof(UserEntity), nameof(BaseEntity.CreatedBy))
                       .WithMany()
                       .HasForeignKey(nameof(BaseEntity.CreatedById))
                       .OnDelete(DeleteBehavior.Restrict);

                // رابطه ModifiedByUser
                builder.HasOne(typeof(UserEntity), nameof(BaseEntity.ModifiedBy))
                       .WithMany()
                       .HasForeignKey(nameof(BaseEntity.ModifiedById))
                       .OnDelete(DeleteBehavior.Restrict);
            }
        }
    }

    /// <summary>
    /// اعمال فیلتر نرم‌حذف (IsDeleted == false) به همه موجودیت‌های ISoftDelete
    /// </summary>
    private static void ConfigureSoftDeleteFilter(ModelBuilder modelBuilder)
    {
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            // Skip Identity entities
            if (entityType.ClrType == typeof(IdentityUserRole<int>) ||
                entityType.ClrType == typeof(IdentityUserLogin<int>) ||
                entityType.ClrType == typeof(IdentityUserToken<int>))
            {
                continue;
            }

            if (typeof(ISoftDelete).IsAssignableFrom(entityType.ClrType))
            {
                var parameter = Expression.Parameter(entityType.ClrType, "e");
                var property = Expression.Property(parameter, nameof(ISoftDelete.IsDeleted));
                var condition = Expression.Equal(property, Expression.Constant(false));
                var lambda = Expression.Lambda(condition, parameter);

                var entityBuilder = modelBuilder.Entity(entityType.ClrType);
                var hasQueryFilterMethod = entityBuilder.GetType()
                    .GetMethod("HasQueryFilter", new[] { typeof(LambdaExpression) });

                hasQueryFilterMethod?.Invoke(entityBuilder, new[] { lambda });
            }
        }
    }

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        ApplyAuditAndOwnership();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return SaveChangesAsync(true, cancellationToken);
    }

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken ct = default)
    {
        ApplyAuditAndOwnership();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, ct);
    }

    /// <summary>
    /// اعمال خودکار Audit (CreateDate, ModifyDate, CreatedById, ModifiedById) و
    /// Ownership (OwnerOrgUnitId) و Visibility tracking
    /// </summary>
    private void ApplyAuditAndOwnership()
    {
        var now = DateTime.UtcNow;
        var uid = _currentUserService.UserId;
        var org = _currentUserService.SelectedOrgUnitId;

        foreach (var entry in ChangeTracker.Entries()
            .Where(x => x.State is EntityState.Added or EntityState.Modified))
        {
            // ۱. Audit Fields
            if (entry.Entity is IAuditable auditable)
            {
                if (entry.State == EntityState.Added)
                {
                    auditable.CreateDate = now;
                    auditable.CreatedById = uid;
                }
                else
                {
                    auditable.ModifyDate = now;
                    auditable.ModifiedById = uid;

                    // جلوگیری از تغییر CreateDate و CreatedById
                    entry.Property(nameof(IAuditable.CreateDate)).IsModified = false;
                    entry.Property(nameof(IAuditable.CreatedById)).IsModified = false;
                }
            }

            // ۲. Ownership (تنها در ایجاد و فقط اگر 0 باشد)
            if (entry.State == EntityState.Added && entry.Entity is IOwnedByUnit owned && owned.OwnerOrgUnitId == 0)
            {
                owned.OwnerOrgUnitId = org
                    ?? throw new BadRequestException("واحد سازمانی انتخاب نشده است. لطفاً یک واحد سازمانی را انتخاب کنید.");
            }

            // ۳. Visibility Tracking
            if (entry.Entity is IShareable shareable)
            {
                var visibilityProperty = entry.Property(nameof(IShareable.Visibility));
                if (entry.State == EntityState.Added || 
                    (entry.State == EntityState.Modified && visibilityProperty.IsModified))
                {
                    shareable.VisibilityChangedDate = now;
                    shareable.VisibilityChangedById = uid;
                }
            }
        }
    }
}
