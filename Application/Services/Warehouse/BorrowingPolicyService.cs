using Application.DTOs.Library;
using Application.Interfaces.Warehouse;
using AutoMapper;
using Core.Entities;
using Core.Enums;
using Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Application.Services.Warehouse
{
    public class BorrowingPolicyService : BaseService<BorrowingPolicyEntity, BorrowingPolicyDto, BorrowingPolicyDto, int>, IBorrowingPolicyService
    {
        private readonly IRepository<CatalogEntity, int> _catalogItemRepository;

        public BorrowingPolicyService(
            IRepository<BorrowingPolicyEntity, int> repository,
            IRepository<CatalogEntity, int> catalogItemRepository,
            IMapper mapper,
            ILogger<BorrowingPolicyService> logger)
            : base(repository, mapper, logger)
        {
            _catalogItemRepository = catalogItemRepository;
        }

        public async Task<IEnumerable<BorrowingPolicyDto>> GetActiveAsync()
        {
            // Return all policies (entity doesn't have IsActive)
            var policies = await _repository.Query()
                .Include(p => p.CatalogItem)
                .Include(p => p.Category)
                .ToListAsync();
            
            return _mapper.Map<IEnumerable<BorrowingPolicyDto>>(policies);
        }

        public async Task<IEnumerable<BorrowingPolicyDto>> GetByMemberTypeAsync(MemberType memberType)
        {
            // BorrowingPolicy doesn't have ApplicableMemberType - return all policies
            var policies = await _repository.Query()
                .Include(p => p.CatalogItem)
                .Include(p => p.Category)
                .ToListAsync();
            
            return _mapper.Map<IEnumerable<BorrowingPolicyDto>>(policies);
        }

        public async Task<IEnumerable<BorrowingPolicyDto>> GetByEntryTypeAsync(EntryType entryType)
        {
            // Filter by CatalogItem's entry type
            var policies = await _repository.Query()
                .Include(p => p.CatalogItem)
                .Include(p => p.Category)
                .Where(p => p.CatalogItem != null && p.CatalogItem.EntryTypeId == (int)entryType)
                .ToListAsync();
            
            return _mapper.Map<IEnumerable<BorrowingPolicyDto>>(policies);
        }

        public async Task<BorrowingPolicyDto?> GetApplicablePolicyAsync(int catalogItemId, MemberType memberType)
        {
            var catalogItem = await _catalogItemRepository.Query()
                .FirstOrDefaultAsync(c => c.Id == catalogItemId);

            if (catalogItem == null)
                return null;

            // Priority order: specific item > category > default
            var policy = await _repository.Query()
                .Where(p => 
                    (p.CatalogItemId == catalogItemId) ||
                    (p.CategoryId == catalogItem.CategoryId && p.CatalogItemId == null) ||
                    (p.CategoryId == null && p.CatalogItemId == null))
                .Include(p => p.CatalogItem)
                .Include(p => p.Category)
                .FirstOrDefaultAsync();

            return policy != null ? _mapper.Map<BorrowingPolicyDto>(policy) : null;
        }

        public async Task<int> CalculateDueDaysAsync(int catalogItemId, MemberType memberType)
        {
            var policy = await GetApplicablePolicyAsync(catalogItemId, memberType);
            return policy?.BorrowDurationDays ?? 14; // Default 14 days
        }

        public async Task<decimal> CalculateFineAsync(int catalogItemId, MemberType memberType, int overdueDays)
        {
            if (overdueDays <= 0)
                return 0;

            var policy = await GetApplicablePolicyAsync(catalogItemId, memberType);
            
            var finePerDay = policy?.FinePerDay ?? 1.0m;
            var maxFine = policy?.MaxFineAmount ?? 50.0m;

            var calculatedFine = overdueDays * finePerDay;

            return Math.Min(calculatedFine, maxFine);
        }
    }
}

