using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations
{
    public class PeopleConfiguration : IEntityTypeConfiguration<PeopleEntity>
    {
        public void Configure(EntityTypeBuilder<PeopleEntity> builder)
        {
            builder.HasQueryFilter(e => !e.IsDeleted);

            builder.Property(e => e.Name).IsRequired().HasMaxLength(100);
            builder.Property(e => e.LastName).IsRequired().HasMaxLength(100);
            builder.Property(e => e.Mobile).HasMaxLength(20);
            builder.Property(e => e.Email).HasMaxLength(256);
            builder.Property(e => e.Phone).HasMaxLength(20);
            builder.Property(e => e.Address).HasMaxLength(500);
        }
    }

    public class AttachmentConfiguration : IEntityTypeConfiguration<AttachmentEntity>
    {
        public void Configure(EntityTypeBuilder<AttachmentEntity> builder)
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.FileUrl).IsRequired();
            builder.Property(e => e.FileName).HasMaxLength(255);
            builder.Property(e => e.MimeType).HasMaxLength(100);
            builder.Property(e => e.Title).HasMaxLength(200);
            builder.Property(e => e.AltText).HasMaxLength(200);
            builder.Property(e => e.Description).HasMaxLength(500);
            builder.Property(e => e.Tags).HasMaxLength(500);

            builder.HasIndex(e => e.ReferenceId);
            builder.HasIndex(e => e.ReferenceTypeId);
            builder.HasIndex(e => e.AttachmentTypeId);
            builder.HasIndex(e => e.IsPrimary);

            builder.Property(e => e.SourceAttachmentId).IsRequired(false);
            builder.Property(e => e.OwnerType).IsRequired(false);
            builder.Property(e => e.IsInherited).HasDefaultValue(false);
            builder.Property(e => e.IsOverridden).HasDefaultValue(false);
            builder.HasIndex(e => e.SourceAttachmentId);

            builder.HasOne(e => e.ReferenceType)
                .WithMany()
                .HasForeignKey(e => e.ReferenceTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.AttachmentType)
                .WithMany()
                .HasForeignKey(e => e.AttachmentTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }

    public class SystemEnumConfiguration : IEntityTypeConfiguration<SystemEnumEntity>
    {
        public void Configure(EntityTypeBuilder<SystemEnumEntity> builder)
        {
            builder.HasKey(e => e.Id);
            builder.HasIndex(e => e.ParentId);

            builder.Property(e => e.Code).IsRequired().HasMaxLength(50);
            builder.Property(e => e.Name).IsRequired().HasMaxLength(100);
            builder.Property(e => e.Title).HasMaxLength(200);
            builder.Property(e => e.Description).HasMaxLength(500);
            builder.Property(e => e.Icon).HasMaxLength(50);
            builder.Property(e => e.Color).HasMaxLength(20);
            builder.Property(e => e.BadgeColor).HasMaxLength(20);
            builder.Property(e => e.LocalizationKey).HasMaxLength(50);

            builder.HasOne(e => e.Parent)
                .WithMany(e => e.Children)
                .HasForeignKey(e => e.ParentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }

    public class CostCenterConfiguration : IEntityTypeConfiguration<CostCenterEntity>
    {
        public void Configure(EntityTypeBuilder<CostCenterEntity> builder)
        {
            builder.HasKey(e => e.Id);
            builder.HasIndex(e => e.Code).IsUnique();

            builder.Property(e => e.Code).IsRequired().HasMaxLength(50);
            builder.Property(e => e.Name).IsRequired().HasMaxLength(200);
            builder.Property(e => e.Description).HasMaxLength(500);

            builder.HasIndex(e => e.TypeId);
            builder.HasIndex(e => e.ParentCostCenterId);
            builder.HasIndex(e => e.SubStoreWarehouseId);
            builder.HasIndex(e => e.ManagerId);

            builder.HasOne(e => e.Type)
                .WithMany()
                .HasForeignKey(e => e.TypeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.ParentCostCenter)
                .WithMany(e => e.ChildCostCenters)
                .HasForeignKey(e => e.ParentCostCenterId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.SubStoreWarehouse)
                .WithMany()
                .HasForeignKey(e => e.SubStoreWarehouseId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Manager)
                .WithMany()
                .HasForeignKey(e => e.ManagerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }

    // ======== HSE ========
    public class HSERecordConfiguration : IEntityTypeConfiguration<HSERecordEntity>
    {
        public void Configure(EntityTypeBuilder<HSERecordEntity> builder)
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Comments).HasMaxLength(1000);
            builder.Property(e => e.ManagerComments).HasMaxLength(1000);

            builder.HasIndex(e => e.PeopleId);
            builder.HasIndex(e => e.SafetyOfficerId);
            builder.HasIndex(e => e.StatusId);
            builder.HasIndex(e => e.Month);

            builder.HasOne(e => e.People)
                .WithMany()
                .HasForeignKey(e => e.PeopleId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.SafetyOfficer)
                .WithMany()
                .HasForeignKey(e => e.SafetyOfficerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.ApprovedByManager)
                .WithMany()
                .HasForeignKey(e => e.ApprovedByManagerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Status)
                .WithMany()
                .HasForeignKey(e => e.StatusId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }

    public class HSEAssessmentConfiguration : IEntityTypeConfiguration<HSEAssessmentEntity>
    {
        public void Configure(EntityTypeBuilder<HSEAssessmentEntity> builder)
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.ComplianceRate).HasPrecision(5, 2);
            builder.Property(e => e.SalaryDeduction).HasPrecision(18, 2);

            builder.HasIndex(e => e.PeopleId);
            builder.HasIndex(e => e.StatusId);
            builder.HasIndex(e => e.AssessmentMonth);

            builder.HasOne(e => e.People)
                .WithMany()
                .HasForeignKey(e => e.PeopleId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Status)
                .WithMany()
                .HasForeignKey(e => e.StatusId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }
}