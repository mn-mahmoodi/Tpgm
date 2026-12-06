
using Core.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Entities
{
    public class AssetTaggingEntity : BaseEntity
    {
        public int AssetId { get; set; }

        public TagType TagType { get; set; } = TagType.AssetTag;

        public string TagValue { get; set; } = string.Empty;

        public DateTime TaggingDate { get; set; }
        public DateTime? ToDate { get; set; }

        public int? TaggedById { get; set; }
        public AssetTaggingStatus Status { get; set; } = AssetTaggingStatus.Pending;
        public int? LocationId { get; set; }

        public string? Notes { get; set; }

        public int? VerifiedById { get; set; }
        public DateTime? VerifiedDate { get; set; }

        public virtual AssetEntity Asset { get; set; } = null!;
        public virtual LocationEntity? Location { get; set; }
        public virtual UserEntity? TaggedBy { get; set; }
        public virtual UserEntity? VerifiedBy { get; set; }
    }

    public enum TagType : short
    {
        [EnumMeta("پلاک اموال")]
        AssetTag = 520,

        [EnumMeta("کد AKS")]
        AKS = 521,

        [EnumMeta("بارکد")]
        Barcode = 522,

        [EnumMeta("RFID")]
        RFID = 523
    }

    public enum AssetTaggingStatus : short
    {
        [EnumMeta("در انتظار")]
        Pending = 420,

        [EnumMeta("پلاک‌گذاری‌شده")]
        Tagged = 421,

        [EnumMeta("تأیید شده")]
        Verified = 422
    }


}
