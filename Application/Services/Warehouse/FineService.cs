using Application.DTOs.Library;
using Application.Interfaces.Warehouse;
using AutoMapper;
using Core.Entities;
using Core.Enums;
using Core.Exceptions;
using Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Application.Services.Warehouse
{
    public class FineService : BaseService<FineEntity, FineDto, FineDto, int>, IFineService
    {
        public FineService(
            IRepository<FineEntity, int> repository,
            IMapper mapper,
            ILogger<FineService> logger)
            : base(repository, mapper, logger)
        {
        }

        public async Task<IEnumerable<FineDto>> GetByMemberAsync(int memberId)
        {
            var fines = await _repository.Query()
                .Where(f => f.MemberId == memberId)
                .Include(f => f.Member).ThenInclude(m => m.People)
                .Include(f => f.Asset)
                .OrderByDescending(f => f.IssuedDate)
                .ToListAsync();
            
            return _mapper.Map<IEnumerable<FineDto>>(fines);
        }

        public async Task<IEnumerable<FineDto>> GetUnpaidByMemberAsync(int memberId)
        {
            var fines = await _repository.Query()
                .Where(f => f.MemberId == memberId && f.Balance > 0 && !f.IsWaived)
                .Include(f => f.Member).ThenInclude(m => m.People)
                .Include(f => f.Asset)
                .OrderByDescending(f => f.IssuedDate)
                .ToListAsync();
            
            return _mapper.Map<IEnumerable<FineDto>>(fines);
        }

        public async Task<IEnumerable<FineDto>> GetByStatusAsync(FineType fineType)
        {
            var fines = await _repository.Query()
                .Where(f => f.FineTypeId == (int)fineType)
                .Include(f => f.Member).ThenInclude(m => m.People)
                .Include(f => f.Asset)
                .OrderByDescending(f => f.IssuedDate)
                .ToListAsync();
            
            return _mapper.Map<IEnumerable<FineDto>>(fines);
        }

        public async Task<decimal> GetTotalUnpaidByMemberAsync(int memberId)
        {
            return await _repository.Query()
                .Where(f => f.MemberId == memberId && !f.IsWaived)
                .SumAsync(f => f.Amount - f.AmountPaid);
        }

        public async Task<FineDto> RecordPaymentAsync(int id, decimal amount)
        {
            var fine = await _repository.GetByIdAsync(id);
            if (fine == null)
                throw new NotFoundException($"Fine with ID {id} not found");

            if (fine.Balance <= 0)
                throw new BadRequestException("Fine is already paid");

            if (fine.IsWaived)
                throw new BadRequestException("Waived fines cannot be paid");

            var remainingAmount = fine.Amount - fine.AmountPaid;
            if (amount > remainingAmount)
                throw new BadRequestException($"Payment amount ({amount}) exceeds remaining balance ({remainingAmount})");

            fine.AmountPaid += amount;
            
            if (fine.AmountPaid >= fine.Amount)
            {
                fine.PaidDate = DateTime.UtcNow;
            }
            
            _repository.Update(fine);
            await _repository.SaveChangesAsync();

            return _mapper.Map<FineDto>(fine);
        }

        public async Task<FineDto> WaiveAsync(int id, string reason, int waivedById)
        {
            var fine = await _repository.GetByIdAsync(id);
            if (fine == null)
                throw new NotFoundException($"Fine with ID {id} not found");

            if (fine.Balance <= 0)
                throw new BadRequestException("Paid fines cannot be waived");

            fine.IsWaived = true;
            fine.WaivedReason = reason;
            fine.WaivedById = waivedById;
            fine.WaivedDate = DateTime.UtcNow;
            
            _repository.Update(fine);
            await _repository.SaveChangesAsync();

            return _mapper.Map<FineDto>(fine);
        }

        public async Task<IEnumerable<FineDto>> GetOverdueAsync()
        {
            var fines = await _repository.Query()
                .Where(f => f.Balance > 0 && 
                           !f.IsWaived && 
                           f.DueDate != null && 
                           f.DueDate < DateTime.UtcNow)
                .Include(f => f.Member).ThenInclude(m => m.People)
                .Include(f => f.Asset)
                .OrderBy(f => f.DueDate)
                .ToListAsync();
            
            return _mapper.Map<IEnumerable<FineDto>>(fines);
        }
    }
}

