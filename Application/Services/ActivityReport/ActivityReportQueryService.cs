using Application.DTOs;
using Application.DTOs.ActivityReport;
using Application.Interfaces.ActivityReport;
using Application.Interfaces.Common;
using AutoMapper;
using Core.Entities;
using Core.Entities.ActivityReport;
using Core.Entities.Asset;
using Core.Enums;
using Core.Interfaces;
using Core.Specifications;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Application.Services.ActivityReport
{
    public class ActivityReportQueryService : BaseReadService<ActivityReportEntity, ActivityReportListDto, ActivityReportDto, int>, IActivityReportQueryService
    {
        private readonly IRepository<AssetEntity, int> _assetRepository;
        private readonly IRepository<AssetStatusHistoryEntity, int> _assetStatusRepository;
        private readonly IRepository<MaintenanceActivityResultEntity, int> _activityResultRepository;
        private readonly IRepository<ActivityReportAttributeValueEntity, int> _attributeValueRepository;
        private readonly IEnumLabelProvider _enumLabelProvider;

        public ActivityReportQueryService(
            IRepository<ActivityReportEntity, int> repository,
            IRepository<AssetEntity, int> assetRepository,
            IRepository<AssetStatusHistoryEntity, int> assetStatusRepository,
            IRepository<MaintenanceActivityResultEntity, int> activityResultRepository,
            IRepository<ActivityReportAttributeValueEntity, int> attributeValueRepository,
            IEnumLabelProvider enumLabelProvider,
            IMapper mapper,
            ILogger<ActivityReportQueryService> logger)
            : base(repository, mapper, logger)
        {
            _assetRepository = assetRepository;
            _assetStatusRepository = assetStatusRepository;
            _activityResultRepository = activityResultRepository;
            _attributeValueRepository = attributeValueRepository;
            _enumLabelProvider = enumLabelProvider;
        }

        public override async Task<IEnumerable<ActivityReportListDto>> GetAllAsync()
        {
            var query = _repository.Query()
                .AsNoTracking()
                .Include(r => r.CreatedBy).ThenInclude(se => se.People)
                .Include(r => r.ApprovedBy)
                .OrderByDescending(r => r.ReportDate);

            var entities = await query.ToListAsync();
            return _mapper.Map<IEnumerable<ActivityReportListDto>>(entities);
        }

        public override async Task<PagedResult<ActivityReportListDto>> QueryAsync(QueryParameters parameters)
        {
            IQueryable<ActivityReportEntity> query = _repository.Query()
                .AsNoTracking()
                .Include(r => r.ReportType)
                .Include(r => r.CreatedBy).ThenInclude(se => se.People)
                .Include(r => r.ApprovedBy);

            if (!string.IsNullOrEmpty(parameters.Filter))
            {
                var reportTypeMatch = global::System.Text.RegularExpressions.Regex.Match(
                    parameters.Filter, @"ReportTypeId\s+eq\s+(\d+)");
                if (reportTypeMatch.Success &&
                    int.TryParse(reportTypeMatch.Groups[1].Value, out var reportTypeId))
                {
                    query = query.Where(r => r.ReportTypeId == reportTypeId);
                }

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

            return new PagedResult<ActivityReportListDto>
            {
                Items = _mapper.Map<List<ActivityReportListDto>>(entities),
                Page = parameters.Page,
                PageSize = parameters.PageSize,
                TotalCount = totalCount
            };
        }

        public override async Task<ActivityReportDto?> GetByIdAsync(int id)
        {
            var report = await _repository.Query()
                .AsNoTracking()
                .AsSplitQuery()
                .Include(r => r.ReportType)
                .Include(r => r.CreatedBy).ThenInclude(se => se.People)
                .Include(r => r.ApprovedBy)
                .Include(r => r.AttributeValues).ThenInclude(v => v.Attribute)
                .Include(r => r.ActivityResults).ThenInclude(ar => ar.MaintenanceActivity)
                .Include(r => r.ActivityResults).ThenInclude(ar => ar.Asset)
                .Include(r => r.ActivityResults).ThenInclude(ar => ar.PerformedBy)
                .Include(r => r.ActivityResults).ThenInclude(ar => ar.PartUsages).ThenInclude(p => p.Catalog)
                .Include(r => r.ActivityResults).ThenInclude(ar => ar.PersonnelUsages).ThenInclude(p => p.User)
                .Include(r => r.AssetStatusHistories).ThenInclude(s => s.Asset)
                .Include(r => r.AttributeValues).ThenInclude(v => v.ChecklistResults).ThenInclude(cr => cr.MaintenanceChecklist)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (report == null)
                return null;

            var dto = _mapper.Map<ActivityReportDto>(report);
            await EnrichPreviousValuesAsync(dto, report);
            return dto;
        }

        private async Task EnrichPreviousValuesAsync(ActivityReportDto dto, ActivityReportEntity report)
        {
            var allValues = new List<ActivityReportAttributeValueDto>();
            if (dto.AttributeValues is { Count: > 0 })
                allValues.AddRange(dto.AttributeValues);

            var attributeIds = allValues.Select(v => v.AttributeId).Distinct().ToList();
            if (attributeIds.Count == 0)
                return;

            // آخرین ردیف هر attribute (محدود به قبل از تاریخ گزارش جاری)
            var latestPerAttr = await _attributeValueRepository.Query()
                .AsNoTracking()
                .Where(v => attributeIds.Contains(v.AttributeId)
                         && v.ActivityReportId != report.Id
                         && !v.IsDeleted
                         && !v.ActivityReport.IsDeleted
                         && v.ActivityReport.ReportDate < report.ReportDate)
                .GroupBy(v => v.AttributeId)
                .Select(g => g.OrderByDescending(v => v.ActivityReport.ReportDate)
                              .ThenByDescending(v => v.CreateDate)
                              .First())
                .Select(v => new
                {
                    v.AttributeId,
                    v.StringValue,
                    v.NumericValue,
                    v.BooleanValue,
                    v.DateValue,
                    v.TimeValue,
                    v.JsonValue,
                    v.CreateDate
                })
                .ToListAsync();

            if (latestPerAttr.Count == 0)
                return;

            var previousByAttribute = latestPerAttr.ToDictionary(v => v.AttributeId);

            foreach (var value in allValues)
            {
                if (!previousByAttribute.TryGetValue(value.AttributeId, out var prev))
                    continue;

                value.PreviousStringValue = prev.StringValue;
                value.PreviousNumericValue = prev.NumericValue;
                value.PreviousBooleanValue = prev.BooleanValue;
                value.PreviousDateValue = prev.DateValue;
                value.PreviousTimeValue = prev.TimeValue;
                value.PreviousJsonValue = prev.JsonValue;
                value.PreviousRecordedAt = prev.CreateDate;
            }
        }

        public async Task<IEnumerable<ActivityReportDto>> GetByDateRangeAsync(DateTime from, DateTime to)
        {
            var reports = await _repository.Query()
                .AsNoTracking()
                .Where(r => r.ReportDate >= from && r.ReportDate <= to)
                .Include(r => r.CreatedBy)
                .Include(r => r.ApprovedBy)
                .OrderByDescending(r => r.ReportDate)
                .ToListAsync();

            return _mapper.Map<IEnumerable<ActivityReportDto>>(reports);
        }

        public async Task<IEnumerable<ActivityReportDto>> GetByShiftEngineerAsync(int createdById)
        {
            var reports = await _repository.Query()
                .AsNoTracking()
                .Where(r => r.CreatedById == createdById)
                .Include(r => r.CreatedBy)
                .OrderByDescending(r => r.ReportDate)
                .ToListAsync();

            return _mapper.Map<IEnumerable<ActivityReportDto>>(reports);
        }

        public async Task<IEnumerable<ActivityReportDto>> GetPendingApprovalAsync()
        {
            var reports = await _repository.Query()
                .AsNoTracking()
                .Where(r => !r.IsApproved)
                .Include(r => r.CreatedBy)
                .OrderByDescending(r => r.ReportDate)
                .ToListAsync();

            return _mapper.Map<IEnumerable<ActivityReportDto>>(reports);
        }

        public async Task<string?> GetPreviousNextReportRemarksAsync(int currentId)
        {
            // فیلتر بر اساس واحد سازمانی + نوع گزارشِ گزارش جاری
            var current = await _repository.Query()
                .AsNoTracking()
                .Where(r => r.Id == currentId)
                .Select(r => new { r.OwnerOrgUnitId, r.ReportTypeId })
                .FirstOrDefaultAsync();

            if (current == null)
                return null;

            ActivityReportEntity? previous;

            if (currentId == 0)
            {
                previous = await _repository.Query()
                    .AsNoTracking()
                    .Where(r => r.OwnerOrgUnitId == current.OwnerOrgUnitId
                                && r.ReportTypeId == current.ReportTypeId)
                    .OrderByDescending(r => r.Id)
                    .FirstOrDefaultAsync();
            }
            else
            {
                previous = await _repository.Query()
                    .AsNoTracking()
                    .Where(r => r.Id < currentId
                                && r.OwnerOrgUnitId == current.OwnerOrgUnitId
                                && r.ReportTypeId == current.ReportTypeId)
                    .OrderByDescending(r => r.Id)
                    .FirstOrDefaultAsync();
            }

            return previous?.NextReportRemarks;
        }

        public async Task<bool> ExistsAsync(int orgUnitId, DateTime reportDate)
        {
            return await _repository.Query()
                .AsNoTracking()
                .AnyAsync(r => r.OwnerOrgUnitId == orgUnitId && r.ReportDate.Date == reportDate.Date && !r.IsDeleted);
        }

        public async Task<Dictionary<int, AssetCurrentStatusDto>> GetCurrentAssetStatusesAsync(List<int> assetIds)
        {
            if (assetIds == null || assetIds.Count == 0)
                return new Dictionary<int, AssetCurrentStatusDto>();

            var ids = assetIds.Distinct().ToList();

            var assets = await _assetRepository.Query()
                .AsNoTracking()
                .Where(a => ids.Contains(a.Id))
                .Select(a => new { a.Id, a.Status })
                .ToListAsync();

            if (assets.Count == 0)
                return new Dictionary<int, AssetCurrentStatusDto>();

            var result = new Dictionary<int, AssetCurrentStatusDto>();
            foreach (var a in assets)
            {
                result[a.Id] = new AssetCurrentStatusDto
                {
                    AssetId = a.Id,
                    Status = a.Status,
                    StatusTitle = _enumLabelProvider.GetTitle(a.Status)
                };
            }

            return result;
        }

        // ⭐ بازنویسی‌شده: join روی ActivityReportAttributeValue
        public async Task<Dictionary<int, LastActivityResultDto>> GetLastActivityResultsAsync(List<int> attributeIds)
        {
            if (attributeIds == null || attributeIds.Count == 0)
                return new Dictionary<int, LastActivityResultDto>();

            var ids = attributeIds.Distinct().ToList();

            var rows = await (from r in _activityResultRepository.Query().AsNoTracking()
                              join av in _attributeValueRepository.Query().AsNoTracking()
                                  on r.SourceId equals (int?)av.Id
                              where r.SourceType == MaintenanceSourceType.ActivityReportAttributeValue
                                    && ids.Contains(av.AttributeId)
                                    && r.PerformedById != null
                                    && !r.IsDeleted
                              orderby r.StartTime descending, r.Id descending
                              select new
                              {
                                  av.AttributeId,
                                  r.StartTime,
                                  r.DurationMinutes,
                                  r.PerformedById,
                                  PerformedByName = r.PerformedBy != null
                                      ? (r.PerformedBy.People != null
                                          ? r.PerformedBy.People.Name + " " + r.PerformedBy.People.LastName
                                          : r.PerformedBy.UserName)
                                      : null,
                                  r.TotalCost,
                                  r.Notes,
                                  r.Findings
                                  //r.ActivityReportId,
                                  //ReportDate = (DateTime?)r.ActivityReport!.ReportDate
                              }).ToListAsync();

            if (rows.Count == 0)
                return new Dictionary<int, LastActivityResultDto>();

            return rows
                .GroupBy(r => r.AttributeId)
                .ToDictionary(g => g.Key, g =>
                {
                    var r = g.First();
                    return new LastActivityResultDto
                    {
                        AttributeId = g.Key,
                        StartTime = r.StartTime,
                        DurationMinutes = r.DurationMinutes,
                        PerformedById = r.PerformedById,
                        PerformedByName = r.PerformedByName,
                        TotalCost = r.TotalCost,
                        Notes = r.Notes,
                        Findings = r.Findings
                        //ActivityReportId = r.ActivityReportId,
                        //ReportDate = r.ReportDate
                    };
                });
        }

        public async Task<Dictionary<int, AssetLastStatusChangeDto>> GetAssetLastStatusChangesAsync(List<int> assetIds)
        {
            if (assetIds == null || assetIds.Count == 0)
                return new Dictionary<int, AssetLastStatusChangeDto>();

            var ids = assetIds.Distinct().ToList();

            var rows = await _assetStatusRepository.Query()
                .AsNoTracking()
                .Where(s => ids.Contains(s.AssetId) && !s.IsDeleted)
                .OrderByDescending(s => s.FromDate)
                .ToListAsync();

            return rows
                .GroupBy(s => s.AssetId)
                .ToDictionary(
                    g => g.Key,
                    g =>
                    {
                        var s = g.First();
                        return new AssetLastStatusChangeDto
                        {
                            AssetId = s.AssetId,
                            PreviousStatus = s.PreviousStatus,
                            PreviousStatusTitle = s.PreviousStatus.HasValue
                                ? _enumLabelProvider.GetTitle(s.PreviousStatus.Value)
                                : null,
                            Status = s.Status,
                            StatusTitle = _enumLabelProvider.GetTitle(s.Status),
                            Remarks = s.Remarks
                        };
                    });
        }

        public async Task<List<AssetLastStatusChangeDto>> GetAssetStatusHistoryAsync(int assetId, int take)
        {
            var rows = await _assetStatusRepository.Query()
                .AsNoTracking()
                .Where(s => s.AssetId == assetId && !s.IsDeleted)
                .OrderByDescending(s => s.FromDate)
                .Take(take)
                .ToListAsync();

            return rows
                .Select(s => new AssetLastStatusChangeDto
                {
                    AssetId = s.AssetId,
                    PreviousStatus = s.PreviousStatus,
                    PreviousStatusTitle = s.PreviousStatus.HasValue
                        ? _enumLabelProvider.GetTitle(s.PreviousStatus.Value)
                        : null,
                    Status = s.Status,
                    StatusTitle = _enumLabelProvider.GetTitle(s.Status),
                    Remarks = s.Remarks
                })
                .ToList();
        }

        // ⭐ بازنویسی‌شده: history از طریق join + Take
        public async Task<List<ActivityHistoryDto>> GetActivityHistoryAsync(int attributeId, int take)
        {
            var rows = await (from r in _activityResultRepository.Query().AsNoTracking()
                              join av in _attributeValueRepository.Query().AsNoTracking()
                                  on r.SourceId equals (int?)av.Id
                              where av.AttributeId == attributeId
                                    && r.SourceType == MaintenanceSourceType.ActivityReportAttributeValue
                                    && !r.IsDeleted
                              orderby r.StartTime descending, r.Id descending
                              select new
                              {
                                  r.Id,
                                  r.StartTime,
                                  r.DurationMinutes,
                                  r.PerformedById,
                                  PerformedByName = r.PerformedBy != null
                                      ? (r.PerformedBy.People != null
                                          ? r.PerformedBy.People.Name + " " + r.PerformedBy.People.LastName
                                          : r.PerformedBy.UserName)
                                      : null,
                                  r.TotalCost,
                                  r.Notes,
                                  r.Findings,
                                  r.Actions,
                                  r.Recommendations,
                                  r.ResultStatus
                                  //r.ActivityReportId,
                                  //ReportDate = (DateTime?)r.ActivityReport!.ReportDate
                              })
                              .Take(take)
                              .ToListAsync();

            return rows.Select(r => new ActivityHistoryDto
            {
                AttributeId = attributeId,
                //ActivityReportId = r.ActivityReportId,
                //ReportDate = r.ReportDate,
                StartTime = r.StartTime,
                DurationMinutes = r.DurationMinutes,
                PerformedById = r.PerformedById,
                PerformedByName = r.PerformedByName,
                TotalCost = r.TotalCost,
                Notes = r.Notes,
                Findings = r.Findings,
                Actions = r.Actions,
                Recommendations = r.Recommendations,
                ResultStatus = r.ResultStatus,
                ResultStatusTitle = _enumLabelProvider.GetTitle(r.ResultStatus)
            }).ToList();
        }
    }
}