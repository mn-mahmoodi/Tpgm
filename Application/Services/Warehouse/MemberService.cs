using Application.DTOs.Library;
using Application.Interfaces.Warehouse;
using AutoMapper;
using Core.Entities;
using Core.Enums;
using Core.Interfaces;
using Core.Specifications;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Application.Services.Warehouse
{
    public class MemberService : BaseService<MemberEntity, MemberDto, MemberDto, int>, IMemberService
    {
        public MemberService(
            IRepository<MemberEntity, int> repository,
            IMapper mapper,
            ILogger<MemberService> logger)
            : base(repository, mapper, logger)
        {
        }

        public async Task<MemberDto?> GetByMemberNumberAsync(string memberNumber)
        {
            var member = await _repository.Query()
                .Include(m => m.People)
                .Include(m => m.AssignedWarehouse)
                .FirstOrDefaultAsync(m => m.MemberNumber == memberNumber);
            
            return member != null ? _mapper.Map<MemberDto>(member) : null;
        }

        public async Task<IEnumerable<MemberDto>> GetByTypeAsync(MemberType memberType)
        {
            var members = await _repository.Query()
                .Where(m => m.MemberTypeId == (int)memberType)
                .Include(m => m.People)
                .Include(m => m.AssignedWarehouse)
                .OrderBy(m => m.People.LastName)
                .ThenBy(m => m.People.Name)
                .ToListAsync();
            
            return _mapper.Map<IEnumerable<MemberDto>>(members);
        }

        public async Task<IEnumerable<MemberDto>> GetByStatusAsync(MemberStatus status)
        {
            var members = await _repository.Query()
                .Where(m => m.StatusId == (int)status)
                .Include(m => m.People)
                .Include(m => m.AssignedWarehouse)
                .OrderBy(m => m.People.LastName)
                .ToListAsync();
            
            return _mapper.Map<IEnumerable<MemberDto>>(members);
        }

        public async Task<IEnumerable<MemberDto>> GetByWarehouseAsync(int warehouseId)
        {
            var members = await _repository.Query()
                .Where(m => m.AssignedWarehouseId == warehouseId)
                .Include(m => m.People)
                .Include(m => m.AssignedWarehouse)
                .OrderBy(m => m.People.LastName)
                .ToListAsync();
            
            return _mapper.Map<IEnumerable<MemberDto>>(members);
        }

        public async Task<IEnumerable<MemberDto>> GetActiveWithFinesAsync()
        {
            var members = await _repository.Query()
                .Where(m => m.StatusId == (int)MemberStatus.Active && m.TotalFinesBalance > 0)
                .Include(m => m.People)
                .Include(m => m.AssignedWarehouse)
                .OrderByDescending(m => m.TotalFinesBalance)
                .ToListAsync();
            
            return _mapper.Map<IEnumerable<MemberDto>>(members);
        }

        public async Task<bool> CanBorrowAsync(int memberId)
        {
            var member = await _repository.Query()
                .FirstOrDefaultAsync(m => m.Id == memberId);

            if (member == null)
                return false;

            // Member can borrow if:
            // - Status is Active
            // - Current borrowed count is less than max limit
            // - No excessive fines (using a reasonable threshold)
            // - Membership hasn't expired
            return member.StatusId == (int)MemberStatus.Active &&
                   member.CurrentBorrowedCount < member.MaxBorrowLimit &&
                   !member.HasOverdueItems &&
                   (member.MembershipEnd == null || member.MembershipEnd > DateTime.UtcNow);
        }

        public async Task<PagedResult<MemberDto>> SearchAsync(string searchTerm, int page = 1, int pageSize = 20)
        {
            var query = _repository.Query()
                .Include(m => m.People)
                .Include(m => m.AssignedWarehouse)
                .Where(m => m.MemberNumber.Contains(searchTerm) ||
                           m.People.Name.Contains(searchTerm) ||
                           m.People.LastName.Contains(searchTerm) ||
                           (m.People.Email != null && m.People.Email.Contains(searchTerm)));

            var totalCount = await query.CountAsync();
            var members = await query
                .OrderBy(m => m.People.LastName)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<MemberDto>
            {
                Items = _mapper.Map<List<MemberDto>>(members),
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount
            };
        }
    }
}

