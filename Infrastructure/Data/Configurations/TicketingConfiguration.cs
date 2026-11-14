using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations
{
    public class TicketConfiguration : IEntityTypeConfiguration<TicketEntity>
    {
        public void Configure(EntityTypeBuilder<TicketEntity> builder)
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Title).IsRequired().HasMaxLength(200);
            builder.Property(e => e.Description).HasMaxLength(2000);
            builder.Property(e => e.Location).HasMaxLength(500);
            builder.Property(e => e.Resolution).HasMaxLength(2000);

            builder.HasIndex(e => e.Category);
            builder.HasIndex(e => e.Priority);
            builder.HasIndex(e => e.Status);
            builder.HasIndex(e => e.AssignedToId);
            builder.HasIndex(e => e.AssetId);
            builder.HasIndex(e => e.CatalogId);
            builder.HasIndex(e => e.WorkOrderId);
            builder.HasIndex(e => e.CreatedById);

            builder.HasOne(e => e.AssignedTo)
                .WithMany()
                .HasForeignKey(e => e.AssignedToId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Asset)
                .WithMany()
                .HasForeignKey(e => e.AssetId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Catalog)
                .WithMany()
                .HasForeignKey(e => e.CatalogId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.WorkOrder)
                .WithOne(wo => wo.Ticket)
                .HasForeignKey<TicketEntity>(e => e.WorkOrderId)
                .OnDelete(DeleteBehavior.Restrict);


            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }

    public class CommentConfiguration : IEntityTypeConfiguration<CommentEntity>
    {
        public void Configure(EntityTypeBuilder<CommentEntity> builder)
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Comment).IsRequired().HasMaxLength(4000);

            builder.HasIndex(e => e.IsInternal);

            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }


}