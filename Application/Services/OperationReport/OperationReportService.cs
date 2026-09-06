using Application.DTOs;
using Application.Interfaces.OperationReport;
using AutoMapper;
using Core.Entities;
using Core.Exceptions;
using Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Application.Services.OperationReport
{
    public class OperationReportService : BaseService<OperationReportEntity, OperationReportDto, OperationReportListDto, int>, IOperationReportService
    {
        private readonly IRepository<OperationReportItemEntity, int> _itemRepository;
        private readonly IRepository<EquipmentStatusEntity, int> _equipmentStatusRepository;
        private readonly IRepository<OperationVisitEntity, int> _visitRepository;
        private readonly IRepository<OperationReportAttributeEntity, int> _attributeRepository;
        private readonly IRepository<SystemEnumEntity, int> _systemEnumRepository;

        public OperationReportService(
            IRepository<OperationReportEntity, int> repository,
            IRepository<OperationReportItemEntity, int> itemRepository,
            IRepository<EquipmentStatusEntity, int> equipmentStatusRepository,
            IRepository<OperationVisitEntity, int> visitRepository,
            IRepository<OperationReportAttributeEntity, int> attributeRepository,
            IRepository<SystemEnumEntity, int> systemEnumRepository,
            IMapper mapper,
            ILogger<OperationReportService> logger)
            : base(repository, mapper, logger)
        {
            _itemRepository = itemRepository;
            _equipmentStatusRepository = equipmentStatusRepository;
            _visitRepository = visitRepository;
            _attributeRepository = attributeRepository;
            _systemEnumRepository = systemEnumRepository;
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

        public async Task<OperationReportDto> ApproveAsync(int id, int approvedById, OperationReportApproveDto approveDto)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null)
                throw new NotFoundException($"OperationReport with id {id} not found");

            entity.IsApproved = approveDto.IsApproved;
            entity.ApprovedById = approvedById;
            entity.ApprovedDate = DateTime.UtcNow;
            if (approveDto.Summary != null)
                entity.Summary = approveDto.Summary;

            _repository.Update(entity);
            await _repository.SaveChangesAsync();

            return _mapper.Map<OperationReportDto>(entity);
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

        public  async Task<IEnumerable<OperationReportListDto>> GetAll2Async()
        {
            var query = _repository.Query();
            var entities = await query.ToListAsync();
            return _mapper.Map<IEnumerable<OperationReportListDto>>(entities);
            /*
            var reports = await _repository.Query()
                .AsNoTracking()
                .Include(r => r.ShiftType)
                .Include(r => r.ShiftEngineer)
                .Include(r => r.ApprovedBy)
                .OrderByDescending(r => r.ReportDate)
                .ToListAsync();

            if (!reports.Any())
                return Enumerable.Empty<OperationReportListDto>();

            var reportIds = reports.Select(r => r.Id).ToList();

            var allItems = await _itemRepository.Query()
                .AsNoTracking()
                .Where(i => reportIds.Contains(i.OperationReportId) && !i.IsDeleted)
                .ToListAsync();

            var itemIds = allItems.Select(i => i.Id).ToList();

            var allEquipmentStatuses = await _equipmentStatusRepository.Query()
                .AsNoTracking()
                .Where(e => reportIds.Contains(e.OperationReportId) && !e.IsDeleted)
                .Include(e => e.Asset)
                    .ThenInclude(a => a.CatalogItem)
                .Include(e => e.EquipmentStatus)
                .ToListAsync();

            var allVisits = await _visitRepository.Query()
                .AsNoTracking()
                .Where(v => itemIds.Contains(v.OperationReportItemId) && !v.IsDeleted)
                .Include(v => v.VisitType)
                .ToListAsync();

            return reports.Select(report =>
            {
                var dto = _mapper.Map<OperationReportDto>(report);

                dto.ReportItems = allItems
                    .Where(i => i.OperationReportId == report.Id)
                    .Select(i =>
                    {
                        var itemDto = _mapper.Map<OperationReportItemDto>(i);
                        itemDto.EquipmentStatuses = allEquipmentStatuses
                            .Where(e => e.OperationReportItemId == i.Id)
                            .Select(e => _mapper.Map<EquipmentStatusDto>(e))
                            .ToList();
                        itemDto.OperationVisits = allVisits
                            .Where(v => v.OperationReportItemId == i.Id)
                            .Select(v => _mapper.Map<OperationVisitDto>(v))
                            .ToList();
                        return itemDto;
                    })
                    .ToList();

                dto.GlobalEquipmentStatuses = allEquipmentStatuses
                    .Where(e => e.OperationReportId == report.Id && e.OperationReportItemId == null)
                    .Select(e => _mapper.Map<EquipmentStatusDto>(e))
                    .ToList();

                return dto;
            }).ToList();
            */
        }

        public override async Task<OperationReportDto?> GetByIdAsync(int id)
        {
            var report = await _repository.Query()
                .AsNoTracking()
                .Include(r => r.ShiftType)
                .Include(r => r.ShiftEngineer)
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
                    .ThenInclude(a => a.CatalogItem)
                .Include(e => e.EquipmentStatus)
                .ToListAsync();

            var visits = await _visitRepository.Query()
                .AsNoTracking()
                .Where(v => itemIds.Contains(v.OperationReportItemId) && !v.IsDeleted)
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

            return dto;
        }

        public async Task<OperationReportDto> CreateWithItemsAsync(CreateOperationReportDto dto)
        {
            // 0. Validate equipment statuses against allowed statuses before saving
            var allStatuses = new List<EquipmentStatusEntity>();
            foreach (var itemDto in dto.ReportItems)
                allStatuses.AddRange(itemDto.EquipmentStatuses.Select(s => _mapper.Map<EquipmentStatusEntity>(s)));
            allStatuses.AddRange(dto.GlobalEquipmentStatuses.Select(s => _mapper.Map<EquipmentStatusEntity>(s)));
            //await ValidateEquipmentStatusesAsync(allStatuses);

            // 1. Map and save the report header
            var entity = _mapper.Map<OperationReportEntity>(dto);
            await _repository.AddAsync(entity);
            await _repository.SaveChangesAsync();

            // 2. Create items with equipment statuses and visits
            foreach (var itemDto in dto.ReportItems)
            {
                var item = _mapper.Map<OperationReportItemEntity>(itemDto);
                item.OperationReportId = entity.Id;
                await _itemRepository.AddAsync(item);
                await _itemRepository.SaveChangesAsync();

                // 2a. Create equipment statuses for this item
                foreach (var statusDto in itemDto.EquipmentStatuses)
                {
                    var status = _mapper.Map<EquipmentStatusEntity>(statusDto);
                    status.OperationReportId = entity.Id;
                    status.OperationReportItemId = item.Id;
                    await _equipmentStatusRepository.AddAsync(status);
                }

                // 2b. Create visits for this item
                foreach (var visitDto in itemDto.OperationVisits)
                {
                    var visit = _mapper.Map<OperationVisitEntity>(visitDto);
                    visit.OperationReportItemId = item.Id;
                    await _visitRepository.AddAsync(visit);
                }
            }

            // 3. Create global equipment statuses (not tied to a specific item)
            foreach (var statusDto in dto.GlobalEquipmentStatuses)
            {
                var status = _mapper.Map<EquipmentStatusEntity>(statusDto);
                status.OperationReportId = entity.Id;
                status.OperationReportItemId = null;
                await _equipmentStatusRepository.AddAsync(status);
            }

            await _repository.SaveChangesAsync();
            // بارگذاری مجدد و بازگشت
            return _mapper.Map<OperationReportDto>(await LoadFullReportAsync(entity.Id));
        }

        // ===== متد Update با DTO اختصاصی =====
        public async Task<OperationReportDto> UpdateWithItemsAsync(int id, UpdateOperationReportDto dto)
        {
            var existingReport = await LoadFullReportAsync(id);
            if (existingReport == null)
                throw new NotFoundException($"OperationReport with id {id} not found.");

            // Validate equipment statuses against allowed statuses before saving
            var allStatuses = new List<EquipmentStatusEntity>();
            foreach (var itemDto in dto.ReportItems)
                allStatuses.AddRange(itemDto.EquipmentStatuses.Select(s => _mapper.Map<EquipmentStatusEntity>(s)));
            allStatuses.AddRange(dto.GlobalEquipmentStatuses.Select(s => _mapper.Map<EquipmentStatusEntity>(s)));
            //await ValidateEquipmentStatusesAsync(allStatuses);

            // به‌روزرسانی خواص اصلی
            _mapper.Map(dto, existingReport);

            // Soft Delete تمام زیرمجموعه‌های قدیمی (بدون Clear)
            SoftDeleteAllChildren(existingReport);

            // ایجاد آیتم‌های جدید
            foreach (var itemDto in dto.ReportItems)
            {
                var newItem = _mapper.Map<OperationReportItemEntity>(itemDto);
                newItem.OperationReportId = existingReport.Id;
                newItem.Id = 0;
                existingReport.ReportItems.Add(newItem);

                // وضعیت‌های تجهیزات
                foreach (var eqDto in itemDto.EquipmentStatuses)
                {
                    var eq = _mapper.Map<EquipmentStatusEntity>(eqDto);
                    eq.OperationReportId = existingReport.Id;
                    eq.OperationReportItemId = newItem.Id;
                    eq.Id = 0;
                    newItem.EquipmentStatuses.Add(eq);
                }

                // بازدیدها
                foreach (var visitDto in itemDto.OperationVisits)
                {
                    var visit = _mapper.Map<OperationVisitEntity>(visitDto);
                    visit.OperationReportItemId = newItem.Id;
                    visit.Id = 0;
                    newItem.OperationVisits.Add(visit);
                }
            }

            // GlobalEquipmentStatuses جدید
            foreach (var globalDto in dto.GlobalEquipmentStatuses)
            {
                var global = _mapper.Map<EquipmentStatusEntity>(globalDto);
                global.OperationReportId = existingReport.Id;
                global.OperationReportItemId = null;
                global.Id = 0;
                existingReport.GlobalEquipmentStatuses.Add(global);
            }

            // محافظت از کلید اصلی
           // await _repository.UpdateWithKeyProtectionAsync(existingReport, id);

            // ذخیره‌سازی
            await _repository.SaveChangesAsync();

            // بارگذاری مجدد و فیلتر کردن آیتم‌های حذف‌شده
            var loaded = await LoadFullReportAsync(id);

            // فیلتر کردن آیتم‌های حذف‌شده قبل از نگاشت
            loaded.ReportItems = loaded.ReportItems.Where(i => !i.IsDeleted).ToList();
            foreach (var item in loaded.ReportItems)
            {
                item.EquipmentStatuses = item.EquipmentStatuses.Where(e => !e.IsDeleted).ToList();
                item.OperationVisits = item.OperationVisits.Where(v => !v.IsDeleted).ToList();
            }
            loaded.GlobalEquipmentStatuses = loaded.GlobalEquipmentStatuses.Where(g => !g.IsDeleted).ToList();

            return _mapper.Map<OperationReportDto>(loaded);
        }

        // ===== متدهای کمکی =====
        private async Task ValidateEquipmentStatusesAsync(IEnumerable<EquipmentStatusEntity> statuses)
        {
            var assetIds = statuses.Select(s => s.AssetId).Distinct().ToList();
            var attributes = await _attributeRepository.Query()
                .AsNoTracking()
                .Where(a => assetIds.Contains((int)a.AssetId) && a.IsActive && a.AllowedStatusId != null)
                .ToListAsync();

            var allowedStatusParentIds = attributes.Select(a => a.AllowedStatusId!.Value).Distinct().ToList();
            var allowedChildStatuses = await _systemEnumRepository.Query()
                .AsNoTracking()
                .Where(e => allowedStatusParentIds.Contains(e.ParentId ?? 0) && e.IsActive)
                .ToListAsync();

            foreach (var status in statuses)
            {
                var attribute = attributes.FirstOrDefault(a => a.AssetId == status.AssetId);
                if (attribute == null)
                    throw new LogicException($"تنظیمات وضعیت تجهیز برای دارایی با شناسه {status.AssetId} یافت نشد");

                var isAllowed = allowedChildStatuses.Any(s => s.ParentId == attribute.AllowedStatusId && s.Id == status.EquipmentStatusId);
                if (!isAllowed)
                    throw new LogicException($"وضعیت تجهیز با شناسه {status.EquipmentStatusId} برای دارایی با شناسه {status.AssetId} مجاز نیست");
            }
        }

        private async Task<OperationReportEntity?> LoadFullReportAsync(int id)
        {
            var report = await _repository.Query()
                .Include(r => r.ShiftType)
                .Include(r => r.ShiftEngineer)
                .Include(r => r.ApprovedBy)
                .Include(r => r.ReportItems)
                    .ThenInclude(i => i.EquipmentStatuses)
                .Include(r => r.ReportItems)
                    .ThenInclude(i => i.OperationVisits)
                .Include(r => r.GlobalEquipmentStatuses)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (report != null)
            {
                // فیلتر کردن آیتم‌های حذف‌شده
                report.ReportItems = report.ReportItems.Where(i => !i.IsDeleted).ToList();
                foreach (var item in report.ReportItems)
                {
                    item.EquipmentStatuses = item.EquipmentStatuses.Where(e => !e.IsDeleted).ToList();
                    item.OperationVisits = item.OperationVisits.Where(v => !v.IsDeleted).ToList();
                }
                report.GlobalEquipmentStatuses = report.GlobalEquipmentStatuses.Where(g => !g.IsDeleted).ToList();

                // اگر می‌خواهید OperationReportItemId در globalEquipmentStatuses null باشد، اینجا می‌توانید تنظیم کنید
                // اما بهتر است در دیتابیس درست ذخیره شود و نیاز به تغییر دستی نباشد.
            }

            return report;
        }

        private void SoftDeleteAllChildren(OperationReportEntity report)
        {
            foreach (var item in report.ReportItems.ToList())
            {
                item.IsDeleted = true;
                foreach (var eq in item.EquipmentStatuses.ToList())
                    eq.IsDeleted = true;
                foreach (var visit in item.OperationVisits.ToList())
                    visit.IsDeleted = true;
            }
            foreach (var global in report.GlobalEquipmentStatuses.ToList())
                global.IsDeleted = true;
        }
    }
}
