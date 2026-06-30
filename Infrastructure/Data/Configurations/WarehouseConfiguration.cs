using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations
{
    public class FiscalYearConfiguration : IEntityTypeConfiguration<FiscalYearEntity>
    {
        public void Configure(EntityTypeBuilder<FiscalYearEntity> builder)
        {
            builder.HasIndex(e => e.Year).IsUnique();

            builder.Property(e => e.Year).IsRequired();
            builder.Property(e => e.StartDate).IsRequired();
            builder.Property(e => e.EndDate).IsRequired();

            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }

    public class WarehouseConfiguration : IEntityTypeConfiguration<WarehouseEntity>
    {
        public void Configure(EntityTypeBuilder<WarehouseEntity> builder)
        {
            builder.HasIndex(e => e.Code).IsUnique();

            builder.Property(e => e.Code).IsRequired().HasMaxLength(50);
            builder.Property(e => e.Name).IsRequired().HasMaxLength(200);
            builder.Property(e => e.Description).HasMaxLength(1000);
            builder.Property(e => e.Address).HasMaxLength(500);
            builder.Property(e => e.City).HasMaxLength(100);
            builder.Property(e => e.State).HasMaxLength(100);
            builder.Property(e => e.ZipCode).HasMaxLength(20);
            builder.Property(e => e.Country).HasMaxLength(100);
            builder.Property(e => e.ContactPerson).HasMaxLength(200);
            builder.Property(e => e.Phone).HasMaxLength(20);
            builder.Property(e => e.Email).HasMaxLength(256);
            builder.Property(e => e.TotalCapacity).HasPrecision(18, 2);
            builder.Property(e => e.UsedCapacity).HasPrecision(18, 2);

            builder.HasOne(e => e.WarehouseType)
                .WithMany()
                .HasForeignKey(e => e.WarehouseTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.ParentWarehouse)
                .WithMany(e => e.ChildWarehouses)
                .HasForeignKey(e => e.ParentWarehouseId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }

    public class LocationConfiguration : IEntityTypeConfiguration<LocationEntity>
    {
        public void Configure(EntityTypeBuilder<LocationEntity> builder)
        {
            builder.HasIndex(e => new { e.WarehouseId, e.Code }).IsUnique();

            builder.Property(e => e.Code).IsRequired().HasMaxLength(100);
            builder.Property(e => e.Name).IsRequired().HasMaxLength(200);
            builder.Property(e => e.WarehouseId).IsRequired(false);
            builder.Property(e => e.Capacity).HasPrecision(18, 2);

            builder.HasOne(e => e.Warehouse)
                .WithMany()
                .HasForeignKey(e => e.WarehouseId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Parent)
                .WithMany(e => e.ChildLocations)
                .HasForeignKey(e => e.ParentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Type)
                .WithMany()
                .HasForeignKey(e => e.TypeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }

    public class PhysicalInventoryConfiguration : IEntityTypeConfiguration<PhysicalInventoryEntity>
    {
        public void Configure(EntityTypeBuilder<PhysicalInventoryEntity> builder)
        {
            builder.HasIndex(e => e.CountNumber).IsUnique();

            builder.Property(e => e.CountNumber).IsRequired().HasMaxLength(50);
            builder.Property(e => e.CountByName).HasMaxLength(200);
            builder.Property(e => e.VerifiedByName).HasMaxLength(200);
            builder.Property(e => e.ApprovedByName).HasMaxLength(200);
            builder.Property(e => e.Remarks).HasMaxLength(1000);
            builder.Property(e => e.Conclusion).HasMaxLength(2000);
            builder.Property(e => e.AttachmentIds).HasMaxLength(500);
            builder.Property(e => e.TotalVarianceValue).HasPrecision(18, 2);
            builder.Property(e => e.VariancePercentage).HasPrecision(5, 2);

            builder.HasOne(e => e.Warehouse)
                .WithMany()
                .HasForeignKey(e => e.WarehouseId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Location)
                .WithMany()
                .HasForeignKey(e => e.LocationId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.FiscalYear)
                .WithMany()
                .HasForeignKey(e => e.FiscalYearId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.CountType)
                .WithMany()
                .HasForeignKey(e => e.CountTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Status)
                .WithMany()
                .HasForeignKey(e => e.StatusId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }

    public class PhysicalInventoryItemConfiguration : IEntityTypeConfiguration<PhysicalInventoryItemEntity>
    {
        public void Configure(EntityTypeBuilder<PhysicalInventoryItemEntity> builder)
        {
            builder.HasIndex(e => new { e.PhysicalInventoryId, e.CatalogId, e.BatchNumber });

            builder.Ignore(e => e.Variance);
            builder.Ignore(e => e.VariancePercentage);
            builder.Ignore(e => e.AbsoluteVariance);
            builder.Ignore(e => e.SystemValue);
            builder.Ignore(e => e.PhysicalValue);
            builder.Ignore(e => e.VarianceValue);

            builder.Property(e => e.BatchNumber).HasMaxLength(50);
            builder.Property(e => e.LotNumber).HasMaxLength(50);
            builder.Property(e => e.SerialNumbers).HasMaxLength(500);
            builder.Property(e => e.RecountReason).HasMaxLength(500);
            builder.Property(e => e.VarianceExplanation).HasMaxLength(1000);
            builder.Property(e => e.CountedBy).HasMaxLength(200);
            builder.Property(e => e.VerifiedBy).HasMaxLength(200);
            builder.Property(e => e.Remarks).HasMaxLength(1000);
            builder.Property(e => e.SystemQuantity).HasPrecision(18, 3);
            builder.Property(e => e.PhysicalQuantity).HasPrecision(18, 3);
            builder.Property(e => e.UnitCost).HasPrecision(18, 2);
            builder.Property(e => e.OriginalCountQuantity).HasPrecision(18, 3);

            builder.HasOne(e => e.PhysicalInventory)
                .WithMany(e => e.Items)
                .HasForeignKey(e => e.PhysicalInventoryId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Catalog)
                .WithMany()
                .HasForeignKey(e => e.CatalogId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.InventoryBalance)
                .WithMany()
                .HasForeignKey(e => e.InventoryBalanceId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.StorageLocation)
                .WithMany()
                .HasForeignKey(e => e.StorageLocationId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.VarianceResolution)
                .WithMany()
                .HasForeignKey(e => e.VarianceResolutionId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.ItemCondition)
                .WithMany()
                .HasForeignKey(e => e.ItemConditionId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }

    public class InventoryBalanceConfiguration : IEntityTypeConfiguration<InventoryBalanceEntity>
    {
        public void Configure(EntityTypeBuilder<InventoryBalanceEntity> builder)
        {
            builder.HasIndex(e => new { e.WarehouseId, e.CatalogId, e.LocationId, e.BatchNumber })
                .IsUnique()
                .HasFilter("[BatchNumber] IS NOT NULL");

            builder.HasIndex(e => new { e.WarehouseId, e.CatalogId, e.LocationId })
                .IsUnique()
                .HasFilter("[BatchNumber] IS NULL");

            builder.Property(e => e.BatchNumber).HasMaxLength(50);
            builder.Property(e => e.LotNumber).HasMaxLength(50);
            builder.Property(e => e.CostMethod).HasMaxLength(20);
            builder.Property(e => e.QuantityOnHand).HasPrecision(18, 3);
            builder.Property(e => e.QuantityReserved).HasPrecision(18, 3);
            builder.Property(e => e.QuantityInTransit).HasPrecision(18, 3);
            builder.Property(e => e.UnitCost).HasPrecision(18, 2);

            builder.HasOne(e => e.Catalog)
                .WithMany(e => e.InventoryBalances)
                .HasForeignKey(e => e.CatalogId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Warehouse)
                .WithMany(e => e.InventoryBalances)
                .HasForeignKey(e => e.WarehouseId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.StorageLocation)
                .WithMany(e => e.InventoryBalances)
                .HasForeignKey(e => e.LocationId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }

    public class StockDocumentConfiguration : IEntityTypeConfiguration<StockDocumentEntity>
    {
        public void Configure(EntityTypeBuilder<StockDocumentEntity> builder)
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.DocumentNumber).IsRequired().HasMaxLength(50);
            builder.Property(e => e.CurrencyCode).IsRequired().HasMaxLength(3);
            builder.Property(e => e.ReferenceId).HasMaxLength(50);
            builder.Property(e => e.ReferenceType).HasMaxLength(50);
            builder.Property(e => e.ReferenceNumber).HasMaxLength(50);
            builder.Property(e => e.FromParty).HasMaxLength(200);
            builder.Property(e => e.FromPartyId).HasMaxLength(50);
            builder.Property(e => e.ToParty).HasMaxLength(200);
            builder.Property(e => e.ToPartyId).HasMaxLength(50);
            builder.Property(e => e.SupplierId).HasMaxLength(50);
            builder.Property(e => e.SupplierName).HasMaxLength(200);
            builder.Property(e => e.SupplierInvoiceNumber).HasMaxLength(50);
            builder.Property(e => e.DeliveryNoteNumber).HasMaxLength(50);
            builder.Property(e => e.Carrier).HasMaxLength(100);
            builder.Property(e => e.TrackingNumber).HasMaxLength(100);
            builder.Property(e => e.Purpose).HasMaxLength(200);
            builder.Property(e => e.Department).HasMaxLength(100);
            builder.Property(e => e.GLAccountCode).HasMaxLength(50);
            builder.Property(e => e.Notes).HasMaxLength(1000);
            builder.Property(e => e.RejectionReason).HasMaxLength(500);
            builder.Property(e => e.TotalAmount).HasPrecision(18, 2);

            builder.HasIndex(e => e.DocumentNumber).IsUnique();
            builder.HasIndex(e => e.DocumentTypeId);
            builder.HasIndex(e => e.StatusId);
            builder.HasIndex(e => e.WarehouseId);
            builder.HasIndex(e => e.FiscalYearId);
            builder.HasIndex(e => e.WorkOrderId);
            builder.HasIndex(e => e.WorkOrderTaskId);

            builder.HasOne(e => e.DocumentType)
                .WithMany()
                .HasForeignKey(e => e.DocumentTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Status)
                .WithMany()
                .HasForeignKey(e => e.StatusId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Warehouse)
                .WithMany()
                .HasForeignKey(e => e.WarehouseId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.FiscalYear)
                .WithMany()
                .HasForeignKey(e => e.FiscalYearId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.CostCenter)
               .WithMany(cc => cc.StockDocuments)  
               .HasForeignKey(e => e.CostCenterId)
               .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(e => e.CostCenterId);

            builder.HasOne(e => e.WorkOrder)
                .WithMany(wo => wo.StockDocuments)
                .HasForeignKey(e => e.WorkOrderId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.WorkOrderTask)
                .WithMany(wot => wot.StockDocuments)
                .HasForeignKey(e => e.WorkOrderTaskId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }

    public class StockDocumentItemConfiguration : IEntityTypeConfiguration<StockDocumentItemEntity>
    {
        public void Configure(EntityTypeBuilder<StockDocumentItemEntity> builder)
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Quantity).HasPrecision(18, 3);
            builder.Property(e => e.UnitCost).HasPrecision(18, 2);
            builder.Property(e => e.OrderedQuantity).HasPrecision(18, 3);
            builder.Property(e => e.AcceptedQuantity).HasPrecision(18, 3);
            builder.Property(e => e.RejectedQuantity).HasPrecision(18, 3);
            builder.Property(e => e.UnitOfMeasure).HasMaxLength(20);
            builder.Property(e => e.BatchNumber).HasMaxLength(50);
            builder.Property(e => e.LotNumber).HasMaxLength(50);
            builder.Property(e => e.SerialNumbers).HasMaxLength(500);
            builder.Property(e => e.QualityRemarks).HasMaxLength(500);
            builder.Property(e => e.Notes).HasMaxLength(500);

            builder.HasIndex(e => e.StockDocumentId);
            builder.HasIndex(e => e.CatalogId);
            builder.HasIndex(e => e.InventoryBalanceId);
            builder.HasIndex(e => e.FromLocationId);
            builder.HasIndex(e => e.ToLocationId);
            builder.HasIndex(e => e.FromWarehouseId);
            builder.HasIndex(e => e.ToWarehouseId);

            builder.HasOne(e => e.StockDocument)
                .WithMany(d => d.Items)
                .HasForeignKey(e => e.StockDocumentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Catalog)
                .WithMany()
                .HasForeignKey(e => e.CatalogId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.InventoryBalance)
                .WithMany()
                .HasForeignKey(e => e.InventoryBalanceId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.FromLocation)
                .WithMany()
                .HasForeignKey(e => e.FromLocationId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.ToLocation)
                .WithMany()
                .HasForeignKey(e => e.ToLocationId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.FromWarehouse)
                .WithMany()
                .HasForeignKey(e => e.FromWarehouseId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.ToWarehouse)
                .WithMany()
                .HasForeignKey(e => e.ToWarehouseId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }
}