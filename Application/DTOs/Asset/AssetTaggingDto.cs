using Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs.Asset
{
    public class AssetTaggingDto : BaseDto
    {
        public int AssetId { get; set; }
        public string? AssetNumber { get; set; }

        public TagType TagType { get; set; }
        public string? TagTypeName { get; set; }

        public string TagValue { get; set; } = string.Empty;
        public DateTime TaggingDate { get; set; }
        public DateTime? ToDate { get; set; }

        public AssetTaggingStatus Status { get; set; }
        public string? StatusName { get; set; }

        public int? LocationId { get; set; }
        public string? LocationName { get; set; }

        public int? TaggedById { get; set; }
        public string? TaggedByName { get; set; }

        public int? VerifiedById { get; set; }
        public string? VerifiedByName { get; set; }
        public DateTime? VerifiedDate { get; set; }

        public string? Notes { get; set; }
    }

    public class AssetTaggingCreateDto
    {
        public int AssetId { get; set; }
        public TagType TagType { get; set; }
        public string TagValue { get; set; } = string.Empty;
        public DateTime TaggingDate { get; set; } = DateTime.UtcNow;
        public int? LocationId { get; set; }
        public string? Notes { get; set; }
    }
}
