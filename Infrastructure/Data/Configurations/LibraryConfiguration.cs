using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations
{
    public class MemberConfiguration : IEntityTypeConfiguration<MemberEntity>
    {
        public void Configure(EntityTypeBuilder<MemberEntity> builder)
        {
            builder.HasIndex(e => e.MemberNumber).IsUnique();
            builder.HasIndex(e => e.PeopleId).IsUnique();

            builder.Property(e => e.MemberNumber).IsRequired().HasMaxLength(50);
            builder.Property(e => e.EmployeeId).HasMaxLength(50);
            builder.Property(e => e.StudentId).HasMaxLength(50);
            builder.Property(e => e.Department).HasMaxLength(100);
            builder.Property(e => e.Position).HasMaxLength(100);
            builder.Property(e => e.Company).HasMaxLength(200);
            builder.Property(e => e.CardNumber).HasMaxLength(50);
            builder.Property(e => e.RFID).HasMaxLength(100);
            builder.Property(e => e.PreferredLanguage).HasMaxLength(10);
            builder.Property(e => e.TotalFinesBalance).HasPrecision(18, 2);

            builder.HasOne(e => e.People)
                .WithOne()
                .HasForeignKey<MemberEntity>(e => e.PeopleId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();

            builder.HasOne(e => e.AssignedWarehouse)
                .WithMany(e => e.Staff)
                .HasForeignKey(e => e.AssignedWarehouseId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.NotificationPreferences)
                .WithMany()
                .HasForeignKey(e => e.NotificationPreferencesId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.MemberType)
                .WithMany()
                .HasForeignKey(e => e.MemberTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Status)
                .WithMany()
                .HasForeignKey(e => e.StatusId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }

    public class ReservationConfiguration : IEntityTypeConfiguration<ReservationEntity>
    {
        public void Configure(EntityTypeBuilder<ReservationEntity> builder)
        {
            builder.HasIndex(e => e.MemberId);
            builder.HasIndex(e => e.CatalogId);
            builder.HasIndex(e => e.StatusId);

            builder.Property(e => e.Notes).HasMaxLength(1000);

            builder.HasOne(e => e.Catalog)
                .WithMany()
                .HasForeignKey(e => e.CatalogId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();

            builder.HasOne(e => e.Asset)
                .WithMany(e => e.Reservations)
                .HasForeignKey(e => e.PhysicalAssetId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Member)
                .WithMany(e => e.Reservations)
                .HasForeignKey(e => e.MemberId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();

            builder.HasOne(r => r.Status)
                .WithMany()
                .HasForeignKey(r => r.StatusId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(r => r.NotificationMethod)
                .WithMany()
                .HasForeignKey(r => r.NotificationMethodId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }

    public class RenewalConfiguration : IEntityTypeConfiguration<RenewalEntity>
    {
        public void Configure(EntityTypeBuilder<RenewalEntity> builder)
        {
            builder.HasIndex(e => e.TransactionId);
            builder.Property(e => e.Reason).HasMaxLength(500);

            builder.HasOne(e => e.Transaction)
                .WithMany(e => e.Renewals)
                .HasForeignKey(e => e.TransactionId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();

            builder.HasOne(e => e.RenewedBy)
                .WithMany()
                .HasForeignKey(e => e.RenewedById)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();

            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }

    public class FineConfiguration : IEntityTypeConfiguration<FineEntity>
    {
        public void Configure(EntityTypeBuilder<FineEntity> builder)
        {
            builder.HasIndex(e => e.MemberId);
            builder.HasIndex(e => e.TransactionId);

            builder.Property(e => e.Description).IsRequired().HasMaxLength(500);
            builder.Property(e => e.Notes).HasMaxLength(1000);
            builder.Property(e => e.WaivedReason).HasMaxLength(500);
            builder.Property(e => e.Amount).HasPrecision(18, 2);
            builder.Property(e => e.AmountPaid).HasPrecision(18, 2);

            builder.HasOne(e => e.Member)
                .WithMany(e => e.Fines)
                .HasForeignKey(e => e.MemberId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();

            builder.HasOne(e => e.Transaction)
                .WithMany(e => e.Fines)
                .HasForeignKey(e => e.TransactionId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Asset)
                .WithMany()
                .HasForeignKey(e => e.PhysicalAssetId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.WaivedBy)
                .WithMany()
                .HasForeignKey(e => e.WaivedById)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }

    public class BorrowingPolicyConfiguration : IEntityTypeConfiguration<BorrowingPolicyEntity>
    {
        public void Configure(EntityTypeBuilder<BorrowingPolicyEntity> builder)
        {
            builder.Property(e => e.DailyLateFee).HasPrecision(18, 2);
            builder.Property(e => e.MaxLateFee).HasPrecision(18, 2);
            builder.Property(e => e.DamageFeeMultiplier).HasPrecision(5, 2);
            builder.Property(e => e.LostItemFeeMultiplier).HasPrecision(5, 2);

            builder.HasOne(e => e.CatalogItem)
                .WithMany(e => e.BorrowingPolicies)
                .HasForeignKey(e => e.CatalogItemId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Category)
                .WithMany()
                .HasForeignKey(e => e.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }
}