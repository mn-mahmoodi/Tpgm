using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations
{
    public class MaintenanceScheduleConfiguration : IEntityTypeConfiguration<MaintenanceScheduleEntity>
    {
        public void Configure(EntityTypeBuilder<MaintenanceScheduleEntity> builder)
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Name).IsRequired().HasMaxLength(200);
            builder.Property(e => e.Description).HasMaxLength(1000);
            builder.Property(e => e.IntervalUnit).HasMaxLength(50);

            builder.HasIndex(e => e.Name);
            builder.HasIndex(e => e.IsActive);
            builder.HasIndex(e => e.MaintenanceTypeId);
            builder.HasIndex(e => e.CatalogId);
            builder.HasIndex(e => e.CategoryId);

            builder.HasOne(e => e.MaintenanceType)
                .WithMany()
                .HasForeignKey(e => e.MaintenanceTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.ScheduleType)
                .WithMany()
                .HasForeignKey(e => e.ScheduleTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Catalog)
                .WithMany()
                .HasForeignKey(e => e.CatalogId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Category)
                .WithMany()
                .HasForeignKey(e => e.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // Self-reference for inheritance
            builder.HasOne(e => e.SourceSchedule)
                .WithMany()
                .HasForeignKey(e => e.SourceScheduleId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }

    public class MaintenanceScheduleAssetConfiguration : IEntityTypeConfiguration<MaintenanceScheduleAssetEntity>
    {
        public void Configure(EntityTypeBuilder<MaintenanceScheduleAssetEntity> builder)
        {
            builder.HasKey(e => e.Id);

            builder.HasIndex(e => new { e.MaintenanceScheduleId, e.AssetId }).IsUnique();
            builder.HasIndex(e => e.NextServiceDate);
            builder.HasIndex(e => e.LastServiceDate);

            builder.HasOne(e => e.Schedule)
                .WithMany(s => s.AssetLinks)
                .HasForeignKey(e => e.MaintenanceScheduleId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Asset)
                .WithMany(a => a.MaintenanceSchedules)
                .HasForeignKey(e => e.AssetId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }

    public class MaintenanceActivityConfiguration : IEntityTypeConfiguration<MaintenanceActivityEntity>
    {
        public void Configure(EntityTypeBuilder<MaintenanceActivityEntity> builder)
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Name).IsRequired().HasMaxLength(200);
            builder.Property(e => e.ActivityCode).HasMaxLength(50);
            builder.Property(e => e.IsolationNotes).HasMaxLength(500);
            builder.Property(e => e.HSENotes).HasMaxLength(1000);
            builder.Property(e => e.ReferenceDocument).HasMaxLength(200);

            // Self-reference for SourceActivity
            builder.HasOne(e => e.SourceActivity)
                .WithMany(a => a.InheritedActivities)
                .HasForeignKey(e => e.SourceActivityId)
                .OnDelete(DeleteBehavior.Restrict);

            // Enum navigations
            builder.HasOne(e => e.ActivityType).WithMany().HasForeignKey(e => e.ActivityTypeId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(e => e.TaskType).WithMany().HasForeignKey(e => e.TaskTypeId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(e => e.TriggerType).WithMany().HasForeignKey(e => e.TriggerTypeId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(e => e.Criticality).WithMany().HasForeignKey(e => e.CriticalityId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(e => e.RequiredSkillLevel).WithMany().HasForeignKey(e => e.RequiredSkillLevelId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(e => e.ExecutionLevel).WithMany().HasForeignKey(e => e.ExecutionLevelId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(e => e.RiskLevel).WithMany().HasForeignKey(e => e.RiskLevelId).OnDelete(DeleteBehavior.Restrict);

            // Indexes
            builder.HasIndex(e => e.SourceActivityId);
            builder.HasIndex(e => e.IsActive);

            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }

    public class MaintenanceActivityAssignmentConfiguration : IEntityTypeConfiguration<MaintenanceActivityAssignmentEntity>
    {
        public void Configure(EntityTypeBuilder<MaintenanceActivityAssignmentEntity> builder)
        {
            builder.HasKey(a => a.Id);

            builder.HasOne(a => a.MaintenanceActivity)
                .WithMany(m => m.Assignments)
                .HasForeignKey(a => a.MaintenanceActivityId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(a => a.MaintenanceSchedule)
                .WithMany()
                .HasForeignKey(a => a.MaintenanceScheduleId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(a => a.CatalogCategory)
                .WithMany()
                .HasForeignKey(a => a.CatalogCategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(a => a.Catalog)
                .WithMany()
                .HasForeignKey(a => a.CatalogId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(a => a.Asset)
                .WithMany()
                .HasForeignKey(a => a.AssetId)
                .OnDelete(DeleteBehavior.Restrict);

            // Check constraint: at most one owner FK per assignment
            builder.HasCheckConstraint("CK_MaintenanceActivityAssignment_OneOwner",
                "(CASE WHEN MaintenanceScheduleId IS NULL THEN 0 ELSE 1 END + " +
                " CASE WHEN CatalogCategoryId IS NULL THEN 0 ELSE 1 END + " +
                " CASE WHEN CatalogId IS NULL THEN 0 ELSE 1 END + " +
                " CASE WHEN AssetId IS NULL THEN 0 ELSE 1 END) <= 1");

            // Indexes
            builder.HasIndex(a => new { a.MaintenanceActivityId, a.IsActive });
            builder.HasIndex(a => new { a.AssetId, a.IsActive });
            builder.HasIndex(a => new { a.CatalogId, a.IsActive });
            builder.HasIndex(a => new { a.CatalogCategoryId, a.IsActive });
            builder.HasIndex(a => new { a.MaintenanceScheduleId, a.IsActive });

            builder.HasQueryFilter(a => !a.IsDeleted);
        }
    }

    public class MaintenancePermitRequirementConfiguration : IEntityTypeConfiguration<MaintenancePermitRequirementEntity>
    {
        public void Configure(EntityTypeBuilder<MaintenancePermitRequirementEntity> builder)
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Condition).HasMaxLength(500);

            builder.HasIndex(e => e.MaintenanceActivityId);
            builder.HasIndex(e => e.PermitTypeId);

            builder.HasOne(e => e.Activity)
                .WithMany(a => a.PermitRequirements)
                .HasForeignKey(e => e.MaintenanceActivityId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(e => e.PermitType)
                .WithMany()
                .HasForeignKey(e => e.PermitTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }

    public class IsolationCertificateConfiguration : IEntityTypeConfiguration<IsolationCertificateEntity>
    {
        public void Configure(EntityTypeBuilder<IsolationCertificateEntity> builder)
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.CertificateNumber).IsRequired().HasMaxLength(50);
            builder.Property(e => e.IsolationPoint).IsRequired().HasMaxLength(500);
            builder.Property(e => e.IsolationMethod).HasMaxLength(500);
            builder.Property(e => e.Notes).HasMaxLength(1000);

            builder.HasIndex(e => e.CertificateNumber).IsUnique();
            builder.HasIndex(e => new { e.WorkOrderId, e.StatusId });
            builder.HasIndex(e => e.WorkOrderId);
            builder.HasIndex(e => e.StatusId);

            builder.HasOne(e => e.WorkOrder)
                .WithMany(w => w.IsolationCertificates)
                .HasForeignKey(e => e.WorkOrderId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.IsolationType)
                .WithMany()
                .HasForeignKey(e => e.IsolationTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Status)
                .WithMany()
                .HasForeignKey(e => e.StatusId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.RequestedBy)
                .WithMany()
                .HasForeignKey(e => e.RequestedById)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.VerifiedBy)
                .WithMany()
                .HasForeignKey(e => e.VerifiedById)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }
    public class MaintenanceActivityResultConfiguration : IEntityTypeConfiguration<MaintenanceActivityResultEntity>
    {
        public void Configure(EntityTypeBuilder<MaintenanceActivityResultEntity> builder)
        {
            builder.HasKey(e => e.Id);

            builder.HasOne(e => e.Asset)
                .WithMany()
                .HasForeignKey(e => e.AssetId)
                .OnDelete(DeleteBehavior.Restrict);

            // انحراف از Spec (اجبار SQL Server): جفت FK دایره‌ای بین نتیجه و وضعیت دارایی
            // با دو ON DELETE SET NULL مسیر کاسکاد چندگانه می‌سازد (خطای 1785)؛ این سمت Restrict شد
            builder.HasOne(e => e.ResultingAssetStatus)
                .WithMany()
                .HasForeignKey(e => e.ResultingAssetStatusId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.PreviousAssetStatus)
                .WithMany()
                .HasForeignKey(e => e.PreviousAssetStatusId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.NewAssetStatus)
                .WithMany()
                .HasForeignKey(e => e.NewAssetStatusId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }
}