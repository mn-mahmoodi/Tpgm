using Core.Enums;

namespace Application.DTOs.Library
{
    public class BorrowingPolicyDto : BaseDto<int>
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }

        // ⭐ enum (MemberType)
        public MemberType? ApplicableMemberType { get; set; }

        public int? CatalogItemId { get; set; }
        public int? CategoryId { get; set; }
        public int BorrowDurationDays { get; set; }
        public int MaxRenewals { get; set; }
        public int GracePeriodDays { get; set; }
        public decimal FinePerDay { get; set; }
        public decimal MaxFineAmount { get; set; }
        public bool IsActive { get; set; } = true;
        public int Priority { get; set; }

        public string? CatalogItemTitle { get; set; }
        public string? CategoryName { get; set; }
        public string? ApplicableMemberTypeName { get; set; }
    }

}

