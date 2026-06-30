using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations
{
    public class CatalogCategoryConfiguration : IEntityTypeConfiguration<CatalogCategoryEntity>
    {
        public void Configure(EntityTypeBuilder<CatalogCategoryEntity> builder)
        {
            builder.HasIndex(e => e.Code).IsUnique();

            builder.Property(e => e.Name).IsRequired().HasMaxLength(100);
            builder.Property(e => e.Title).IsRequired().HasMaxLength(200);
            builder.Property(e => e.Description).HasMaxLength(1000);
            builder.Property(e => e.Icon).HasMaxLength(100);
            builder.Property(e => e.Color).HasMaxLength(20);
            builder.Property(e => e.DeweyRangeStart).HasMaxLength(20);
            builder.Property(e => e.DeweyRangeEnd).HasMaxLength(20);
            builder.Property(e => e.LibraryOfCongressCode).HasMaxLength(50);

            builder.HasOne(e => e.Parent)
                .WithMany(e => e.Children)
                .HasForeignKey(e => e.ParentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }

    public class CatalogConfiguration : IEntityTypeConfiguration<CatalogEntity>
    {
        public void Configure(EntityTypeBuilder<CatalogEntity> builder)
        {
            builder.HasIndex(e => e.Code).IsUnique();

            builder.Property(e => e.Code).IsRequired().HasMaxLength(100);
            builder.Property(e => e.Title).IsRequired().HasMaxLength(500);
            builder.Property(e => e.Description).HasMaxLength(2000);
            builder.Property(e => e.AlternateCodes).HasMaxLength(500);
            builder.Property(e => e.Dimensions).HasMaxLength(100);
            builder.Property(e => e.Color).HasMaxLength(50);
            builder.Property(e => e.Material).HasMaxLength(200);
            builder.Property(e => e.ReplacementCode).HasMaxLength(100);
            builder.Property(e => e.Weight).HasPrecision(18, 3);
            builder.Property(e => e.Volume).HasPrecision(18, 3);
            builder.Property(e => e.UnitCost).HasPrecision(18, 2);
            builder.Property(e => e.RetailPrice).HasPrecision(18, 2);

            builder.HasOne(e => e.Category)
                .WithMany(e => e.CatalogItems)
                .HasForeignKey(e => e.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.SubCategory)
                .WithMany()
                .HasForeignKey(e => e.SubCategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.PrimaryWarehouse)
                .WithMany()
                .HasForeignKey(e => e.PrimaryWarehouseId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.EntryType)
                .WithMany()
                .HasForeignKey(e => e.EntryTypeId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();

            builder.HasOne(e => e.CirculationMode)
                .WithMany()
                .HasForeignKey(e => e.CirculationModeId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();

            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }

    public class AttributeConfiguration : IEntityTypeConfiguration<AttributeEntity>
    {
        public void Configure(EntityTypeBuilder<AttributeEntity> builder)
        {
            builder.HasIndex(e => e.AttributeName).IsUnique();
            builder.HasIndex(e => e.Code);

            builder.Property(e => e.AttributeName).IsRequired().HasMaxLength(100);
            builder.Property(e => e.DisplayName).HasMaxLength(200);
            builder.Property(e => e.Description).HasMaxLength(1000);
            builder.Property(e => e.Code).HasMaxLength(50);
            builder.Property(e => e.AttributeGroup).HasMaxLength(100);
            builder.Property(e => e.Category).HasMaxLength(100);
            builder.Property(e => e.DefaultUnit).HasMaxLength(50);
            builder.Property(e => e.AllowedUnits).HasMaxLength(500);
            builder.Property(e => e.ValidationRule).HasMaxLength(1000);
            builder.Property(e => e.DefaultValue).HasMaxLength(500);
            builder.Property(e => e.AllowedValues).HasMaxLength(4000);
            builder.Property(e => e.MinValue).HasPrecision(18, 4);
            builder.Property(e => e.MaxValue).HasPrecision(18, 4);
            builder.Property(e => e.Placeholder).HasMaxLength(200);
            builder.Property(e => e.HelpText).HasMaxLength(500);
            builder.Property(e => e.Icon).HasMaxLength(100);
            builder.Property(e => e.ApplicableEntryTypes).HasMaxLength(500);
            builder.Property(e => e.ApplicableCategories).HasMaxLength(500);

            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }

    public class CatalogAttributeValueConfiguration : IEntityTypeConfiguration<CatalogAttributeValueEntity>
    {
        public void Configure(EntityTypeBuilder<CatalogAttributeValueEntity> builder)
        {
            builder.HasIndex(e => new { e.CatalogId, e.AttributeId }).IsUnique();

            builder.Property(e => e.AttributeValue).HasMaxLength(2000);
            builder.Property(e => e.Unit).HasMaxLength(50);
            builder.Property(e => e.NumericValue).HasPrecision(18, 6);
            builder.Property(e => e.JsonValue).HasMaxLength(4000);
            builder.Property(e => e.ValueSource).HasMaxLength(100);
            builder.Property(e => e.Notes).HasMaxLength(1000);

            builder.HasOne(e => e.CatalogItem)
                .WithMany(e => e.AttributeValues)
                .HasForeignKey(e => e.CatalogId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();

            builder.HasOne(e => e.Attribute)
                .WithMany(e => e.AttributeValues)
                .HasForeignKey(e => e.AttributeId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();

            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }
}