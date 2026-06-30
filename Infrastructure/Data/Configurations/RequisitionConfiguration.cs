using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations
{
    public class MaterialRequisitionConfiguration : IEntityTypeConfiguration<MaterialRequisitionEntity>
    {
        public void Configure(EntityTypeBuilder<MaterialRequisitionEntity> builder)
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.RequisitionNumber).IsRequired().HasMaxLength(50);
            builder.Property(e => e.DeliveryAddress).HasMaxLength(500);
            builder.Property(e => e.Notes).HasMaxLength(1000);

            builder.HasIndex(e => e.RequisitionNumber).IsUnique();
            builder.HasIndex(e => e.RequesterId);
            builder.HasIndex(e => e.StatusId);
            builder.HasIndex(e => e.PriorityId);
            builder.HasIndex(e => e.WarehouseId);
            builder.HasIndex(e => e.CostCenterId);
            builder.HasIndex(e => e.ApprovedById);
            builder.HasIndex(e => e.RequiredDate);

            builder.HasOne(e => e.Requester)
                .WithMany()
                .HasForeignKey(e => e.RequesterId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.ApprovedBy)
                .WithMany()
                .HasForeignKey(e => e.ApprovedById)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Warehouse)
                .WithMany()
                .HasForeignKey(e => e.WarehouseId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.CostCenter)
                .WithMany(mc => mc.MaterialRequisitions)
                .HasForeignKey(e => e.CostCenterId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Status)
                .WithMany()
                .HasForeignKey(e => e.StatusId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Priority)
                .WithMany()
                .HasForeignKey(e => e.PriorityId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(e => e.Items)
                .WithOne(i => i.Requisition)
                .HasForeignKey(i => i.MaterialRequisitionId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(e => e.PurchaseRequisitionLinks)
                .WithOne(link => link.MaterialRequisition)
                .HasForeignKey(link => link.MaterialRequisitionId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(e => e.IssuedDocuments)
                .WithMany()
                .UsingEntity(j => j.ToTable("MaterialRequisitionStockDocuments"));

            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }

    public class MaterialRequisitionItemConfiguration : IEntityTypeConfiguration<MaterialRequisitionItemEntity>
    {
        public void Configure(EntityTypeBuilder<MaterialRequisitionItemEntity> builder)
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.QuantityRequested).HasPrecision(18, 3);
            builder.Property(e => e.QuantityApproved).HasPrecision(18, 3);
            builder.Property(e => e.QuantityIssued).HasPrecision(18, 3);
            builder.Property(e => e.UnitOfMeasure).HasMaxLength(20);
            builder.Property(e => e.Remarks).HasMaxLength(500);

            builder.HasIndex(e => e.MaterialRequisitionId);
            builder.HasIndex(e => e.CatalogId);

            builder.HasOne(e => e.Requisition)
                .WithMany(r => r.Items)
                .HasForeignKey(e => e.MaterialRequisitionId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Catalog)
                .WithMany()
                .HasForeignKey(e => e.CatalogId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }

    public class PurchaseRequisitionConfiguration : IEntityTypeConfiguration<PurchaseRequisitionEntity>
    {
        public void Configure(EntityTypeBuilder<PurchaseRequisitionEntity> builder)
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.PurchaseRequisitionNumber).IsRequired().HasMaxLength(50);
            builder.Property(e => e.Justification).HasMaxLength(1000);
            builder.Property(e => e.Notes).HasMaxLength(1000);

            builder.HasIndex(e => e.PurchaseRequisitionNumber).IsUnique();
            builder.HasIndex(e => e.RequesterId);
            builder.HasIndex(e => e.StatusId);
            builder.HasIndex(e => e.PriorityId);
            builder.HasIndex(e => e.PurposeId);
            builder.HasIndex(e => e.WarehouseId);
            builder.HasIndex(e => e.ApprovedById);
            builder.HasIndex(e => e.ReceivedDocumentId);
            builder.HasIndex(e => e.RequiredDate);

            builder.HasOne(e => e.Requester)
                .WithMany()
                .HasForeignKey(e => e.RequesterId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.ApprovedBy)
                .WithMany()
                .HasForeignKey(e => e.ApprovedById)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Warehouse)
                .WithMany()
                .HasForeignKey(e => e.WarehouseId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Status)
                .WithMany()
                .HasForeignKey(e => e.StatusId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Priority)
                .WithMany()
                .HasForeignKey(e => e.PriorityId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Purpose)
                .WithMany()
                .HasForeignKey(e => e.PurposeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.ReceivedDocument)
                .WithMany()
                .HasForeignKey(e => e.ReceivedDocumentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(e => e.Items)
                .WithOne(i => i.Requisition)
                .HasForeignKey(i => i.PurchaseRequisitionId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(e => e.MaterialRequisitionLinks)
                .WithOne(link => link.PurchaseRequisition)
                .HasForeignKey(link => link.PurchaseRequisitionId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }

    public class PurchaseRequisitionItemConfiguration : IEntityTypeConfiguration<PurchaseRequisitionItemEntity>
    {
        public void Configure(EntityTypeBuilder<PurchaseRequisitionItemEntity> builder)
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Quantity).HasPrecision(18, 3);
            builder.Property(e => e.EstimatedUnitCost).HasPrecision(18, 2);
            builder.Property(e => e.UnitOfMeasure).HasMaxLength(20);
            builder.Property(e => e.Remarks).HasMaxLength(500);

            builder.HasIndex(e => e.PurchaseRequisitionId);
            builder.HasIndex(e => e.CatalogId);

            builder.HasOne(e => e.Requisition)
                .WithMany(r => r.Items)
                .HasForeignKey(e => e.PurchaseRequisitionId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Catalog)
                .WithMany()
                .HasForeignKey(e => e.CatalogId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }

    public class PurchaseMaterialRequisitionConfiguration : IEntityTypeConfiguration<PurchaseRequisitionMaterialRequisitionEntity>
    {
        public void Configure(EntityTypeBuilder<PurchaseRequisitionMaterialRequisitionEntity> builder)
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.QuantityAllocated).HasPrecision(18, 3);
            builder.Property(e => e.Remarks).HasMaxLength(500);

            builder.HasIndex(e => e.PurchaseRequisitionId);
            builder.HasIndex(e => e.MaterialRequisitionId);

            builder.HasOne(e => e.PurchaseRequisition)
                .WithMany(pr => pr.MaterialRequisitionLinks)
                .HasForeignKey(e => e.PurchaseRequisitionId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.MaterialRequisition)
                .WithMany(mr => mr.PurchaseRequisitionLinks)
                .HasForeignKey(e => e.MaterialRequisitionId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }
}