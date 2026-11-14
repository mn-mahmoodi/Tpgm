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
            builder.HasIndex(e => e.WorkOrderReason);
            builder.HasIndex(e => e.MaintenanceType);
            builder.HasIndex(e => e.TicketId);
            builder.HasIndex(e => e.AssetId);
            builder.HasIndex(e => e.CatalogId);
            builder.HasIndex(e => e.Priority);
            builder.HasIndex(e => e.Status);
            builder.HasIndex(e => e.SupervisorId);
            builder.HasIndex(e => e.ConditionBefore);
            builder.HasIndex(e => e.ConditionAfter);

            // سایر روابط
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

            // مجموعه‌ها (Polymorphic Usage: PartUsages / PersonnelUsages در AppDbContext پیکربندی شده‌اند)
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
            builder.HasIndex(e => e.Status);

            builder.HasOne(e => e.WorkOrder)
                .WithMany(wo => wo.Tasks)
                .HasForeignKey(e => e.WorkOrderId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.AssignedTo)
                .WithMany()
                .HasForeignKey(e => e.AssignedToId)
                .OnDelete(DeleteBehavior.Restrict);


            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }


}