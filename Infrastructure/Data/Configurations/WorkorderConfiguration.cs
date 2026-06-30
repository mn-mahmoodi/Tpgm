using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations
{
    public class WorkOrderConfiguration : IEntityTypeConfiguration<WorkOrderEntity>
    {
        public void Configure(EntityTypeBuilder<WorkOrderEntity> builder)
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.WorkOrderNumber).IsRequired().HasMaxLength(50);
            builder.Property(e => e.Title).IsRequired().HasMaxLength(200);
            builder.Property(e => e.Description).HasMaxLength(2000);
            builder.Property(e => e.Notes).HasMaxLength(2000);
            builder.Property(e => e.IssuesFound).HasMaxLength(2000);
            builder.Property(e => e.WorkPerformed).HasMaxLength(2000);

            builder.HasIndex(e => e.WorkOrderNumber).IsUnique();
            builder.HasIndex(e => e.WorkOrderReasonId);
            builder.HasIndex(e => e.MaintenanceTypeId);
            builder.HasIndex(e => e.MaintenanceScheduleId);
            builder.HasIndex(e => e.TicketId);
            builder.HasIndex(e => e.AssetId);
            builder.HasIndex(e => e.CatalogId);
            builder.HasIndex(e => e.PriorityId);
            builder.HasIndex(e => e.StatusId);
            builder.HasIndex(e => e.SupervisorId);
            builder.HasIndex(e => e.ConditionBeforeId);
            builder.HasIndex(e => e.ConditionAfterId);

            // روابط به SystemEnum
            builder.HasOne(e => e.WorkOrderReason)
                .WithMany()
                .HasForeignKey(e => e.WorkOrderReasonId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.MaintenanceType)
                .WithMany()
                .HasForeignKey(e => e.MaintenanceTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Priority)
                .WithMany()
                .HasForeignKey(e => e.PriorityId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Status)
                .WithMany()
                .HasForeignKey(e => e.StatusId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.ConditionBefore)
                .WithMany()
                .HasForeignKey(e => e.ConditionBeforeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.ConditionAfter)
                .WithMany()
                .HasForeignKey(e => e.ConditionAfterId)
                .OnDelete(DeleteBehavior.Restrict);

            // سایر روابط
            builder.HasOne(e => e.MaintenanceSchedule)
                .WithMany(s => s.WorkOrders)
                .HasForeignKey(e => e.MaintenanceScheduleId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Ticket)
                .WithOne(t => t.WorkOrder)
                .HasForeignKey<WorkOrderEntity>(e => e.TicketId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Asset)
                .WithMany()
                .HasForeignKey(e => e.AssetId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Catalog)
                .WithMany()
                .HasForeignKey(e => e.CatalogId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Supervisor)
                .WithMany()
                .HasForeignKey(e => e.SupervisorId)
                .OnDelete(DeleteBehavior.Restrict);

            // مجموعه‌ها
            builder.HasMany(e => e.Personnel)
                .WithOne(p => p.WorkOrder)
                .HasForeignKey(p => p.WorkOrderId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(e => e.Parts)
                .WithOne(p => p.WorkOrder)
                .HasForeignKey(p => p.WorkOrderId)
                .OnDelete(DeleteBehavior.Restrict);
            /*
            builder.HasMany(e => e.HSEClearances)
                .WithOne(h => h.WorkOrder)
                .HasForeignKey(h => h.WorkOrderId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.HSEClearanceStatus)
                .WithMany()
                .HasForeignKey(e => e.HSEClearanceStatusId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.HSEClearanceBy)
                .WithMany()
                .HasForeignKey(e => e.HSEClearanceById)
                .OnDelete(DeleteBehavior.Restrict);
            */
            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }

    public class WorkOrderTaskConfiguration : IEntityTypeConfiguration<WorkOrderTaskEntity>
    {
        public void Configure(EntityTypeBuilder<WorkOrderTaskEntity> builder)
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Description).IsRequired().HasMaxLength(2000);
            builder.Property(e => e.CompletionNotes).HasMaxLength(2000);

            builder.HasIndex(e => e.WorkOrderId);
            builder.HasIndex(e => e.AssignedToId);
            builder.HasIndex(e => e.StatusId);

            builder.HasOne(e => e.WorkOrder)
                .WithMany(wo => wo.Tasks)
                .HasForeignKey(e => e.WorkOrderId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.AssignedTo)
                .WithMany()
                .HasForeignKey(e => e.AssignedToId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Status)
                .WithMany()
                .HasForeignKey(e => e.StatusId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }

    public class WorkOrderPersonnelConfiguration : IEntityTypeConfiguration<WorkOrderPersonnelEntity>
    {
        public void Configure(EntityTypeBuilder<WorkOrderPersonnelEntity> builder)
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.HoursWorked).HasPrecision(18, 2);
            builder.Property(e => e.Role).HasMaxLength(100);
            builder.Property(e => e.Notes).HasMaxLength(500);

            builder.HasIndex(e => e.WorkOrderId);
            builder.HasIndex(e => e.UserId);

            builder.HasOne(e => e.WorkOrder)
                .WithMany(wo => wo.Personnel)
                .HasForeignKey(e => e.WorkOrderId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.User)
                .WithMany()
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }

    public class WorkOrderPartConfiguration : IEntityTypeConfiguration<WorkOrderPartEntity>
    {
        public void Configure(EntityTypeBuilder<WorkOrderPartEntity> builder)
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Quantity).HasPrecision(18, 3);
            builder.Property(e => e.UnitCost).HasPrecision(18, 2);
            builder.Property(e => e.Remarks).HasMaxLength(500);

            builder.HasIndex(e => e.WorkOrderId);
            builder.HasIndex(e => e.CatalogId);

            builder.HasOne(e => e.WorkOrder)
                .WithMany(wo => wo.Parts)
                .HasForeignKey(e => e.WorkOrderId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Catalog)
                .WithMany()
                .HasForeignKey(e => e.CatalogId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }

    /*
         // ======== WorkOrder ========
    public class WorkOrderConfiguration : IEntityTypeConfiguration<WorkOrderEntity>
    {
        public void Configure(EntityTypeBuilder<WorkOrderEntity> builder)
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.WorkOrderNumber).IsRequired().HasMaxLength(50);
            builder.Property(e => e.Title).IsRequired().HasMaxLength(200);
            builder.Property(e => e.Description).HasMaxLength(2000);
            builder.Property(e => e.Notes).HasMaxLength(2000);
            builder.Property(e => e.IssuesFound).HasMaxLength(2000);
            builder.Property(e => e.WorkPerformed).HasMaxLength(2000);

            builder.HasIndex(e => e.WorkOrderNumber).IsUnique();
            builder.HasIndex(e => e.WorkOrderReasonId);
            builder.HasIndex(e => e.MaintenanceTypeId);
            builder.HasIndex(e => e.MaintenanceScheduleId);
            builder.HasIndex(e => e.TicketId);
            builder.HasIndex(e => e.AssetId);
            builder.HasIndex(e => e.CatalogId);
            builder.HasIndex(e => e.PriorityId);
            builder.HasIndex(e => e.StatusId);
            builder.HasIndex(e => e.SupervisorId);
            builder.HasIndex(e => e.ConditionBeforeId);
            builder.HasIndex(e => e.ConditionAfterId);
            builder.HasIndex(e => e.HSEClearanceStatusId);
            builder.HasIndex(e => e.HSEClearanceById);

            builder.HasOne(e => e.WorkOrderReason)
                .WithMany()
                .HasForeignKey(e => e.WorkOrderReasonId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.MaintenanceType)
                .WithMany()
                .HasForeignKey(e => e.MaintenanceTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Priority)
                .WithMany()
                .HasForeignKey(e => e.PriorityId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Status)
                .WithMany()
                .HasForeignKey(e => e.StatusId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.ConditionBefore)
                .WithMany()
                .HasForeignKey(e => e.ConditionBeforeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.ConditionAfter)
                .WithMany()
                .HasForeignKey(e => e.ConditionAfterId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.MaintenanceSchedule)
                .WithMany(s => s.WorkOrders)
                .HasForeignKey(e => e.MaintenanceScheduleId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Ticket)
                .WithOne(t => t.WorkOrder)
                .HasForeignKey<WorkOrderEntity>(e => e.TicketId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Asset)
                .WithMany()
                .HasForeignKey(e => e.AssetId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Catalog)
                .WithMany()
                .HasForeignKey(e => e.CatalogId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Supervisor)
                .WithMany()
                .HasForeignKey(e => e.SupervisorId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.HSEClearanceStatus)
                .WithMany()
                .HasForeignKey(e => e.HSEClearanceStatusId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.HSEClearanceBy)
                .WithMany()
                .HasForeignKey(e => e.HSEClearanceById)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(e => e.Personnel)
                .WithOne(p => p.WorkOrder)
                .HasForeignKey(p => p.WorkOrderId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(e => e.Parts)
                .WithOne(p => p.WorkOrder)
                .HasForeignKey(p => p.WorkOrderId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(e => e.HSEClearances)
                .WithOne(h => h.WorkOrder)
                .HasForeignKey(h => h.WorkOrderId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }

    public class WorkOrderTaskConfiguration : IEntityTypeConfiguration<WorkOrderTaskEntity>
    {
        public void Configure(EntityTypeBuilder<WorkOrderTaskEntity> builder)
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Description).IsRequired().HasMaxLength(2000);
            builder.Property(e => e.CompletionNotes).HasMaxLength(2000);

            builder.HasIndex(e => e.WorkOrderId);
            builder.HasIndex(e => e.AssignedToId);
            builder.HasIndex(e => e.StatusId);

            builder.HasOne(e => e.WorkOrder)
                .WithMany(wo => wo.Tasks)
                .HasForeignKey(e => e.WorkOrderId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.AssignedTo)
                .WithMany()
                .HasForeignKey(e => e.AssignedToId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Status)
                .WithMany()
                .HasForeignKey(e => e.StatusId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }

    public class WorkOrderPersonnelConfiguration : IEntityTypeConfiguration<WorkOrderPersonnelEntity>
    {
        public void Configure(EntityTypeBuilder<WorkOrderPersonnelEntity> builder)
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.HoursWorked).HasPrecision(18, 2);
            builder.Property(e => e.Role).HasMaxLength(100);
            builder.Property(e => e.Notes).HasMaxLength(500);

            builder.HasIndex(e => e.WorkOrderId);
            builder.HasIndex(e => e.UserId);

            builder.HasOne(e => e.WorkOrder)
                .WithMany(wo => wo.Personnel)
                .HasForeignKey(e => e.WorkOrderId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.User)
                .WithMany()
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }

    public class WorkOrderPartConfiguration : IEntityTypeConfiguration<WorkOrderPartEntity>
    {
        public void Configure(EntityTypeBuilder<WorkOrderPartEntity> builder)
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Quantity).HasPrecision(18, 3);
            builder.Property(e => e.UnitCost).HasPrecision(18, 2);
            builder.Property(e => e.Remarks).HasMaxLength(500);

            builder.HasIndex(e => e.WorkOrderId);
            builder.HasIndex(e => e.CatalogId);

            builder.HasOne(e => e.WorkOrder)
                .WithMany(wo => wo.Parts)
                .HasForeignKey(e => e.WorkOrderId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Catalog)
                .WithMany()
                .HasForeignKey(e => e.CatalogId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }
     */
}