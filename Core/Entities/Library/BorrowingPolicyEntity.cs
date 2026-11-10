using Core.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Entities
{
    /// <summary>
    /// سیاست امانت
    /// </summary>
    public class BorrowingPolicyEntity : BaseEntity
    {
        public int? CatalogItemId { get; set; }
        public int? CategoryId { get; set; }
        public MemberType? MemberType { get; set; }   // ⭐ enum (MemberType) — smallint؛ جایگزین MemberTypeId + navigation

        public int BorrowingPeriodDays { get; set; } = 14;
        public int MaxRenewals { get; set; } = 2;
        public int RenewalPeriodDays { get; set; } = 14;
        public int MaxItemsPerMember { get; set; } = 10;
        public int MaxReservationsPerMember { get; set; } = 5;
        public int ReservationHoldDays { get; set; } = 3;

        public decimal DailyLateFee { get; set; }
        public decimal MaxLateFee { get; set; }
        public decimal DamageFeeMultiplier { get; set; } = 1.5m;
        public decimal LostItemFeeMultiplier { get; set; } = 2.0m;

        public bool AllowRenewals { get; set; } = true;
        public bool AllowReservations { get; set; } = true;
        public bool AllowHolds { get; set; } = true;
        public int MinimumMembershipDays { get; set; } = 0;

        public virtual CatalogEntity? CatalogItem { get; set; }
        public virtual CatalogCategoryEntity? Category { get; set; }
    }

}
