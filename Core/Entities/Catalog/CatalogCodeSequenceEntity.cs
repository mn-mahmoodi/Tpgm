using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Core.Entities.Catalog
{
    /// <summary>
    /// شمارندهٔ کد آیتم‌های کاتالوگ. یک سطر برای کدینگ مرکزی (OrganizationUnitId = null)
    /// و یک سطر برای هر واحدی که کدینگ اختصاصی دارد (Prefix مثل "U-IT-").
    /// تولید کد باید در تراکنش و با RowVersion/قفل انجام شود تا دو کاربر کد تکراری نگیرند.
    /// </summary>
    public class CatalogCodeSequenceEntity : BaseEntity
    {
        /// <summary>null = توالی سراسری (واحد کدینگ سازمان)</summary>
        public int? OrganizationUnitId { get; set; }

        [Required, MaxLength(20)]
        public string Prefix { get; set; } = string.Empty;

        public int LastNumber { get; set; }

        /// <summary>تعداد ارقام شمارنده (مثلاً 6 → 000123)</summary>
        public int Padding { get; set; } = 6;

        [Timestamp]
        public byte[]? RowVersion { get; set; }

        public virtual OrganizationUnitEntity? OrganizationUnit { get; set; }
    }

}
