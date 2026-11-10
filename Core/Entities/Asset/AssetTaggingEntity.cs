
using Core.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Entities
{
    /// <summary>
    /// پلاک‌گذاری اموال
    /// </summary>
    public class AssetTaggingEntity : BaseEntity
    {
        public int AssetId { get; set; }

        // نوع برچسب (پلاک اموال، AKS، بارکد، RFID و ...)
        public TagType TagType { get; set; } = TagType.AssetTag;   // ⭐ enum (TagType) — smallint؛ جایگزین TagTypeId + navigation

        // مقدار برچسب (شماره پلاک، کد AKS، ...)
        public string TagValue { get; set; } = string.Empty;

        // تاریخ الصاق
        public DateTime TaggingDate { get; set; }

        // تاریخ پایان الصاق
        public DateTime? ToDate { get; set; }   // ⭐ nullable: برچسب فعال تاریخ پایان ندارد

        // شخص الصاق‌کننده
        public int? TaggedById { get; set; }

        // وضعیت (فعال، منسوخ، ...)
        public AssetTaggingStatus Status { get; set; } = AssetTaggingStatus.Pending;   // ⭐ enum (AssetTaggingStatus) — smallint؛ جایگزین StatusId + navigation
        public int? LocationId { get; set; }   // ⭐ nullable: دارایی ممکن است مکان نداشته باشد

        // توضیحات
        public string? Notes { get; set; }

        // شخص تأییدکننده
        public int? VerifiedById { get; set; }
        public DateTime? VerifiedDate { get; set; }

        // روابط
        public virtual AssetEntity Asset { get; set; } = null!;
        public virtual LocationEntity? Location { get; set; }
        public virtual UserEntity? TaggedBy { get; set; }   // ⭐ nullable (TaggedById هم nullable است)
        public virtual UserEntity? VerifiedBy { get; set; }
    }

    /// <summary>نوع برچسب. مقدارها = Code رکوردهای SystemEnums (ریشهٔ «TagType»)؛ در دیتابیس به‌صورت smallint ذخیره می‌شود.</summary>
    [SystemEnumFamily("TagType", Title = "نوع برچسب", Description = "پلاک اموال، AKS، بارکد، RFID و ...")]
    public enum TagType : short
    {
        [EnumMeta("پلاک اموال", Description = "پلاک شناسایی اموال")]
        AssetTag = 520,
        [EnumMeta("کد AKS", Description = "کد مبتنی بر محل نیروگاه")]
        AKS = 521,
        [EnumMeta("بارکد", Description = "بارکد")]
        Barcode = 522,
        [EnumMeta("RFID", Description = "برچسب RFID")]
        RFID = 523,
    }

    /// <summary>وضعیت پلاک. مقدارها = Code رکوردهای SystemEnums (ریشهٔ «AssetTaggingStatus»)؛ در دیتابیس به‌صورت smallint ذخیره می‌شود.</summary>
    [SystemEnumFamily("AssetTaggingStatus", Title = "وضعیت پلاک", Description = "در انتظار، پلاک‌گذاری‌شده، تأیید")]
    public enum AssetTaggingStatus : short
    {
        [EnumMeta("در انتظار", Description = "در انتظار پلاک‌گذاری")]
        Pending = 420,
        [EnumMeta("پلاک‌گذاری‌شده", Description = "پلاک‌گذاری شده")]
        Tagged = 421,
        [EnumMeta("تأیید", Description = "تأیید شده")]
        Verified = 422,
    }


}
