using Core.Entities;
using Core.Entities.Asset;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations
{
    public class AssetConfiguration : IEntityTypeConfiguration<AssetEntity>
    {
        public void Configure(EntityTypeBuilder<AssetEntity> builder)
        {
            builder.HasIndex(e => e.AssetNumber).IsUnique();
            builder.HasIndex(e => e.SerialNumber);
            builder.HasIndex(e => e.Barcode);
            builder.HasIndex(e => e.RFID);

            builder.Property(e => e.AssetNumber).IsRequired().HasMaxLength(100);
            builder.Property(e => e.SerialNumber).HasMaxLength(100);
            builder.Property(e => e.Barcode).HasMaxLength(100);
            builder.Property(e => e.RFID).HasMaxLength(100);
            builder.Property(e => e.QRCode).HasMaxLength(500);
            builder.Property(e => e.Supplier).HasMaxLength(200);
            builder.Property(e => e.PurchaseOrderNumber).HasMaxLength(50);

            builder.HasIndex(a => new { a.OwnerOrgUnitId, a.Visibility });
            builder.HasIndex(a => a.ParentAssetId);
            builder.HasOne(a => a.ParentAsset).WithMany(a => a.ChildAssets)
                   .HasForeignKey(a => a.ParentAssetId).OnDelete(DeleteBehavior.Restrict);
            builder.Property(a => a.IsUnderWarranty)
                   .HasComputedColumnSql(
                       "CASE WHEN [WarrantyEndDate] IS NOT NULL AND [WarrantyEndDate] > GETUTCDATE() THEN CAST(1 AS BIT) ELSE CAST(0 AS BIT) END",
                       stored: false);
            builder.Property(a => a.AgeInDays)
                   .HasComputedColumnSql(
                       "CASE WHEN [CommissioningDate] IS NULL THEN NULL ELSE DATEDIFF(DAY, [CommissioningDate], GETUTCDATE()) END",
                       stored: false);

            builder.HasOne(e => e.Catalog)
                .WithMany(e => e.Assets)
                .HasForeignKey(e => e.CatalogId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();

            builder.HasOne(e => e.Location)
                .WithMany(e => e.Assets)
                .HasForeignKey(e => e.LocationId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.CurrentHolder)
                .WithMany()
                .HasForeignKey(e => e.CurrentHolderId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Status)
                .WithMany()
                .HasForeignKey(e => e.StatusId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Condition)
                .WithMany()
                .HasForeignKey(e => e.ConditionId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }

    public class AssetTaggingConfiguration : IEntityTypeConfiguration<AssetTaggingEntity>
    {
        public void Configure(EntityTypeBuilder<AssetTaggingEntity> builder)
        {
            builder.ToTable("AssetTaggings");
            builder.HasKey(e => e.Id);

            builder.Property(e => e.TagValue)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(e => e.Notes)
                .HasMaxLength(500);

            builder.HasIndex(e => e.TagValue);
            builder.HasIndex(e => e.AssetId);
            builder.HasIndex(e => e.StatusId);
            builder.HasIndex(e => e.TaggedById);
            builder.HasIndex(e => e.VerifiedById);

            builder.HasOne(e => e.Asset)
                .WithMany(a => a.Taggings)
                .HasForeignKey(e => e.AssetId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Status)
                .WithMany()
                .HasForeignKey(e => e.StatusId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.TaggedBy)
                .WithMany()
                .HasForeignKey(e => e.TaggedById)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.VerifiedBy)
                .WithMany()
                .HasForeignKey(e => e.VerifiedById)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }

    public class AssetTransactionConfiguration : IEntityTypeConfiguration<AssetTransactionEntity>
    {
        public void Configure(EntityTypeBuilder<AssetTransactionEntity> builder)
        {
            builder.HasIndex(e => e.PhysicalAssetId);
            builder.HasIndex(e => e.MemberId);

            builder.Property(e => e.CheckOutNotes).HasMaxLength(1000);
            builder.Property(e => e.CheckInNotes).HasMaxLength(1000);
            builder.Property(e => e.LateFee).HasPrecision(18, 2);
            builder.Property(e => e.DamageFee).HasPrecision(18, 2);
            builder.Property(e => e.ProcessingFee).HasPrecision(18, 2);

            builder.HasOne(e => e.Member)
                .WithMany(e => e.Transactions)
                .HasForeignKey(e => e.MemberId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();

            builder.HasOne(e => e.IssuedBy)
                .WithMany()
                .HasForeignKey(e => e.IssuedById)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.ReceivedBy)
                .WithMany()
                .HasForeignKey(e => e.ReceivedById)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.TransactionType)
                .WithMany()
                .HasForeignKey(e => e.TransactionTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Asset)
                .WithMany(e => e.Transactions)
                .HasForeignKey(e => e.PhysicalAssetId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();

            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }

    public class AssetAttributeConfiguration : IEntityTypeConfiguration<AssetAttributeEntity>
    {
        public void Configure(EntityTypeBuilder<AssetAttributeEntity> builder)
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Remarks).HasMaxLength(500);

            builder.HasIndex(e => e.AssetId);
            builder.HasIndex(e => e.AttributeTypeId);
            builder.HasIndex(e => e.AttributeValueId);

            builder.HasOne(e => e.Asset)
                .WithMany(a => a.Attributes)
                .HasForeignKey(e => e.AssetId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();

            builder.HasOne(e => e.AttributeType)
                .WithMany()
                .HasForeignKey(e => e.AttributeTypeId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();

            builder.HasOne(e => e.AttributeValue)
                .WithMany()
                .HasForeignKey(e => e.AttributeValueId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();

            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }
    public class AssetStatusConfiguration : IEntityTypeConfiguration<AssetStatusHistoryEntity>
    {
        public void Configure(EntityTypeBuilder<AssetStatusHistoryEntity> builder)
        {
            builder.HasKey(e => e.Id);

            builder.HasOne(e => e.SourceMaintenanceActivityResult)
                .WithMany()
                .HasForeignKey(e => e.SourceMaintenanceActivityResultId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }

    public class AssetComponentConfiguration : IEntityTypeConfiguration<AssetComponentEntity>
    {
        public void Configure(EntityTypeBuilder<AssetComponentEntity> builder)
        {
            builder.HasIndex(c => new { c.ParentAssetId})
                   .HasFilter("[RemovedAt] IS NULL");
            builder.ToTable(t => t.HasCheckConstraint("CK_Component_OneSource",
                "(CASE WHEN [CatalogId] IS NULL THEN 0 ELSE 1 END + " +
                " CASE WHEN [ChildAssetId] IS NULL THEN 0 ELSE 1 END) = 1"));
            builder.ToTable(t => t.HasCheckConstraint("CK_Component_TypeMatchesSource",
                "([ComponentType] = 1 AND [CatalogId] IS NOT NULL AND [ChildAssetId] IS NULL) OR " +
                "([ComponentType] = 2 AND [ChildAssetId] IS NOT NULL AND [CatalogId] IS NULL)"));
        }
    }


}