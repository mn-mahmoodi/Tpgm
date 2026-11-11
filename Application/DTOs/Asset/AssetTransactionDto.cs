using Core.Entities;
using Core.Enums;

namespace Application.DTOs.Asset
{
    public class AssetTransactionDto : BaseDto<int>
    {
        public int AssetId { get; set; }                     // Note: entity uses PhysicalAssetId — mapping explicit
        public int MemberId { get; set; }

        // ⭐ enum (already was enum in old DTO)
        public TransactionType TransactionType { get; set; }
        public TransactionStatus Status { get; set; }
        public Condition? CheckOutCondition { get; set; }
        public Condition? CheckInCondition { get; set; }

        public DateTime TransactionDate { get; set; }
        public DateTime? DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public int RenewalCount { get; set; }
        public int? BorrowingPolicyId { get; set; }
        public string? Notes { get; set; }
        public decimal? FineAmount { get; set; }
        public bool IsFineCleared { get; set; }

        // Names
        public string? AssetNumber { get; set; }
        public string? CatalogItemTitle { get; set; }
        public string? MemberName { get; set; }
        public string? TransactionTypeName { get; set; }
        public string? StatusName { get; set; }
    }

}

