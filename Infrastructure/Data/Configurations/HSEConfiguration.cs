using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations
{
    public class HSEClearanceConfiguration : IEntityTypeConfiguration<HSEClearanceEntity>
    {
        public void Configure(EntityTypeBuilder<HSEClearanceEntity> builder)
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Conditions).HasMaxLength(2000);
            builder.Property(e => e.Remarks).HasMaxLength(1000);
            builder.Property(e => e.GasTestResults).HasMaxLength(2000);
            builder.Property(e => e.SIMOPSResolution).HasMaxLength(500);

            builder.HasIndex(e => new { e.WorkOrderId, e.StatusId });
            builder.HasIndex(e => e.WorkOrderId);
            builder.HasIndex(e => e.ClearanceTypeId);
            builder.HasIndex(e => e.StatusId);
            builder.HasIndex(e => e.RequestedById);
            builder.HasIndex(e => e.ApprovedById);
            builder.HasIndex(e => e.ExpiryDate);
            builder.HasIndex(e => e.PermitRequirementId);
            builder.HasIndex(e => e.IsolationCertificateId);

            builder.HasOne(e => e.WorkOrder)
                .WithMany(w => w.HSEClearances)
                .HasForeignKey(e => e.WorkOrderId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.ClearanceType)
                .WithMany()
                .HasForeignKey(e => e.ClearanceTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Status)
                .WithMany()
                .HasForeignKey(e => e.StatusId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.RequestedBy)
                .WithMany()
                .HasForeignKey(e => e.RequestedById)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.ApprovedBy)
                .WithMany()
                .HasForeignKey(e => e.ApprovedById)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.FireWatchPerson)
                .WithMany()
                .HasForeignKey(e => e.FireWatchPersonId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.StandbyPerson)
                .WithMany()
                .HasForeignKey(e => e.StandbyPersonId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.PermitRequirement)
                .WithMany()
                .HasForeignKey(e => e.PermitRequirementId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.IsolationCertificate)
                .WithMany(i => i.HSEClearances)
                .HasForeignKey(e => e.IsolationCertificateId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }

    public class MaintenanceHSERequirementConfiguration : IEntityTypeConfiguration<MaintenanceHSERequirementEntity>
    {
        public void Configure(EntityTypeBuilder<MaintenanceHSERequirementEntity> builder)
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.ConditionsDescription).HasMaxLength(2000);

            builder.HasIndex(e => e.CatalogId);
            builder.HasIndex(e => e.CategoryId);
            builder.HasIndex(e => e.MaintenanceActivityId);
            builder.HasIndex(e => e.MaintenanceTypeId);
            builder.HasIndex(e => e.Priority);

            builder.HasOne(e => e.Catalog)
                .WithMany()
                .HasForeignKey(e => e.CatalogId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Category)
                .WithMany()
                .HasForeignKey(e => e.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.MaintenanceActivity)
                .WithMany(a => a.HSERequirements)
                .HasForeignKey(e => e.MaintenanceActivityId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.MaintenanceType)
                .WithMany()
                .HasForeignKey(e => e.MaintenanceTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.HSEClearanceType)
                .WithMany()
                .HasForeignKey(e => e.HSEClearanceTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }
}
