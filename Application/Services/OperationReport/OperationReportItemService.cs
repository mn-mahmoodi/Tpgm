using Application.DTOs;
using Application.Interfaces.OperationReport;
using AutoMapper;
using Core.Entities;
using Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Application.Services.OperationReport
{
    public class OperationReportItemService : BaseService<OperationReportItemEntity, OperationReportItemDto, OperationReportItemDto, int>, IOperationReportItemService
    {
        public OperationReportItemService(
            IRepository<OperationReportItemEntity, int> repository,
            IMapper mapper,
            ILogger<OperationReportItemService> logger)
            : base(repository, mapper, logger)
        {
        }

        public async Task<IEnumerable<OperationReportItemDto>> GetByReportAsync(int operationReportId)
        {
            var items = await _repository.Query()
                .AsNoTracking()
                .Where(i => i.OperationReportId == operationReportId)
                .Include(i => i.FuelType)
                .Include(i => i.EquipmentStatuses)
                .Include(i => i.OperationVisits)
                .OrderBy(i => i.UnitNumber)
                .ToListAsync();

            return _mapper.Map<IEnumerable<OperationReportItemDto>>(items);
        }

        public async Task<IEnumerable<OperationReportItemDto>> GetByUnitAsync(int unitNumber)
        {
            var items = await _repository.Query()
                .AsNoTracking()
                .Where(i => i.UnitNumber == unitNumber)
                .Include(i => i.FuelType)
                .Include(i => i.EquipmentStatuses)
                .Include(i => i.OperationVisits)
                .ThenInclude(v => v.VisitType)
                .OrderByDescending(i => i.Id)
                .ToListAsync();

            return _mapper.Map<IEnumerable<OperationReportItemDto>>(items);
        }
    }
}
