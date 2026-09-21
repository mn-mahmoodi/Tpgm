using Application.DTOs;
using Application.Interfaces.OperationReport;
using AutoMapper;
using Core.Entities;
using Core.Interfaces;
using Core.Specifications;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Application.Services.OperationReport
{
    public class OperationReportQueryService : BaseReadService<OperationReportEntity, OperationReportListDto, OperationReportDto, int>, IOperationReportQueryService
    {
        private readonly IRepository<OperationReportItemEntity, int> _itemRepository;
        private readonly IRepository<EquipmentStatusEntity, int> _equipmentStatusRepository;
        private readonly IRepository<OperationVisitEntity, int> _visitRepository;

        public OperationReportQueryService(
            IRepository<OperationReportEntity, int> repository,
            IRepository<OperationReportItemEntity, int> itemRepository,
            IRepository<EquipmentStatusEntity, int> equipmentStatusRepository,
            IRepository<OperationVisitEntity, int> visitRepository,
            IMapper mapper,
            ILogger<OperationReportQueryService> logger)
            : base(repository, mapper, logger)
        {
            _itemRepository = itemRepository;
            _equipmentStatusRepository = equipmentStatusRepository;
            _visitRepository = visitRepository;
        }

        public override async Task<IEnumerable<OperationReportListDto>> GetAllAsync()
        {
            var query = _repository.Query()
                .AsNoTracking()
                .Include(r => r.Shift)
                .Include(r => r.ShiftType)
                .Include(r => r.ShiftEngineer)
                    .ThenInclude(se => se.People)
                .Include(r => r.ApprovedBy)
                .OrderByDescending(r => r.ReportDate);

            var entities = await query.ToListAsync();
            return _mapper.Map<IEnumerable<OperationReportListDto>>(entities);
        }

        public override async Task<PagedResult<OperationReportListDto>> QueryAsync(QueryParameters parameters)
        {
            IQueryable<OperationReportEntity> query = _repository.Query()
                .AsNoTracking()
                .Include(r => r.Shift)
                .Include(r => r.ShiftType)
                .Include(r => r.ShiftEngineer)
                    .ThenInclude(se => se.People)
                .Include(r => r.ApprovedBy);

            if (!string.IsNullOrEmpty(parameters.Filter))
                query = ApplyFilter(query, parameters.Filter);

            query = query.OrderByDescending(r => r.ReportDate);

            if (!string.IsNullOrEmpty(parameters.Sort))
                query = ApplySorting(query, parameters.Sort);

            var totalCount = await query.CountAsync();
            var entities = await query
                .Skip((parameters.Page - 1) * parameters.PageSize)
                .Take(parameters.PageSize)
                .ToListAsync();

            return new PagedResult<OperationReportListDto>
            {
                Items = _mapper.Map<List<OperationReportListDto>>(entities),
                Page = parameters.Page,
                PageSize = parameters.PageSize,
                TotalCount = totalCount
            };
        }

        public override async Task<OperationReportDto?> GetByIdAsync(int id)
        {
            var report = await _repository.Query()
                .AsNoTracking()
                .Include(r => r.ShiftType)
                .Include(r => r.ShiftEngineer)
                    .ThenInclude(se => se.People)
                .Include(r => r.ApprovedBy)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (report == null)
                return null;

            var items = await _itemRepository.Query()
                .AsNoTracking()
                .Where(i => i.OperationReportId == id && !i.IsDeleted)
                .ToListAsync();

            var itemIds = items.Select(i => i.Id).ToList();

            var equipmentStatuses = await _equipmentStatusRepository.Query()
                .AsNoTracking()
                .Where(e => e.OperationReportId == id && !e.IsDeleted)
                .Include(e => e.Asset)
                    .ThenInclude(a => a.Catalog)
                .Include(e => e.EquipmentStatus)
                .ToListAsync();

            var visits = await _visitRepository.Query()
                .AsNoTracking()
                .Where(v => v.OperationReportId == id && !v.IsDeleted)
                .Include(v => v.VisitType)
                .ToListAsync();

            var dto = _mapper.Map<OperationReportDto>(report);

            dto.ReportItems = items.Select(item =>
            {
                var itemDto = _mapper.Map<OperationReportItemDto>(item);
                itemDto.EquipmentStatuses = equipmentStatuses
                    .Where(e => e.OperationReportItemId == item.Id)
                    .Select(e => _mapper.Map<EquipmentStatusDto>(e))
                    .ToList();
                itemDto.OperationVisits = visits
                    .Where(v => v.OperationReportItemId == item.Id)
                    .Select(v => _mapper.Map<OperationVisitDto>(v))
                    .ToList();
                return itemDto;
            }).ToList();

            dto.GlobalEquipmentStatuses = equipmentStatuses
                .Where(e => e.OperationReportItemId == null)
                .Select(e => _mapper.Map<EquipmentStatusDto>(e))
                .ToList();

            dto.GlobalOperationVisits = visits
                .Where(v => v.OperationReportItemId == null)
                .Select(v => _mapper.Map<GlobalOperationVisitDto>(v))
                .ToList();

            return dto;
        }

        public async Task<IEnumerable<OperationReportDto>> GetByDateRangeAsync(DateTime from, DateTime to)
        {
            var reports = await _repository.Query()
                .AsNoTracking()
                .Where(r => r.ReportDate >= from && r.ReportDate <= to)
                .Include(r => r.ShiftType)
                .Include(r => r.ShiftEngineer)
                .Include(r => r.ApprovedBy)
                .Include(r => r.ReportItems)
                .OrderByDescending(r => r.ReportDate)
                .ToListAsync();

            return _mapper.Map<IEnumerable<OperationReportDto>>(reports);
        }

        public async Task<IEnumerable<OperationReportDto>> GetByShiftEngineerAsync(int shiftEngineerId)
        {
            var reports = await _repository.Query()
                .AsNoTracking()
                .Where(r => r.ShiftEngineerId == shiftEngineerId)
                .Include(r => r.ShiftType)
                .Include(r => r.ShiftEngineer)
                .Include(r => r.ReportItems)
                .OrderByDescending(r => r.ReportDate)
                .ToListAsync();

            return _mapper.Map<IEnumerable<OperationReportDto>>(reports);
        }

        public async Task<IEnumerable<OperationReportDto>> GetPendingApprovalAsync()
        {
            var reports = await _repository.Query()
                .AsNoTracking()
                .Where(r => !r.IsApproved)
                .Include(r => r.ShiftType)
                .Include(r => r.ShiftEngineer)
                .Include(r => r.ReportItems)
                .OrderByDescending(r => r.ReportDate)
                .ToListAsync();

            return _mapper.Map<IEnumerable<OperationReportDto>>(reports);
        }

        public async Task<string?> GetPreviousNextShiftRemarksAsync(int currentId)
        {
            OperationReportEntity? previous;

            if (currentId == 0)
            {
                previous = await _repository.Query()
                    .AsNoTracking()
                    .OrderByDescending(r => r.Id)
                    .FirstOrDefaultAsync();
            }
            else
            {
                previous = await _repository.Query()
                    .AsNoTracking()
                    .Where(r => r.Id < currentId)
                    .OrderByDescending(r => r.Id)
                    .FirstOrDefaultAsync();
            }

            return previous?.NextShiftRemarks;
        }

        public async Task<bool> ExistsAsync(int shiftTypeId, DateTime reportDate)
        {
            return await _repository.Query()
                .AsNoTracking()
                .AnyAsync(r => r.ShiftId == shiftTypeId && r.ReportDate.Date == reportDate.Date && !r.IsDeleted);
        }
    }
}
