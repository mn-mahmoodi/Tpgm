using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations
{
    // ═══════════════════════════════════════════════════════════════
    // 1. تعریف آیتم چک‌لیست (Master)
    // ═══════════════════════════════════════════════════════════════
    public class MaintenanceChecklistItemConfiguration : IEntityTypeConfiguration<MaintenanceChecklistEntity>
    {
        public void Configure(EntityTypeBuilder<MaintenanceChecklistEntity> builder)
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Text).IsRequired().HasMaxLength(500);
            builder.Property(e => e.Unit).HasMaxLength(50);

            builder.HasIndex(e => e.IsActive);
            builder.HasIndex(e => e.InputTypeId);

            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }

    // ═══════════════════════════════════════════════════════════════
    // 2. انتساب چک‌لیست به مالکین (Mapping & Inheritance)
    // ═══════════════════════════════════════════════════════════════
    public class MaintenanceChecklistAssignmentConfiguration : IEntityTypeConfiguration<MaintenanceChecklistAssignmentEntity>
    {
        public void Configure(EntityTypeBuilder<MaintenanceChecklistAssignmentEntity> builder)
        {
            builder.HasKey(e => e.Id);

            // روابط با مالکین مختلف
            builder.HasOne(e => e.MaintenanceChecklist)
                .WithMany(i => i.Assignments)
                .HasForeignKey(e => e.MaintenanceChecklistId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(e => e.CatalogCategory)
                .WithMany(c => c.ChecklistAssignments)
                .HasForeignKey(e => e.CatalogCategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Catalog)
                .WithMany(c => c.ChecklistAssignments)
                .HasForeignKey(e => e.CatalogId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Asset)
                .WithMany(a => a.ChecklistAssignments)
                .HasForeignKey(e => e.AssetId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.MaintenanceActivity)
                .WithMany(a => a.ChecklistAssignments)
                .HasForeignKey(e => e.MaintenanceActivityId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.ActivityReportAttribute)
                .WithMany(a => a.ChecklistAssignments)
                .HasForeignKey(e => e.ActivityReportAttributeId)
                .OnDelete(DeleteBehavior.Restrict);

            // Self-reference for Inheritance
            builder.HasOne<MaintenanceChecklistAssignmentEntity>()
                .WithMany()
                .HasForeignKey(e => e.InheritedFromAssignmentId)
                .OnDelete(DeleteBehavior.Restrict);

            // Check Constraint: فقط یکی از مالکین باید مقدار داشته باشد
            builder.HasCheckConstraint("CK_MaintenanceChecklistAssignment_OneOwner",
                "(CASE WHEN CatalogCategoryId IS NULL THEN 0 ELSE 1 END + " +
                " CASE WHEN CatalogId IS NULL THEN 0 ELSE 1 END + " +
                " CASE WHEN AssetId IS NULL THEN 0 ELSE 1 END + " +
                " CASE WHEN MaintenanceActivityId IS NULL THEN 0 ELSE 1 END + " +
                " CASE WHEN ActivityReportAttributeId IS NULL THEN 0 ELSE 1 END) = 1");

            // ایندکس‌ها برای جستجوی سریع
            builder.HasIndex(e => e.MaintenanceChecklistId);
            builder.HasIndex(e => e.CatalogCategoryId);
            builder.HasIndex(e => e.CatalogId);
            builder.HasIndex(e => e.AssetId);
            builder.HasIndex(e => e.MaintenanceActivityId);
            builder.HasIndex(e => e.ActivityReportAttributeId);
            builder.HasIndex(e => e.IsActive);

            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }

    // ═══════════════════════════════════════════════════════════════
    // 3. ثبت پاسخ‌های چک‌لیست (Results)
    // ═══════════════════════════════════════════════════════════════
    public class MaintenanceChecklistResultConfiguration : IEntityTypeConfiguration<MaintenanceChecklistResultEntity>
    {
        public void Configure(EntityTypeBuilder<MaintenanceChecklistResultEntity> builder)
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.TextValue).HasMaxLength(2000);
            builder.Property(e => e.Note).HasMaxLength(1000);
            builder.Property(e => e.NumericValue).HasColumnType("decimal(18,2)");

            // روابط با بسترهای گزارش‌دهی
            builder.HasOne(e => e.MaintenanceChecklist)
                .WithMany(i => i.Results)
                .HasForeignKey(e => e.MaintenanceChecklistId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.MaintenanceActivityResult)
                .WithMany(r => r.ChecklistResults)
                .HasForeignKey(e => e.MaintenanceActivityResultId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(e => e.AssetStatusHistory)
                .WithMany(s => s.ChecklistResults)
                .HasForeignKey(e => e.AssetStatusHistoryId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(e => e.ActivityReportAttributeValue)
                .WithMany(v => v.ChecklistResults)
                .HasForeignKey(e => e.ActivityReportAttributeValueId)
                .OnDelete(DeleteBehavior.Cascade);

            // Check Constraint: یک پاسخ باید حداقل به یکی از بسترها متصل باشد
            builder.HasCheckConstraint("CK_MaintenanceChecklistResult_OneSource",
                "(CASE WHEN MaintenanceActivityResultId IS NULL THEN 0 ELSE 1 END + " +
                " CASE WHEN AssetStatusId IS NULL THEN 0 ELSE 1 END + " +
                " CASE WHEN ActivityReportAttributeValueId IS NULL THEN 0 ELSE 1 END) >= 1");

            builder.HasIndex(e => e.MaintenanceChecklistId);
            builder.HasIndex(e => e.MaintenanceActivityResultId);
            builder.HasIndex(e => e.AssetStatusHistoryId);
            builder.HasIndex(e => e.ActivityReportAttributeValueId);

            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }
}