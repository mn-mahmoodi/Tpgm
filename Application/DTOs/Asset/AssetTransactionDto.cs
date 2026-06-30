using Core.Enums;

namespace Application.DTOs.Asset
{
    public class AssetTransactionDto : BaseDto<int>
    {
        public int AssetId { get; set; }
        public int MemberId { get; set; }
        public TransactionType TransactionType { get; set; }
        public DateTime TransactionDate { get; set; }
        public DateTime? DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public TransactionStatus Status { get; set; }
        public int RenewalCount { get; set; }
        public int? BorrowingPolicyId { get; set; }
        public string? Notes { get; set; }
        public decimal? FineAmount { get; set; }
        public bool IsFineCleared { get; set; }

        // Navigation (for response)
        public string? AssetNumber { get; set; }
        public string? CatalogItemTitle { get; set; }
        public string? MemberName { get; set; }
    }
}

