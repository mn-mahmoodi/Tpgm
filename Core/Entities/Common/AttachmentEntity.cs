using Core.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Entities
{
    /// <summary>
    /// پیوست عمومی (فایل، تصویر، صدا، ویدئو، سند)
    /// </summary>
    public class AttachmentEntity : BaseEntity
    {
        public ReferenceType ReferenceType { get; set; } = ReferenceType.Catalogs;   // ⭐ enum (FK_RefrenceType) — smallint؛ جایگزین ReferenceTypeId + navigation
        public int ReferenceId { get; set; }       // کلید مرجع

        public AttachmentType AttachmentType { get; set; } = AttachmentType.Document;   // ⭐ enum (AttachmentType) — smallint؛ جایگزین AttachmentTypeId + navigation

        public string FileUrl { get; set; } = string.Empty;
        public string? ThumbnailUrl { get; set; }
        public string? FileName { get; set; }
        public string? MimeType { get; set; }
        public long? FileSize { get; set; }
        public int? DurationSeconds { get; set; }
        public int? Width { get; set; }
        public int? Height { get; set; }

        public int SortOrder { get; set; }
        public bool IsPrimary { get; set; }

        public string? Title { get; set; }
        public string? AltText { get; set; }
        public string? Description { get; set; }
        public string? Tags { get; set; }

        // ===== Inheritance =====
        public int? SourceAttachmentId { get; set; }
        public int? OwnerType { get; set; }  // 0=Original, 1=CatalogOwned, 2=AssetOwned
        public bool IsInherited { get; set; }
        public bool IsOverridden { get; set; }


    }

    /// <summary>نوع فایل پیوست. مقدارها = Code رکوردهای SystemEnums (ریشهٔ «AttachmentType»)؛ در دیتابیس به‌صورت smallint ذخیره می‌شود.</summary>
    [SystemEnumFamily("AttachmentType", Title = "نوع فایل پیوست", Description = "تصویر، ویدئو یا صوت، امضاء، مستندات")]
    public enum AttachmentType : short
    {
        [EnumMeta("تصویر")]
        Image = 1681,   // ⚠️ Code در SystemEnums تکراری بود (1) و به 2 تغییر یافت؛ مهاجرت بر اساس Name است
        [EnumMeta("ویدئو")]
        Video = 1682,   // ⚠️ Code در SystemEnums تکراری بود (2) و به 3 تغییر یافت؛ مهاجرت بر اساس Name است
        [EnumMeta("صوت")]
        Voice = 1683,   // ⚠️ Code در SystemEnums تکراری بود (3) و به 4 تغییر یافت؛ مهاجرت بر اساس Name است
        [EnumMeta("امضاء")]
        Signature = 1684,   // ⚠️ Code در SystemEnums تکراری بود (4) و به 5 تغییر یافت؛ مهاجرت بر اساس Name است
        [EnumMeta("مستندات")]
        Document = 1685,
    }

}
