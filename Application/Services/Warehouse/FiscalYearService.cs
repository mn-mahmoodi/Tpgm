using Application.DTOs.Common;
using Application.Interfaces.Warehouse;
using AutoMapper;
using Core.Entities;
using Core.Exceptions;
using Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Application.Services.Warehouse
{
    public class FiscalYearService : BaseService<FiscalYearEntity, FiscalYearDto, FiscalYearDto, int>, IFiscalYearService
    {
        public FiscalYearService(
            IRepository<FiscalYearEntity, int> repository,
            IMapper mapper,
            ILogger<FiscalYearService> logger)
            : base(repository, mapper, logger)
        {
        }

        public async Task<FiscalYearDto?> GetActiveAsync()
        {
            var fiscalYear = await _repository.Query()
                .FirstOrDefaultAsync(fy => fy.IsActive && !fy.IsClosed);
            
            return fiscalYear != null ? _mapper.Map<FiscalYearDto>(fiscalYear) : null;
        }

        public async Task<FiscalYearDto?> GetByYearAsync(int year)
        {
            var fiscalYear = await _repository.Query()
                .FirstOrDefaultAsync(fy => fy.Year == year);
            
            return fiscalYear != null ? _mapper.Map<FiscalYearDto>(fiscalYear) : null;
        }

        public async Task<IEnumerable<FiscalYearDto>> GetOpenYearsAsync()
        {
            var fiscalYears = await _repository.Query()
                .Where(fy => !fy.IsClosed)
                .OrderByDescending(fy => fy.Year)
                .ToListAsync();
            
            return _mapper.Map<IEnumerable<FiscalYearDto>>(fiscalYears);
        }

        public async Task<FiscalYearDto> ActivateAsync(int id)
        {
            var fiscalYear = await _repository.GetByIdAsync(id);
            if (fiscalYear == null)
                throw new NotFoundException($"Fiscal year with ID {id} not found");

            if (fiscalYear.IsClosed)
                throw new BadRequestException("Cannot activate a closed fiscal year");

            // Deactivate other fiscal years
            var activeYears = await _repository.Query()
                .Where(fy => fy.IsActive && fy.Id != id)
                .ToListAsync();

            foreach (var activeYear in activeYears)
            {
                activeYear.IsActive = false;
                _repository.Update(activeYear);
            }

            fiscalYear.IsActive = true;
            _repository.Update(fiscalYear);
            await _repository.SaveChangesAsync();

            return _mapper.Map<FiscalYearDto>(fiscalYear);
        }

        public async Task<FiscalYearDto> CloseAsync(int id, string closedBy)
        {
            var fiscalYear = await _repository.GetByIdAsync(id);
            if (fiscalYear == null)
                throw new NotFoundException($"Fiscal year with ID {id} not found");

            if (fiscalYear.IsClosed)
                throw new BadRequestException("Fiscal year is already closed");

            fiscalYear.IsClosed = true;
            fiscalYear.ClosedDate = DateTime.UtcNow;
            fiscalYear.ClosedBy = closedBy;
            fiscalYear.IsActive = false;
            
            _repository.Update(fiscalYear);
            await _repository.SaveChangesAsync();

            return _mapper.Map<FiscalYearDto>(fiscalYear);
        }

        public async Task<bool> IsDateInOpenYearAsync(DateTime date)
        {
            return await _repository.Query()
                .AnyAsync(fy => !fy.IsClosed && date >= fy.StartDate && date <= fy.EndDate);
        }
    }
}

