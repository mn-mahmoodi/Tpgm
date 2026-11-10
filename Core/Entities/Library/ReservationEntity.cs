using Core.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Entities
{
    /// <summary>
    /// رزرو
    /// </summary>
    public class ReservationEntity : BaseEntity
    {
        public int CatalogId { get; set; }
        public int? PhysicalAssetId { get; set; }
        public int MemberId { get; set; }

        public DateTime ReservationDate { get; set; }
        public DateTime? NotifyByDate { get; set; }
        public DateTime? PickupByDate { get; set; }
        public DateTime? CancellationDate { get; set; }

        public ReservationStatus Status { get; set; } = ReservationStatus.Pending;   // ⭐ enum (ReservationStatus) — smallint؛ جایگزین StatusId + navigation
        public int PositionInQueue { get; set; }
        public string? Notes { get; set; }

        public bool NotificationSent { get; set; }
        public DateTime? NotificationDate { get; set; }
        public NotificationMethod NotificationMethod { get; set; } = NotificationMethod.Email;   // ⭐ enum (NotificationMethod) — smallint؛ جایگزین NotificationMethodId + navigation

        public virtual CatalogEntity Catalog { get; set; } = null!;
        public virtual AssetEntity? Asset { get; set; }
        public virtual MemberEntity Member { get; set; } = null!;
    }

    /// <summary>وضعیت رزرو. مقدارها = Code رکوردهای SystemEnums (ریشهٔ «ReservationStatus»)؛ در دیتابیس به‌صورت smallint ذخیره می‌شود.</summary>
    [SystemEnumFamily("ReservationStatus", Title = "وضعیت رزرو", Description = "مراحل مختلف رزرو")]
    public enum ReservationStatus : short
    {
        [EnumMeta("در انتظار", Description = "درخواست رزرو ثبت شده")]
        Pending = 180,
        [EnumMeta("آماده تحویل", Description = "آماده برای تحویل به کاربر")]
        ReadyForPickup = 181,
        [EnumMeta("لغو‌شده", Description = "رزرو لغو شده")]
        Cancelled = 182,
        [EnumMeta("تکمیل‌شده", Description = "رزرو تکمیل و تحویل داده شده")]
        Fulfilled = 183,
    }

}
