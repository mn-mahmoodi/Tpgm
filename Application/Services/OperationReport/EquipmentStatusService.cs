using Application.DTOs;
using Application.DTOs.Common;
using Application.DTOs.OperationReport;
using Application.Interfaces.OperationReport;
using AutoMapper;
using Core.Entities;
using Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Application.Services.OperationReport
{
    public class EquipmentStatusService : BaseService<EquipmentStatusEntity, EquipmentStatusDto, EquipmentStatusDto, int>, IEquipmentStatusService
    {
        private readonly IRepository<OperationReportAttributeEntity, int> _attributeRepository;
        private readonly IRepository<SystemEnumEntity, int> _systemEnumRepository;

        public EquipmentStatusService(
            IRepository<EquipmentStatusEntity, int> repository,
            IRepository<OperationReportAttributeEntity, int> attributeRepository,
            IRepository<SystemEnumEntity, int> systemEnumRepository,
            IMapper mapper,
            ILogger<EquipmentStatusService> logger)
            : base(repository, mapper, logger)
        {
            _attributeRepository = attributeRepository;
            _systemEnumRepository = systemEnumRepository;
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

        public async Task<IEnumerable<SystemEnumDto>> GetAllowedStatusesAsync(int assetId)
        {
            var attribute = await _attributeRepository.Query()
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.AssetId == assetId && a.IsActive && a.AllowedStatusId != null);

            if (attribute == null)
                return Enumerable.Empty<SystemEnumDto>();

            var children = await _systemEnumRepository.Query()
                .AsNoTracking()
                .Where(e => e.ParentId == attribute.AllowedStatusId && e.IsActive)
                .OrderBy(e => e.DisplayOrder)
                .ToListAsync();

            return _mapper.Map<IEnumerable<SystemEnumDto>>(children);
        }

        public async Task<IEnumerable<OperationReportAttributeDto>> GetGlobalAssetsAsync()
        {
            var attributes = await _attributeRepository.Query()
                .AsNoTracking()
                .Include(a => a.RequirementType)
                .Include(a => a.Asset)
                    .ThenInclude(a => a.Catalog)
                .Include(a => a.AllowedStatus)
                .Where(a => a.IsActive && a.UnitNumber == null && a.RequirementTypeId == 1510 && a.AssetId != null)
                .OrderBy(a => a.DisplayOrder)
                .ToListAsync();

            return await MapWithAllowedStatusOptionsAsync(attributes);
        }

        public async Task<IEnumerable<OperationReportAttributeDto>> GetUnitAssetsAsync(int unitNumber)
        {
            var attributes = await _attributeRepository.Query()
                .AsNoTracking()
                .Include(a => a.RequirementType)
                .Include(a => a.Asset)
                    .ThenInclude(a => a.Catalog)
                .Include(a => a.AllowedStatus)
                .Where(a => a.IsActive && a.UnitNumber == unitNumber && a.RequirementTypeId == 1510 && a.AssetId != null)
                .OrderBy(a => a.DisplayOrder)
                .ToListAsync();

            return await MapWithAllowedStatusOptionsAsync(attributes);
        }

        public async Task<IEnumerable<OperationReportAttributeDto>> GetVisitTypeAttributesAsync()
        {

            var attributes = await _attributeRepository.Query()
                .AsNoTracking()
                .Include(a => a.RequirementType)
                .Include(a => a.VisitType)
                .Where(a => a.IsActive && a.VisitTypeId != null)
                .OrderBy(a => a.DisplayOrder)
                .ToListAsync();


            var dtos = _mapper.Map<List<OperationReportAttributeDto>>(attributes);

            foreach (var dto in dtos)
            {
                var attr = attributes.FirstOrDefault(a => a.Id == dto.Id);
                if (attr?.VisitType != null)
                    dto.VisitTypeName = attr.VisitType.Name;
            }

            return dtos;
        }

        private async Task<IEnumerable<OperationReportAttributeDto>> MapWithAllowedStatusOptionsAsync(List<OperationReportAttributeEntity> attributes)
        {
            var allowedStatusIds = attributes
                .Where(a => a.AllowedStatusId != null)
                .Select(a => a.AllowedStatusId!.Value)
                .Distinct()
                .ToList();

            var allChildren = await _systemEnumRepository.Query()
                .AsNoTracking()
                .Where(e => allowedStatusIds.Contains(e.ParentId ?? 0) && e.IsActive)
                .OrderBy(e => e.DisplayOrder)
                .ToListAsync();

            var childrenByParentId = allChildren
                .GroupBy(e => e.ParentId)
                .ToDictionary(g => g.Key!.Value, g => g.ToList());

            var dtos = _mapper.Map<List<OperationReportAttributeDto>>(attributes);

            foreach (var dto in dtos)
            {
                if (dto.AllowedStatusId != null && childrenByParentId.TryGetValue(dto.AllowedStatusId.Value, out var children))
                    dto.AllowedStatusOptions = _mapper.Map<List<SystemEnumDto>>(children);
                else
                    dto.AllowedStatusOptions = new List<SystemEnumDto>();

                var attr = attributes.FirstOrDefault(a => a.Id == dto.Id);
                if (attr?.Asset != null)
                    dto.CurrentStatusId = attr.Asset.StatusId;
            }

            return dtos;
        }
    }
}
