using Core.Entities;
using Core.Enums;

namespace Application.DTOs.Library
{
    public class MemberDto : BaseDto<int>
    {
        public int PersonId { get; set; }
        public string MemberNumber { get; set; } = string.Empty;

        // ⭐ enum (already was)
        public MemberType MemberType { get; set; }
        public MemberStatus Status { get; set; }
        public NotificationMethod NotificationPreferences { get; set; }

        public string? Department { get; set; }
        public int? WarehouseId { get; set; }
        public DateTime JoinDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public int MaxBorrowLimit { get; set; }
        public int CurrentBorrowedCount { get; set; }
        public decimal MaxFineLimit { get; set; }
        public decimal CurrentFineAmount { get; set; }
        public bool CanBorrow { get; set; }
        public string? Notes { get; set; }

        public string? PersonName { get; set; }
        public string? PersonLastName { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? WarehouseName { get; set; }
        public string? MemberTypeName { get; set; }
        public string? StatusName { get; set; }
    }

}

