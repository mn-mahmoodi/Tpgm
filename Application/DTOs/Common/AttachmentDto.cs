

using Core.Entities;
using Core.Enums;
using Microsoft.AspNetCore.Http;

namespace Application.DTOs.Common
{
    public class AttachmentDto : BaseDto<int>
    {
        // ⭐ enum (ReferenceTypeId و AttachmentTypeId حذف شدند)
        public ReferenceType ReferenceType { get; set; }
        public AttachmentType AttachmentType { get; set; }

        public int ReferenceId { get; set; }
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

        public int? SourceAttachmentId { get; set; }
        public int? OwnerType { get; set; }
        public bool IsInherited { get; set; }
        public bool IsOverridden { get; set; }
    }

}
