using Application.DTOs.Library;
using Core.Entities;
using Core.Enums;
using Core.Interfaces;
using Core.Specifications;

namespace Application.Interfaces.Warehouse
{
    public interface IMemberService : IService<MemberEntity, MemberDto, MemberDto, int>
    {
        Task<MemberDto?> GetByMemberNumberAsync(string memberNumber);
        Task<IEnumerable<MemberDto>> GetByTypeAsync(MemberType memberType);
        Task<IEnumerable<MemberDto>> GetByStatusAsync(MemberStatus status);
        Task<IEnumerable<MemberDto>> GetByWarehouseAsync(int warehouseId);
        Task<IEnumerable<MemberDto>> GetActiveWithFinesAsync();
        Task<bool> CanBorrowAsync(int memberId);
        Task<PagedResult<MemberDto>> SearchAsync(string searchTerm, int page = 1, int pageSize = 20);
    }
}

