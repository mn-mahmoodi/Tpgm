using Core.Entities;
using Core.Enums;

namespace Application.DTOs.Library
{
    public class ReservationDto : BaseDto<int>
    {
        public int MemberId { get; set; }
        public int CatalogItemId { get; set; }
        public int? AssetId { get; set; }
        public DateTime ReservationDate { get; set; }
        public DateTime? ExpiryDate { get; set; }

        // ⭐ enum (already was)
        public ReservationStatus Status { get; set; }
        public NotificationMethod NotificationMethod { get; set; }

        public int QueuePosition { get; set; }
        public string? Notes { get; set; }
        public DateTime? NotifiedDate { get; set; }
        public DateTime? PickupDeadline { get; set; }

        public string? MemberName { get; set; }
        public string? CatalogItemCode { get; set; }
        public string? CatalogItemTitle { get; set; }
        public string? AssetNumber { get; set; }
        public string? StatusName { get; set; }
    }

}

