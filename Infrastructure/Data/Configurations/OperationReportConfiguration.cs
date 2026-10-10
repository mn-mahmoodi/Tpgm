using Core.Entities;
using Core.Entities.OperationReport;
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

            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }

    public class OperationReportItemConfiguration : IEntityTypeConfiguration<OperationReportItemEntity>
    {
        public void Configure(EntityTypeBuilder<OperationReportItemEntity> builder)
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.GeneralNote).HasMaxLength(2000);

            builder.HasIndex(e => e.OperationReportId);
            builder.HasIndex(e => e.UnitNumber);

            builder.HasOne(e => e.OperationReport)
                .WithMany(r => r.ReportItems)
                .HasForeignKey(e => e.OperationReportId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }

    public class OperationReportAttributeConfiguration : IEntityTypeConfiguration<OperationReportAttributeEntity>
    {
        public void Configure(EntityTypeBuilder<OperationReportAttributeEntity> builder)
        {
            builder.HasKey(e => e.Id);

            builder.HasIndex(e => e.RequirementTypeId);
            builder.HasIndex(e => e.AssetId);
            builder.HasIndex(e => e.UnitNumber);
            builder.HasIndex(e => e.AllowedStatusId);

            builder.HasOne(e => e.RequirementType)
                .WithMany()
                .HasForeignKey(e => e.RequirementTypeId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();

            builder.HasOne(e => e.AllowedStatus)
                .WithMany()
                .HasForeignKey(e => e.AllowedStatusId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }

    public class OperationReportAttributeAssignmentConfiguration : IEntityTypeConfiguration<OperationReportAttributeAssignmentEntity>
    {
        public void Configure(EntityTypeBuilder<OperationReportAttributeAssignmentEntity> builder)
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.DisplayGroup).HasMaxLength(200);
            builder.Property(e => e.VisibilityConditionJson).HasMaxLength(1000);
            builder.Property(e => e.Remarks).HasMaxLength(500);

            builder.HasIndex(e => e.AttributeId);
            builder.HasIndex(e => e.ReportTypeId);
            builder.HasIndex(e => e.ScopeId);

            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }
}