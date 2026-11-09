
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
        public int TagTypeId { get; set; }   // SystemEnumTypes.TagType

        // مقدار برچسب (شماره پلاک، کد AKS، ...)
        public string TagValue { get; set; } = string.Empty;

        // تاریخ الصاق
        public DateTime TaggingDate { get; set; }

        // تاریخ پایان الصاق
        public DateTime? ToDate { get; set; }   // ⭐ nullable: برچسب فعال تاریخ پایان ندارد

        // شخص الصاق‌کننده
        public int? TaggedById { get; set; }

        // وضعیت (فعال، منسوخ، ...)
        public int StatusId { get; set; }   // SystemEnumTypes.AssetTaggingStatus
        public int? LocationId { get; set; }   // ⭐ nullable: دارایی ممکن است مکان نداشته باشد

        // توضیحات
        public string? Notes { get; set; }

        // شخص تأییدکننده
        public int? VerifiedById { get; set; }
        public DateTime? VerifiedDate { get; set; }

        // روابط
        public virtual AssetEntity Asset { get; set; } = null!;
        public virtual LocationEntity? Location { get; set; }
        public virtual SystemEnumEntity TagType { get; set; } = null!;
        public virtual SystemEnumEntity Status { get; set; } = null!;
        public virtual UserEntity? TaggedBy { get; set; }   // ⭐ nullable (TaggedById هم nullable است)
        public virtual UserEntity? VerifiedBy { get; set; }
    }

}
