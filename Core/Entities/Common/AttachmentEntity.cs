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
        public int ReferenceTypeId { get; set; }   // SystemEnumTypes (نوع مرجع)
        public int ReferenceId { get; set; }       // کلید مرجع

        public int AttachmentTypeId { get; set; }  // SystemEnumTypes (نوع فایل)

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

        public virtual SystemEnumEntity ReferenceType { get; set; } = null!;
        public virtual SystemEnumEntity AttachmentType { get; set; } = null!;

    }
}
