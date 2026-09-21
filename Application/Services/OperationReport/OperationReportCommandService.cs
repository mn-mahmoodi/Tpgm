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
    public class OperationReportCommandService : BaseWriteService<OperationReportEntity, CreateOperationReportDto, UpdateOperationReportDto, OperationReportDto, int>, IOperationReportCommandService
    {
        private readonly IRepository<OperationReportItemEntity, int> _itemRepository;
        private readonly IRepository<EquipmentStatusEntity, int> _equipmentStatusRepository;
        private readonly IRepository<OperationVisitEntity, int> _visitRepository;
        private readonly IRepository<OperationReportAttributeEntity, int> _attributeRepository;
        private readonly IRepository<SystemEnumEntity, int> _systemEnumRepository;
        private readonly IRepository<AssetEntity, int> _assetRepository;

        public OperationReportCommandService(
            IRepository<OperationReportEntity, int> repository,
            IRepository<OperationReportItemEntity, int> itemRepository,
            IRepository<EquipmentStatusEntity, int> equipmentStatusRepository,
            IRepository<OperationVisitEntity, int> visitRepository,
            IRepository<OperationReportAttributeEntity, int> attributeRepository,
            IRepository<SystemEnumEntity, int> systemEnumRepository,
            IRepository<AssetEntity, int> assetRepository,
            IMapper mapper,
            ILogger<OperationReportCommandService> logger)
            : base(repository, mapper, logger)
        {
            _itemRepository = itemRepository;
            _equipmentStatusRepository = equipmentStatusRepository;
            _visitRepository = visitRepository;
            _attributeRepository = attributeRepository;
            _systemEnumRepository = systemEnumRepository;
            _assetRepository = assetRepository;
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
                    visit.OperationReportId = entity.Id;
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

            // 3b. Create global visits (not tied to a specific unit)
            foreach (var visitDto in dto.GlobalOperationVisits)
            {
                var visit = _mapper.Map<OperationVisitEntity>(visitDto);
                visit.OperationReportId = entity.Id;
                visit.OperationReportItemId = null;
                await _visitRepository.AddAsync(visit);
            }

            await _repository.SaveChangesAsync();

            // 4. بروزرسانی StatusId دارایی‌ها
            await UpdateAssetStatusesAsync(dto.ReportItems, dto.GlobalEquipmentStatuses);

            // بارگذاری مجدد و بازگشت
            return _mapper.Map<OperationReportDto>(await LoadFullReportAsync(entity.Id));
        }

        public async Task<OperationReportDto> UpdateWithItemsAsync(int id, UpdateOperationReportDto dto)
        {
            var existingReport = await LoadFullReportAsync(id);
            if (existingReport == null)
                throw new NotFoundException($"OperationReport with id {id} not found.");

            // به‌روزرسانی خواص اصلی
            _mapper.Map(dto, existingReport);

            // Soft Delete تمام زیرمجموعه‌های قدیمی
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

            // GlobalOperationVisits جدید
            foreach (var globalVisitDto in dto.GlobalOperationVisits)
            {
                var globalVisit = _mapper.Map<OperationVisitEntity>(globalVisitDto);
                globalVisit.OperationReportId = existingReport.Id;
                globalVisit.OperationReportItemId = null;
                globalVisit.Id = 0;
                existingReport.GlobalOperationVisits.Add(globalVisit);
            }

            await _repository.SaveChangesAsync();

            // بروزرسانی StatusId دارایی‌ها
            await UpdateAssetStatusesAsync(dto.ReportItems, dto.GlobalEquipmentStatuses);

            // بارگذاری مجدد و فیلتر کردن آیتم‌های حذف‌شده
            var loaded = await LoadFullReportAsync(id);

            loaded.ReportItems = loaded.ReportItems.Where(i => !i.IsDeleted).ToList();
            foreach (var item in loaded.ReportItems)
            {
                item.EquipmentStatuses = item.EquipmentStatuses.Where(e => !e.IsDeleted).ToList();
                item.OperationVisits = item.OperationVisits.Where(v => !v.IsDeleted).ToList();
            }
            loaded.GlobalEquipmentStatuses = loaded.GlobalEquipmentStatuses.Where(g => !g.IsDeleted).ToList();
            loaded.GlobalOperationVisits = loaded.GlobalOperationVisits.Where(g => !g.IsDeleted).ToList();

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
                .Include(r => r.GlobalOperationVisits)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (report != null)
            {
                report.ReportItems = report.ReportItems.Where(i => !i.IsDeleted).ToList();
                foreach (var item in report.ReportItems)
                {
                    item.EquipmentStatuses = item.EquipmentStatuses.Where(e => !e.IsDeleted).ToList();
                    item.OperationVisits = item.OperationVisits.Where(v => !v.IsDeleted).ToList();
                }
                report.GlobalEquipmentStatuses = report.GlobalEquipmentStatuses.Where(g => !g.IsDeleted).ToList();
                report.GlobalOperationVisits = report.GlobalOperationVisits.Where(g => !g.IsDeleted).ToList();
            }

            return report;
        }

        private async Task UpdateAssetStatusesAsync(
            List<CreateOperationReportItemDto> reportItems,
            List<CreateEquipmentStatusDto> globalEquipmentStatuses)
        {
            var assetStatusMap = new Dictionary<int, int>();

            foreach (var itemDto in reportItems)
                foreach (var statusDto in itemDto.EquipmentStatuses)
                    assetStatusMap[statusDto.AssetId] = statusDto.EquipmentStatusId;

            foreach (var statusDto in globalEquipmentStatuses)
                assetStatusMap[statusDto.AssetId] = statusDto.EquipmentStatusId;

            await ApplyAssetStatusUpdatesAsync(assetStatusMap);
        }

        private async Task UpdateAssetStatusesAsync(
            List<UpdateOperationReportItemDto> reportItems,
            List<UpdateEquipmentStatusDto> globalEquipmentStatuses)
        {
            var assetStatusMap = new Dictionary<int, int>();

            foreach (var itemDto in reportItems)
                foreach (var statusDto in itemDto.EquipmentStatuses)
                    assetStatusMap[statusDto.AssetId] = statusDto.EquipmentStatusId;

            foreach (var statusDto in globalEquipmentStatuses)
                assetStatusMap[statusDto.AssetId] = statusDto.EquipmentStatusId;

            await ApplyAssetStatusUpdatesAsync(assetStatusMap);
        }

        private async Task ApplyAssetStatusUpdatesAsync(Dictionary<int, int> assetStatusMap)
        {
            foreach (var kvp in assetStatusMap)
            {
                var asset = await _assetRepository.GetByIdAsync(kvp.Key);
                if (asset != null)
                {
                    asset.StatusId = kvp.Value;
                    _assetRepository.Update(asset);
                }
            }

            await _repository.SaveChangesAsync();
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
            foreach (var globalVisit in report.GlobalOperationVisits.ToList())
                globalVisit.IsDeleted = true;
        }
    }
}
