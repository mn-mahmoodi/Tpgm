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
        private readonly IRepository<AssetEntity, int> _assetRepository;
        private readonly IRepository<AssetStatusEntity, int> _assetStatusRepository;
        private readonly IRepository<MaintenanceActivityResultEntity, int> _activityResultRepository;
        private readonly IRepository<OperationReportAttributeValueEntity, int> _attributeValueRepository;

        public OperationReportQueryService(
            IRepository<OperationReportEntity, int> repository,
            IRepository<OperationReportItemEntity, int> itemRepository,
            IRepository<AssetEntity, int> assetRepository,
            IRepository<AssetStatusEntity, int> assetStatusRepository,
            IRepository<MaintenanceActivityResultEntity, int> activityResultRepository,
            IRepository<OperationReportAttributeValueEntity, int> attributeValueRepository,
            IMapper mapper,
            ILogger<OperationReportQueryService> logger)
            : base(repository, mapper, logger)
        {
            _itemRepository = itemRepository;
            _assetRepository = assetRepository;
            _assetStatusRepository = assetStatusRepository;
            _activityResultRepository = activityResultRepository;
            _attributeValueRepository = attributeValueRepository;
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
                    .ThenInclude(a => a.Assignments).ThenInclude(x => x.Scope)
                .Include(r => r.AttributeValues.Where(v => v.OperationReportItemId == null)).ThenInclude(v => v.Attribute)
                    .ThenInclude(a => a.Assignments).ThenInclude(x => x.ReportType)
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
                    .ThenInclude(a => a.Assignments).ThenInclude(x => x.Scope)
                .Include(r => r.ReportItems).ThenInclude(i => i.AttributeValues).ThenInclude(v => v.Attribute)
                    .ThenInclude(a => a.Assignments).ThenInclude(x => x.ReportType)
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

        public async Task<Dictionary<int, AssetCurrentStatusDto>> GetCurrentAssetStatusesAsync(List<int> assetIds)
        {
            if (assetIds == null || assetIds.Count == 0)
                return new Dictionary<int, AssetCurrentStatusDto>();

            var ids = assetIds.Distinct().ToList();

            // وضعیت فعلی هر دارایی (به‌همراه عنوان وضعیت از SystemEnum)
            var assets = await _assetRepository.Query()
                .AsNoTracking()
                .Where(a => ids.Contains(a.Id))
                .Select(a => new
                {
                    a.Id,
                    a.StatusId,
                    StatusTitle = a.Status != null ? a.Status.Title : null
                })
                .ToListAsync();

            if (assets.Count == 0)
                return new Dictionary<int, AssetCurrentStatusDto>();

            // آخرین تاریخ تغییر وضعیت هر دارایی (از تاریخچه AssetStatus — در صورت وجود)
            var lastChanged = await _assetStatusRepository.Query()
                .AsNoTracking()
                .Where(s => ids.Contains(s.AssetId) && !s.IsDeleted)
                .GroupBy(s => s.AssetId)
                .Select(g => new { AssetId = g.Key, LastChangedAt = g.Max(s => s.ChangedAt) })
                .ToDictionaryAsync(x => x.AssetId, x => x.LastChangedAt);

            var result = new Dictionary<int, AssetCurrentStatusDto>();
            foreach (var a in assets)
            {
                result[a.Id] = new AssetCurrentStatusDto
                {
                    AssetId = a.Id,
                    StatusId = a.StatusId,
                    StatusTitle = a.StatusTitle,
                    LastChangedAt = lastChanged.TryGetValue(a.Id, out var changedAt) ? changedAt : (DateTime?)null
                };
            }

            return result;
        }

        public async Task<Dictionary<int, LastActivityResultDto>> GetLastActivityResultsAsync(List<int> attributeIds)
        {
            if (attributeIds == null || attributeIds.Count == 0)
                return new Dictionary<int, LastActivityResultDto>();

            var ids = attributeIds.Distinct().ToList();

            // ۱) آخرین نتیجه انجام‌شده هر Attribute (آخرین StartTime، در صورت تساوی بالاترین Id)
            // گزارشِ نتیجه از FK سایه‌ای OperationReportEntityId / OperationReportItemEntityId خوانده می‌شود
            var rows = await _activityResultRepository.Query()
                .AsNoTracking()
                .Where(r => r.AttributeId != null
                         && ids.Contains(r.AttributeId.Value)
                         && r.PerformedById != null
                         && !r.IsDeleted)
                .OrderByDescending(r => r.StartTime)
                .ThenByDescending(r => r.Id)
                .Select(r => new
                {
                    AttributeId = r.AttributeId!.Value,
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
                    ReportId = EF.Property<int?>(r, "OperationReportEntityId"),
                    ItemId = EF.Property<int?>(r, "OperationReportItemEntityId")
                })
                .ToListAsync();

            if (rows.Count == 0)
                return new Dictionary<int, LastActivityResultDto>();

            var lastByAttribute = rows
                .GroupBy(r => r.AttributeId)
                .ToDictionary(g => g.Key, g => g.First());

            // ۲) گزارش مرتبط: FK مستقیم، یا از طریق آیتم گزارش
            var itemIds = lastByAttribute.Values
                .Where(r => r.ReportId == null && r.ItemId != null)
                .Select(r => r.ItemId!.Value)
                .Distinct()
                .ToList();

            var itemToReport = itemIds.Count > 0
                ? await _itemRepository.Query()
                    .AsNoTracking()
                    .Where(i => itemIds.Contains(i.Id))
                    .ToDictionaryAsync(i => i.Id, i => i.OperationReportId)
                : new Dictionary<int, int>();

            var reportIdByAttribute = new Dictionary<int, int?>();
            foreach (var pair in lastByAttribute)
            {
                var r = pair.Value;
                int? reportId = r.ReportId;
                if (reportId == null && r.ItemId != null && itemToReport.TryGetValue(r.ItemId.Value, out var itemReportId))
                    reportId = itemReportId;
                reportIdByAttribute[pair.Key] = reportId;
            }

            // ۳) fallback (طبق محدودیت پرامپت): اگر گزارش از FK پیدا نشد، از OperationReportAttributeValue
            var unresolvedAttrs = reportIdByAttribute.Where(x => x.Value == null).Select(x => x.Key).ToList();
            if (unresolvedAttrs.Count > 0)
            {
                var avPairs = await _attributeValueRepository.Query()
                    .AsNoTracking()
                    .Where(v => unresolvedAttrs.Contains(v.AttributeId) && !v.IsDeleted)
                    .Select(v => new { v.AttributeId, v.OperationReportId })
                    .ToListAsync();

                var latestAvReport = avPairs
                    .GroupBy(v => v.AttributeId)
                    .ToDictionary(g => g.Key, g => g.Max(v => v.OperationReportId));

                foreach (var attrId in unresolvedAttrs)
                {
                    if (latestAvReport.TryGetValue(attrId, out var rid))
                        reportIdByAttribute[attrId] = rid;
                }
            }

            // ۴) تاریخ گزارش‌ها
            var reportIds = reportIdByAttribute.Values
                .Where(r => r != null)
                .Select(r => r!.Value)
                .Distinct()
                .ToList();

            var reportDates = reportIds.Count > 0
                ? await _repository.Query()
                    .AsNoTracking()
                    .Where(rp => reportIds.Contains(rp.Id))
                    .ToDictionaryAsync(rp => rp.Id, rp => rp.ReportDate)
                : new Dictionary<int, DateTime>();

            // ۵) ساخت خروجی
            var lastResults = new Dictionary<int, LastActivityResultDto>();
            foreach (var pair in lastByAttribute)
            {
                var r = pair.Value;
                var reportId = reportIdByAttribute[pair.Key];
                lastResults[pair.Key] = new LastActivityResultDto
                {
                    AttributeId = pair.Key,
                    StartTime = r.StartTime,
                    DurationMinutes = r.DurationMinutes,
                    PerformedById = r.PerformedById,
                    PerformedByName = r.PerformedByName,
                    TotalCost = r.TotalCost,
                    Notes = r.Notes,
                    Findings = r.Findings,
                    OperationReportId = reportId,
                    ReportDate = reportId != null && reportDates.TryGetValue(reportId.Value, out var reportDate)
                        ? reportDate
                        : (DateTime?)null
                };
            }

            return lastResults;
        }

        public async Task<Dictionary<int, AssetLastStatusChangeDto>> GetAssetLastStatusChangesAsync(List<int> assetIds)
        {
            if (assetIds == null || assetIds.Count == 0)
                return new Dictionary<int, AssetLastStatusChangeDto>();

            var ids = assetIds.Distinct().ToList();

            // آخرین تغییر وضعیت هر دارایی (تاریخچه AssetStatus به‌همراه Status / PreviousStatus / ChangedBy)
            var rows = await _assetStatusRepository.Query()
                .AsNoTracking()
                .Where(s => ids.Contains(s.AssetId) && !s.IsDeleted)
                .Include(s => s.Status)
                .Include(s => s.PreviousStatus)
                .Include(s => s.ChangedBy)
                    .ThenInclude(u => u!.People)
                .OrderByDescending(s => s.ChangedAt)
                .ToListAsync();

            // گروه‌بندی بر اساس AssetId و انتخاب اولین رکورد (آخرین ChangedAt)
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
                            PreviousStatusId = s.PreviousStatusId,
                            PreviousStatusTitle = s.PreviousStatus?.Title,
                            StatusId = s.StatusId,
                            StatusTitle = s.Status?.Title,
                            ChangedAt = s.ChangedAt,
                            ChangedById = s.ChangedById,
                            ChangedByName = s.ChangedBy != null
                                ? (s.ChangedBy.People != null
                                    ? s.ChangedBy.People.Name + " " + s.ChangedBy.People.LastName
                                    : s.ChangedBy.UserName)
                                : null,
                            Remarks = s.Remarks
                        };
                    });
        }

        public async Task<List<AssetLastStatusChangeDto>> GetAssetStatusHistoryAsync(int assetId, int take)
        {
            // تاریخچه کامل تغییرات وضعیت یک دارایی (جدیدترین ابتدا، حداکثر take ردیف)
            var rows = await _assetStatusRepository.Query()
                .AsNoTracking()
                .Where(s => s.AssetId == assetId && !s.IsDeleted)
                .Include(s => s.Status)
                .Include(s => s.PreviousStatus)
                .Include(s => s.ChangedBy)
                    .ThenInclude(u => u!.People)
                .OrderByDescending(s => s.ChangedAt)
                .Take(take)
                .ToListAsync();

            return rows
                .Select(s => new AssetLastStatusChangeDto
                {
                    AssetId = s.AssetId,
                    PreviousStatusId = s.PreviousStatusId,
                    PreviousStatusTitle = s.PreviousStatus?.Title,
                    StatusId = s.StatusId,
                    StatusTitle = s.Status?.Title,
                    ChangedAt = s.ChangedAt,
                    ChangedById = s.ChangedById,
                    ChangedByName = s.ChangedBy != null
                        ? (s.ChangedBy.People != null
                            ? s.ChangedBy.People.Name + " " + s.ChangedBy.People.LastName
                            : s.ChangedBy.UserName)
                        : null,
                    Remarks = s.Remarks
                })
                .ToList();
        }

        public async Task<List<ActivityHistoryDto>> GetActivityHistoryAsync(int attributeId, int take)
        {
            // ۱) نتایج این Attribute (مرتب‌سازی: StartTime نزولی، در صورت Null بودن StartTime از CreateDate)
            var rows = await _activityResultRepository.Query()
                .AsNoTracking()
                .Where(r => r.AttributeId == attributeId && !r.IsDeleted)
                .OrderByDescending(r => r.StartTime != null ? r.StartTime : r.CreateDate)
                .Take(take)
                .Select(r => new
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
                    r.ResultStatusId,
                    ResultStatusTitle = r.ResultStatus != null ? r.ResultStatus.Title : null,
                    ReportId = EF.Property<int?>(r, "OperationReportEntityId"),
                    ItemId = EF.Property<int?>(r, "OperationReportItemEntityId")
                })
                .ToListAsync();

            if (rows.Count == 0)
                return new List<ActivityHistoryDto>();

            // ۲) گزارش مرتبط: FK سایه‌ای مستقیم، یا از طریق آیتم گزارش
            // (MaintenanceActivityResultEntity هیچ nav مستقیمی به OperationReportEntity ندارد)
            var itemIds = rows
                .Where(r => r.ReportId == null && r.ItemId != null)
                .Select(r => r.ItemId!.Value)
                .Distinct()
                .ToList();

            var itemToReport = itemIds.Count > 0
                ? await _itemRepository.Query()
                    .AsNoTracking()
                    .Where(i => itemIds.Contains(i.Id))
                    .ToDictionaryAsync(i => i.Id, i => i.OperationReportId)
                : new Dictionary<int, int>();

            var reportIdByRow = new Dictionary<int, int?>();
            foreach (var r in rows)
            {
                int? reportId = r.ReportId;
                if (reportId == null && r.ItemId != null && itemToReport.TryGetValue(r.ItemId.Value, out var itemReportId))
                    reportId = itemReportId;
                reportIdByRow[r.Id] = reportId;
            }

            // ۳) fallback (طبق محدودیت پرامپت): اگر گزارش از FK پیدا نشد، از OperationReportAttributeValue
            var unresolvedRows = reportIdByRow.Where(x => x.Value == null).Select(x => x.Key).ToList();
            if (unresolvedRows.Count > 0)
            {
                var avPairs = await _attributeValueRepository.Query()
                    .AsNoTracking()
                    .Where(v => v.AttributeId == attributeId && !v.IsDeleted)
                    .Select(v => new { v.OperationReportId })
                    .ToListAsync();

                if (avPairs.Count > 0)
                {
                    var latestAvReport = avPairs.Max(v => v.OperationReportId);
                    foreach (var rowId in unresolvedRows)
                        reportIdByRow[rowId] = latestAvReport;
                }
            }

            // ۴) تاریخ گزارش‌ها
            var reportIds = reportIdByRow.Values
                .Where(r => r != null)
                .Select(r => r!.Value)
                .Distinct()
                .ToList();

            var reportDates = reportIds.Count > 0
                ? await _repository.Query()
                    .AsNoTracking()
                    .Where(rp => reportIds.Contains(rp.Id))
                    .ToDictionaryAsync(rp => rp.Id, rp => rp.ReportDate)
                : new Dictionary<int, DateTime>();

            // ۵) ساخت خروجی (با حفظ ترتیب)
            return rows
                .Select(r =>
                {
                    var reportId = reportIdByRow[r.Id];
                    return new ActivityHistoryDto
                    {
                        AttributeId = attributeId,
                        OperationReportId = reportId,
                        ReportDate = reportId != null && reportDates.TryGetValue(reportId.Value, out var reportDate)
                            ? reportDate
                            : (DateTime?)null,
                        StartTime = r.StartTime,
                        DurationMinutes = r.DurationMinutes,
                        PerformedById = r.PerformedById,
                        PerformedByName = r.PerformedByName,
                        TotalCost = r.TotalCost,
                        Notes = r.Notes,
                        Findings = r.Findings,
                        Actions = r.Actions,
                        Recommendations = r.Recommendations,
                        ResultStatusId = r.ResultStatusId,
                        ResultStatusTitle = r.ResultStatusTitle
                    };
                })
                .ToList();
        }
    }
}
