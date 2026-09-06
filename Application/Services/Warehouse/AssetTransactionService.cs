using Application.DTOs.Asset;
using Application.Interfaces.Warehouse;
using AutoMapper;
using Core.Entities;
using Core.Enums;
using Core.Exceptions;
using Core.Interfaces;
using Core.Specifications;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Application.Services.Warehouse
{
    public class AssetTransactionService : BaseService<AssetTransactionEntity, AssetTransactionDto, AssetTransactionDto, int>, IAssetTransactionService
    {
        private readonly IRepository<AssetEntity, int> _assetRepository;
        private readonly IRepository<MemberEntity, int> _memberRepository;

        public AssetTransactionService(
            IRepository<AssetTransactionEntity, int> repository,
            IRepository<AssetEntity, int> assetRepository,
            IRepository<MemberEntity, int> memberRepository,
            IMapper mapper,
            ILogger<AssetTransactionService> logger)
            : base(repository, mapper, logger)
        {
            _assetRepository = assetRepository;
            _memberRepository = memberRepository;
        }

        public async Task<IEnumerable<AssetTransactionDto>> GetByAssetAsync(int assetId)
        {
            var transactions = await _repository.Query()
                .Where(t => t.PhysicalAssetId == assetId)
                .Include(t => t.Asset).ThenInclude(a => a.CatalogItem)
                .Include(t => t.Member).ThenInclude(m => m.People)
                .OrderByDescending(t => t.TransactionDate)
                .ToListAsync();
            
            return _mapper.Map<IEnumerable<AssetTransactionDto>>(transactions);
        }

        public async Task<IEnumerable<AssetTransactionDto>> GetByMemberAsync(int memberId)
        {
            var transactions = await _repository.Query()
                .Where(t => t.MemberId == memberId)
                .Include(t => t.Asset).ThenInclude(a => a.CatalogItem)
                .Include(t => t.Member).ThenInclude(m => m.People)
                .OrderByDescending(t => t.TransactionDate)
                .ToListAsync();
            
            return _mapper.Map<IEnumerable<AssetTransactionDto>>(transactions);
        }

        public async Task<IEnumerable<AssetTransactionDto>> GetActiveByMemberAsync(int memberId)
        {
            var transactions = await _repository.Query()
                .Where(t => t.MemberId == memberId && t.StatusId == (int)TransactionStatus.Active)
                .Include(t => t.Asset).ThenInclude(a => a.CatalogItem)
                .Include(t => t.Member).ThenInclude(m => m.People)
                .OrderBy(t => t.DueDate)
                .ToListAsync();
            
            return _mapper.Map<IEnumerable<AssetTransactionDto>>(transactions);
        }

        public async Task<IEnumerable<AssetTransactionDto>> GetByStatusAsync(TransactionStatus status)
        {
            var transactions = await _repository.Query()
                .Where(t => t.StatusId == (int)status)
                .Include(t => t.Asset).ThenInclude(a => a.CatalogItem)
                .Include(t => t.Member).ThenInclude(m => m.People)
                .OrderByDescending(t => t.TransactionDate)
                .ToListAsync();
            
            return _mapper.Map<IEnumerable<AssetTransactionDto>>(transactions);
        }

        public async Task<IEnumerable<AssetTransactionDto>> GetOverdueAsync()
        {
            var transactions = await _repository.Query()
                .Where(t => t.StatusId == (int)TransactionStatus.Active && 
                           t.DueDate != null && 
                           t.DueDate < DateTime.UtcNow)
                .Include(t => t.Asset).ThenInclude(a => a.CatalogItem)
                .Include(t => t.Member).ThenInclude(m => m.People)
                .OrderBy(t => t.DueDate)
                .ToListAsync();
            
            return _mapper.Map<IEnumerable<AssetTransactionDto>>(transactions);
        }

        public async Task<AssetTransactionDto?> GetActiveByAssetAsync(int assetId)
        {
            var transaction = await _repository.Query()
                .Where(t => t.PhysicalAssetId == assetId && t.StatusId == (int)TransactionStatus.Active)
                .Include(t => t.Asset).ThenInclude(a => a.CatalogItem)
                .Include(t => t.Member).ThenInclude(m => m.People)
                .FirstOrDefaultAsync();
            
            return transaction != null ? _mapper.Map<AssetTransactionDto>(transaction) : null;
        }

        public async Task<AssetTransactionDto> CheckOutAsync(int assetId, int memberId, int? borrowingPolicyId = null)
        {
            var asset = await _assetRepository.GetByIdAsync(assetId);
            if (asset == null)
                throw new NotFoundException($"Asset with ID {assetId} not found");

            if (asset.StatusId != (int)AssetStatus.Available)
                throw new BadRequestException($"Asset is not available for checkout. Current status: {asset.StatusId}");

            var member = await _memberRepository.Query()
                .FirstOrDefaultAsync(m => m.Id == memberId);
            if (member == null)
                throw new NotFoundException($"Member with ID {memberId} not found");

            if (member.StatusId != (int)MemberStatus.Active)
                throw new BadRequestException("Member is not active");

            if (member.CurrentBorrowedCount >= member.MaxBorrowLimit)
                throw new BadRequestException("Member has reached maximum borrow limit");

            // TODO: Get due date from borrowing policy
            var dueDate = DateTime.UtcNow.AddDays(14);

            var transaction = new AssetTransactionEntity
            {
                PhysicalAssetId = assetId,
                MemberId = memberId,
                TransactionTypeId = (int)TransactionType.CheckOut,
                TransactionDate = DateTime.UtcNow,
                DueDate = dueDate,
                StatusId = (int)TransactionStatus.Active,
                RenewalCount = 0
            };

            // Update asset and member
            asset.StatusId = (int)AssetStatus.CheckedOut;
            asset.CurrentHolderId = memberId;
            member.CurrentBorrowedCount++;

            await _repository.AddAsync(transaction);
            _assetRepository.Update(asset);
            _memberRepository.Update(member);
            await _repository.SaveChangesAsync();

            return _mapper.Map<AssetTransactionDto>(transaction);
        }

        public async Task<AssetTransactionDto> CheckInAsync(int transactionId, string? notes = null)
        {
            var transaction = await _repository.Query()
                .Include(t => t.Asset)
                .Include(t => t.Member)
                .FirstOrDefaultAsync(t => t.Id == transactionId);

            if (transaction == null)
                throw new NotFoundException($"Transaction with ID {transactionId} not found");

            if (transaction.StatusId != (int)TransactionStatus.Active)
                throw new BadRequestException("Transaction is not active");

            transaction.ActualReturnDate = DateTime.UtcNow;
            transaction.StatusId = (int)TransactionStatus.Completed;
            transaction.CheckInNotes = notes;

            // Calculate fine if overdue
            if (transaction.DueDate != null && DateTime.UtcNow > transaction.DueDate)
            {
                var overdueDays = (int)(DateTime.UtcNow - transaction.DueDate.Value).TotalDays;
                transaction.LateFee = overdueDays * 1.0m; // TODO: Get from borrowing policy
            }

            // Update asset and member
            if (transaction.Asset != null)
            {
                transaction.Asset.StatusId = (int)AssetStatus.Available;
                transaction.Asset.CurrentHolderId = null;
                _assetRepository.Update(transaction.Asset);
            }

            if (transaction.Member != null)
            {
                transaction.Member.CurrentBorrowedCount = Math.Max(0, transaction.Member.CurrentBorrowedCount - 1);
                _memberRepository.Update(transaction.Member);
            }

            _repository.Update(transaction);
            await _repository.SaveChangesAsync();

            return _mapper.Map<AssetTransactionDto>(transaction);
        }

        public async Task<AssetTransactionDto> RenewAsync(int transactionId)
        {
            var transaction = await _repository.Query()
                .FirstOrDefaultAsync(t => t.Id == transactionId);

            if (transaction == null)
                throw new NotFoundException($"Transaction with ID {transactionId} not found");

            if (transaction.StatusId != (int)TransactionStatus.Active)
                throw new BadRequestException("Only active transactions can be renewed");

            var maxRenewals = 2; // Default max renewals
            if (transaction.RenewalCount >= maxRenewals)
                throw new BadRequestException($"Maximum renewals ({maxRenewals}) reached");

            // TODO: Check for reservations on this item

            var renewalDays = 14; // Default renewal period
            transaction.DueDate = DateTime.UtcNow.AddDays(renewalDays);
            transaction.RenewalCount++;

            _repository.Update(transaction);
            await _repository.SaveChangesAsync();

            return _mapper.Map<AssetTransactionDto>(transaction);
        }

        public async Task<PagedResult<AssetTransactionDto>> GetHistoryAsync(int assetId, int page = 1, int pageSize = 20)
        {
            var query = _repository.Query()
                .Where(t => t.PhysicalAssetId == assetId)
                .Include(t => t.Asset).ThenInclude(a => a.CatalogItem)
                .Include(t => t.Member).ThenInclude(m => m.People)
                .OrderByDescending(t => t.TransactionDate);

            var totalCount = await query.CountAsync();
            var transactions = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<AssetTransactionDto>
            {
                Items = _mapper.Map<List<AssetTransactionDto>>(transactions),
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount
            };
        }
    }
}

