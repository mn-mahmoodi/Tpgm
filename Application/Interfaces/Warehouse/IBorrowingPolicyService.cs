using Application.DTOs.Library;
using Core.Entities;
using Core.Enums;
using Core.Interfaces;

namespace Application.Interfaces.Warehouse
{
    public interface IBorrowingPolicyService : IService<BorrowingPolicyEntity, BorrowingPolicyDto, BorrowingPolicyDto, int>
    {
        Task<IEnumerable<BorrowingPolicyDto>> GetActiveAsync();
        Task<IEnumerable<BorrowingPolicyDto>> GetByMemberTypeAsync(MemberType memberType);
        Task<IEnumerable<BorrowingPolicyDto>> GetByEntryTypeAsync(CatalogType entryType);
        Task<BorrowingPolicyDto?> GetApplicablePolicyAsync(int catalogItemId, MemberType memberType);
        Task<int> CalculateDueDaysAsync(int catalogItemId, MemberType memberType);
        Task<decimal> CalculateFineAsync(int catalogItemId, MemberType memberType, int overdueDays);
    }
}

