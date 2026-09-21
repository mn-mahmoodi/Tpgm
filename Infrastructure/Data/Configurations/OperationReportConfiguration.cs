using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations
{
    public class OperationReportConfiguration : IEntityTypeConfiguration<OperationReportEntity>
    {
        public void Configure(EntityTypeBuilder<OperationReportEntity> builder)
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.WorkReport).IsRequired().HasMaxLength(4000);
            builder.Property(e => e.NextShiftRemarks).HasMaxLength(4000);
            builder.Property(e => e.Summary).HasMaxLength(2000);

            builder.HasIndex(e => e.ShiftId);
            builder.HasIndex(e => e.ShiftTypeId);
            builder.HasIndex(e => e.ShiftEngineerId);
            builder.HasIndex(e => e.ApprovedById);
            builder.HasIndex(e => e.ReportDate);
            builder.HasIndex(e => e.IsApproved);

            builder.HasOne(e => e.Shift)
                .WithMany()
                .HasForeignKey(e => e.ShiftId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.ShiftType)
                .WithMany()
                .HasForeignKey(e => e.ShiftTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.ShiftEngineer)
                .WithMany()
                .HasForeignKey(e => e.ShiftEngineerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.ApprovedBy)
                .WithMany()
                .HasForeignKey(e => e.ApprovedById)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(e => e.ReportItems)
                .WithOne(i => i.OperationReport)
                .HasForeignKey(i => i.OperationReportId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(e => e.GlobalEquipmentStatuses)
                .WithOne(es => es.OperationReport)
                .HasForeignKey(es => es.OperationReportId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }

    public class OperationReportItemConfiguration : IEntityTypeConfiguration<OperationReportItemEntity>
    {
        public void Configure(EntityTypeBuilder<OperationReportItemEntity> builder)
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.SootBlowerNote).HasMaxLength(500);
            builder.Property(e => e.GeneralNote).HasMaxLength(2000);

            builder.HasIndex(e => e.OperationReportId);
            builder.HasIndex(e => e.UnitNumber);
            builder.HasIndex(e => e.FuelTypeId);

            builder.HasOne(e => e.OperationReport)
                .WithMany(r => r.ReportItems)
                .HasForeignKey(e => e.OperationReportId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.FuelType)
                .WithMany()
                .HasForeignKey(e => e.FuelTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(e => e.EquipmentStatuses)
                .WithOne(es => es.OperationReportItem)
                .HasForeignKey(es => es.OperationReportItemId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }

    public class EquipmentStatusConfiguration : IEntityTypeConfiguration<EquipmentStatusEntity>
    {
        public void Configure(EntityTypeBuilder<EquipmentStatusEntity> builder)
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Remarks).HasMaxLength(500);

            builder.HasIndex(e => e.OperationReportId);
            builder.HasIndex(e => e.OperationReportItemId);
            builder.HasIndex(e => e.AssetId);
            builder.HasIndex(e => e.EquipmentStatusId);

            builder.HasOne(e => e.OperationReport)
                .WithMany(r => r.GlobalEquipmentStatuses)
                .HasForeignKey(e => e.OperationReportId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.OperationReportItem)
                .WithMany(i => i.EquipmentStatuses)
                .HasForeignKey(e => e.OperationReportItemId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Asset)
                .WithMany()
                .HasForeignKey(e => e.AssetId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.EquipmentStatus)
                .WithMany()
                .HasForeignKey(e => e.EquipmentStatusId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }

    public class OperationVisitConfiguration : IEntityTypeConfiguration<OperationVisitEntity>
    {
        public void Configure(EntityTypeBuilder<OperationVisitEntity> builder)
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Note).HasMaxLength(500);

            builder.HasIndex(e => e.OperationReportId);
            builder.HasIndex(e => e.OperationReportItemId);
            builder.HasIndex(e => e.VisitTypeId);

            builder.HasOne(e => e.OperationReport)
                .WithMany(r => r.GlobalOperationVisits)
                .HasForeignKey(e => e.OperationReportId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.ReportItem)
                .WithMany(i => i.OperationVisits)
                .HasForeignKey(e => e.OperationReportItemId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.VisitType)
                .WithMany()
                .HasForeignKey(e => e.VisitTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }

    public class OperationReportAttributeConfiguration : IEntityTypeConfiguration<OperationReportAttributeEntity>
    {
        public void Configure(EntityTypeBuilder<OperationReportAttributeEntity> builder)
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Remarks).HasMaxLength(500);

            builder.HasIndex(e => e.RequirementTypeId);
            builder.HasIndex(e => e.AssetId);
            builder.HasIndex(e => e.UnitNumber);
            builder.HasIndex(e => e.AllowedStatusId);

            builder.HasOne(e => e.RequirementType)
                .WithMany()
                .HasForeignKey(e => e.RequirementTypeId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();

            builder.HasOne(e => e.Asset)
                .WithMany()
                .HasForeignKey(e => e.AssetId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.AllowedStatus)
                .WithMany()
                .HasForeignKey(e => e.AllowedStatusId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }
}