using Core.Enums;

namespace Application.DTOs.Library
{
    public class BorrowingPolicyDto : BaseDto<int>
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public MemberType? ApplicableMemberType { get; set; }
        public EntryType? ApplicableEntryType { get; set; }
        public int? CatalogItemId { get; set; }
        public int? CategoryId { get; set; }
        public int BorrowDurationDays { get; set; }
        public int MaxRenewals { get; set; }
        public int GracePeriodDays { get; set; }
        public decimal FinePerDay { get; set; }
        public decimal MaxFineAmount { get; set; }
        public bool IsActive { get; set; } = true;
        public int Priority { get; set; }

        // Navigation (for response)
        public string? CatalogItemTitle { get; set; }
        public string? CategoryName { get; set; }
    }
}

