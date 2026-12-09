using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations
{
    public class OrganizationUnitConfiguration : IEntityTypeConfiguration<OrganizationUnitEntity>
    {
        public void Configure(EntityTypeBuilder<OrganizationUnitEntity> builder)
        {
            builder.HasKey(e => e.Id);

            // ===== فیلدها =====
            builder.Property(e => e.Code).IsRequired().HasMaxLength(50);
            builder.Property(e => e.Name).IsRequired().HasMaxLength(200);
            builder.Property(e => e.Path).IsRequired().HasMaxLength(450);
            builder.Property(e => e.Depth).IsRequired();

            // ===== ایندکس‌ها =====
            builder.HasIndex(e => e.Code).IsUnique();       // کد یکتا (برای پیشوند کاتالوگ اختصاصی)
            builder.HasIndex(e => e.Path);                  // برای کوئری زیردرخت با StartsWith
            builder.HasIndex(e => e.ParentId);              // پیمایش بالا/پایین
            builder.HasIndex(e => e.ManagerUserId);         // مسئول واحد
            builder.HasIndex(e => e.CostCenterId);          // پیوند با مرکز هزینه
            builder.HasIndex(e => e.IsActive);

            // ===== خودارجاعی (سلسله‌مراتب) =====
            builder.HasOne(e => e.Parent)
                .WithMany(e => e.Children)
                .HasForeignKey(e => e.ParentId)
                .OnDelete(DeleteBehavior.Restrict);         // جلوگیری از حذف آبشاری درخت

            // ===== مسئول واحد =====
            builder.HasOne(e => e.Manager)
                .WithMany()
                .HasForeignKey(e => e.ManagerUserId)
                .OnDelete(DeleteBehavior.SetNull);

            // ===== مرکز هزینه متناظر =====
            builder.HasOne(e => e.CostCenter)
                .WithMany()
                .HasForeignKey(e => e.CostCenterId)
                .OnDelete(DeleteBehavior.SetNull);

            // ===== حذف نرم =====
            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }


    public class UserOrganizationUnitConfiguration : IEntityTypeConfiguration<UserOrganizationUnitEntity>
    {
        public void Configure(EntityTypeBuilder<UserOrganizationUnitEntity> builder)
        {
            builder.HasKey(e => e.Id);

            // ===== ایندکس‌ها =====
            builder.HasIndex(e => e.UserId);
            builder.HasIndex(e => e.OrganizationUnitId);

            // ⭐ هر کاربر در هر واحد فقط یک عضویت فعال دارد
            builder.HasIndex(e => new { e.UserId, e.OrganizationUnitId }).IsUnique();

            // ===== روابط =====
            builder.HasOne(e => e.User)
                .WithMany(u => u.OrganizationUnits)                                 // UserEntity.UserOrganizationUnits اضافه نشده؛ اگر خواستید، WithMany(u => u.UserOrganizationUnits)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.OrganizationUnit)
                .WithMany(o => o.Members)
                .HasForeignKey(e => e.OrganizationUnitId)
                .OnDelete(DeleteBehavior.Restrict);

            // ===== حذف نرم =====
            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }

}