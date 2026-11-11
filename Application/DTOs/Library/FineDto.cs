using Core.Entities;
using Core.Enums;

namespace Application.DTOs.Library
{
    public class FineDto : BaseDto<int>
    {
        public int MemberId { get; set; }
        public int? AssetId { get; set; }
        public int? TransactionId { get; set; }

        // ⭐ enum (already was)
        public FineType FineType { get; set; }

        public decimal Amount { get; set; }
        public decimal AmountPaid { get; set; }
        public decimal Balance { get; set; }
        public DateTime IssuedDate { get; set; }
        public DateTime? DueDate { get; set; }
        public DateTime? PaidDate { get; set; }
        public string Description { get; set; } = string.Empty;
        public string? Notes { get; set; }
        public bool IsWaived { get; set; }
        public string? WaivedReason { get; set; }
        public int? WaivedById { get; set; }
        public DateTime? WaivedDate { get; set; }

        public string? MemberName { get; set; }
        public string? AssetNumber { get; set; }
        public string? FineTypeName { get; set; }
    }

}

