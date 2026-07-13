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
    public class OperationReportService : BaseService<OperationReportEntity, OperationReportDto, int>, IOperationReportService
    {
        private readonly IRepository<OperationReportItemEntity, int> _itemRepository;
        private readonly IRepository<EquipmentStatusEntity, int> _equipmentStatusRepository;
        private readonly IRepository<OperationVisitEntity, int> _visitRepository;

        public OperationReportService(
            IRepository<OperationReportEntity, int> repository,
            IRepository<OperationReportItemEntity, int> itemRepository,
            IRepository<EquipmentStatusEntity, int> equipmentStatusRepository,
            IRepository<OperationVisitEntity, int> visitRepository,
            IMapper mapper,
            ILogger<OperationReportService> logger)
            : base(repository, mapper, logger)
        {
            _itemRepository = itemRepository;
            _equipmentStatusRepository = equipmentStatusRepository;
            _visitRepository = visitRepository;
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

        public async Task<OperationReportDto> CreateWithItemsAsync(CreateOperationReportDto dto)
        {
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
