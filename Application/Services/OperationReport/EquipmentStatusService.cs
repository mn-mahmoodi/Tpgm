using Application.DTOs;
using Application.Interfaces.OperationReport;
using AutoMapper;
using Core.Entities;
using Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Application.Services.OperationReport
{
    public class EquipmentStatusService : BaseService<EquipmentStatusEntity, EquipmentStatusDto, int>, IEquipmentStatusService
    {
        public EquipmentStatusService(
            IRepository<EquipmentStatusEntity, int> repository,
            IMapper mapper,
            ILogger<EquipmentStatusService> logger)
            : base(repository, mapper, logger)
        {
        }

        public async Task<IEnumerable<EquipmentStatusDto>> GetByReportAsync(int operationReportId)
        {
            var statuses = await _repository.Query()
                .AsNoTracking()
                .Where(s => s.OperationReportId == operationReportId)
                .Include(s => s.Asset)
                .Include(s => s.EquipmentStatus)
                .ToListAsync();

            return _mapper.Map<IEnumerable<EquipmentStatusDto>>(statuses);
        }

        public async Task<IEnumerable<EquipmentStatusDto>> GetByAssetAsync(int assetId)
        {
            var statuses = await _repository.Query()
                .AsNoTracking()
                .Where(s => s.AssetId == assetId)
                .Include(s => s.Asset)
                .Include(s => s.EquipmentStatus)
                .OrderByDescending(s => s.Id)
                .ToListAsync();

            return _mapper.Map<IEnumerable<EquipmentStatusDto>>(statuses);
        }

        public async Task<IEnumerable<EquipmentStatusDto>> GetGlobalStatusesAsync(int operationReportId)
        {
            var statuses = await _repository.Query()
                .AsNoTracking()
                .Where(s => s.OperationReportId == operationReportId && s.OperationReportItemId == null)
                .Include(s => s.Asset)
                .Include(s => s.EquipmentStatus)
                .ToListAsync();

            return _mapper.Map<IEnumerable<EquipmentStatusDto>>(statuses);
        }
    }
}
