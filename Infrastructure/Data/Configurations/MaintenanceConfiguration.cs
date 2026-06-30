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
            builder.Property(e => e.Description).HasMaxLength(1000);

            builder.HasIndex(e => e.MaintenanceScheduleId);
            builder.HasIndex(e => e.RequiredSkillLevelId);
            builder.HasIndex(e => e.SortOrder);

            builder.HasOne(e => e.Schedule)
                .WithMany(s => s.Activities)
                .HasForeignKey(e => e.MaintenanceScheduleId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }

    public class MaintenanceChecklistItemConfiguration : IEntityTypeConfiguration<MaintenanceChecklistItemEntity>
    {
        public void Configure(EntityTypeBuilder<MaintenanceChecklistItemEntity> builder)
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Description).IsRequired().HasMaxLength(500);
            builder.Property(e => e.ExpectedValue).HasMaxLength(200);
            builder.Property(e => e.Unit).HasMaxLength(50);

            builder.HasIndex(e => e.MaintenanceActivityId);
            builder.HasIndex(e => e.SortOrder);

            builder.HasOne(e => e.Activity)
                .WithMany(a => a.ChecklistItems)
                .HasForeignKey(e => e.MaintenanceActivityId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }

    public class MaintenanceChecklistResultConfiguration : IEntityTypeConfiguration<MaintenanceChecklistResultEntity>
    {
        public void Configure(EntityTypeBuilder<MaintenanceChecklistResultEntity> builder)
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Value).HasMaxLength(200);
            builder.Property(e => e.Remarks).HasMaxLength(500);

            builder.HasIndex(e => e.ChecklistItemId);
            builder.HasIndex(e => e.WorkOrderId);
            builder.HasIndex(e => e.WorkOrderTaskId);
            builder.HasIndex(e => e.CheckedById);
            builder.HasIndex(e => e.IsPassed);

            builder.HasOne(e => e.ChecklistItem)
                .WithMany()
                .HasForeignKey(e => e.ChecklistItemId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.WorkOrder)
                .WithMany(wo => wo.ChecklistResults)
                .HasForeignKey(e => e.WorkOrderId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.WorkOrderTask)
                .WithMany()
                .HasForeignKey(e => e.WorkOrderTaskId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.CheckedBy)
                .WithMany()
                .HasForeignKey(e => e.CheckedById)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }
}