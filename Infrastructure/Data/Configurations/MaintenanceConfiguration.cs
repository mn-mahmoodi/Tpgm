using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations
{

    public class MaintenanceActivityConfiguration : IEntityTypeConfiguration<MaintenanceActivityEntity>
    {
        public void Configure(EntityTypeBuilder<MaintenanceActivityEntity> builder)
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Name).IsRequired().HasMaxLength(200);
            builder.Property(e => e.ActivityCode).HasMaxLength(50);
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

            builder.HasQueryFilter(a => !a.IsDeleted);
        }
    }

    public class MaintenancePermitRequirementConfiguration : IEntityTypeConfiguration<MaintenanceRequirementEntity>
    {
        public void Configure(EntityTypeBuilder<MaintenanceRequirementEntity> builder)
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Condition).HasMaxLength(500);

            builder.HasIndex(e => e.MaintenanceActivityId);
            builder.HasIndex(e => e.PermitTypeId);

            builder.HasOne(e => e.Activity)
                .WithMany(a => a.Requirements)
                .HasForeignKey(e => e.MaintenanceActivityId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(e => e.PermitType)
                .WithMany()
                .HasForeignKey(e => e.PermitTypeId)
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
            builder.HasOne(e => e.ResultStatus)
                .WithMany()
                .HasForeignKey(e => e.ResultStatusId)
                .OnDelete(DeleteBehavior.Restrict);



            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }
}