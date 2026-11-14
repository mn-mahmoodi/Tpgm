using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Data.Configurations
{

    internal static class ShareableExtensions
    {
        public static void ConfigureShareable<T>(this EntityTypeBuilder<T> b)
            where T : class, IShareable
        {
            b.HasOne(e => e.OwnerOrgUnit)
                .WithMany()
                .HasForeignKey("OwnerOrgUnitId")
                .OnDelete(DeleteBehavior.Restrict);

            b.HasOne(e => e.VisibilityChangedBy)
                .WithMany()
                .HasForeignKey("VisibilityChangedById")
                .OnDelete(DeleteBehavior.SetNull);

            b.HasIndex("OwnerOrgUnitId", "Visibility");
        }
    }
}
