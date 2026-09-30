using Application.DTOs;
using Application.DTOs.OperationReport;
using Application.Interfaces.OperationReport;
using AutoMapper;
using Core.Entities;
using Core.Entities.OperationReport;
using Core.Interfaces;
using Core.Specifications;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Application.Services.OperationReport
{
    public class OperationReportQueryService : BaseReadService<OperationReportEntity, OperationReportListDto, OperationReportDto, int>, IOperationReportQueryService
    {
        private readonly IRepository<OperationReportItemEntity, int> _itemRepository;

        public OperationReportQueryService(
            IRepository<OperationReportEntity, int> repository,
            IRepository<OperationReportItemEntity, int> itemRepository,
            IMapper mapper,
            ILogger<OperationReportQueryService> logger)
            : base(repository, mapper, logger)
        {
            _itemRepository = itemRepository;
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
                .Include(r => r.ReportType)
                .Include(r => r.Department)
                .Include(r => r.Shift)
                .Include(r => r.ShiftType)
                .Include(r => r.ShiftEngineer)
                    .ThenInclude(se => se.People)
                .Include(r => r.ApprovedBy);

            if (!string.IsNullOrEmpty(parameters.Filter))
            {
                // استخراج و اعمال فیلتر ReportTypeId (ترکیب‌شده توسط Controller)
                var reportTypeMatch = System.Text.RegularExpressions.Regex.Match(
                    parameters.Filter, @"ReportTypeId\s+eq\s+(\d+)");
                if (reportTypeMatch.Success &&
                    int.TryParse(reportTypeMatch.Groups[1].Value, out var reportTypeId))
                {
                    query = query.Where(r => r.ReportTypeId == reportTypeId);
                }

                // سایر فیلترهای متنی (رفتار قبلی حفظ می‌شود)
                query = ApplyFilter(query, parameters.Filter);
            }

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
                .Include(r => r.ReportType)
                .Include(r => r.Department)
                .Include(r => r.Shift)
                .Include(r => r.ShiftType)
                .Include(r => r.ShiftEngineer)
                    .ThenInclude(se => se.People)
                .Include(r => r.ApprovedBy)
                // AttributeValues سطح گزارش (فقط سطح گزارش — سطح آیتم از Include آیتم‌ها می‌آید)
                .Include(r => r.AttributeValues.Where(v => v.OperationReportItemId == null)).ThenInclude(v => v.Attribute)
                // ActivityResults سطح گزارش
                .Include(r => r.ActivityResults).ThenInclude(ar => ar.MaintenanceActivity)
                .Include(r => r.ActivityResults).ThenInclude(ar => ar.Asset)
                .Include(r => r.ActivityResults).ThenInclude(ar => ar.ResultStatus)
                .Include(r => r.ActivityResults).ThenInclude(ar => ar.PerformedBy)
                .Include(r => r.ActivityResults).ThenInclude(ar => ar.PartUsages).ThenInclude(p => p.Catalog)
                .Include(r => r.ActivityResults).ThenInclude(ar => ar.PersonnelUsages).ThenInclude(p => p.User)
                // AssetStatuses سطح گزارش (فقط سطح گزارش — سطح آیتم از Include آیتم‌ها می‌آید)
                .Include(r => r.AssetStatuses.Where(s => s.OperationReportItemId == null)).ThenInclude(s => s.Status)
                .Include(r => r.AssetStatuses).ThenInclude(s => s.Asset)
                // آیتم‌ها + فرزندانشان
                .Include(r => r.ReportItems).ThenInclude(i => i.Department)
                .Include(r => r.ReportItems).ThenInclude(i => i.AttributeValues).ThenInclude(v => v.Attribute)
                .Include(r => r.ReportItems).ThenInclude(i => i.ActivityResults).ThenInclude(ar => ar.MaintenanceActivity)
                .Include(r => r.ReportItems).ThenInclude(i => i.ActivityResults).ThenInclude(ar => ar.ResultStatus)
                .Include(r => r.ReportItems).ThenInclude(i => i.ActivityResults).ThenInclude(ar => ar.Asset)
                .Include(r => r.ReportItems).ThenInclude(i => i.ActivityResults).ThenInclude(ar => ar.PerformedBy)
                .Include(r => r.ReportItems).ThenInclude(i => i.ActivityResults).ThenInclude(ar => ar.PartUsages).ThenInclude(p => p.Catalog)
                .Include(r => r.ReportItems).ThenInclude(i => i.ActivityResults).ThenInclude(ar => ar.PersonnelUsages).ThenInclude(p => p.User)
                .Include(r => r.ReportItems).ThenInclude(i => i.AssetStatuses).ThenInclude(s => s.Status)
                .Include(r => r.ReportItems).ThenInclude(i => i.AssetStatuses).ThenInclude(s => s.Asset)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (report == null)
                return null;

            var dto = _mapper.Map<OperationReportDto>(report);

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
