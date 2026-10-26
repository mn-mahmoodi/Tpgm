using Application.DTOs.Asset;
using Application.DTOs.Maintenance;
using Application.Interfaces.Asset;
using Application.Interfaces.Common;
using Application.Services;
using Application.Services.Maintenance;
using AutoMapper;
using Core.Entities;
using Core.Exceptions;
using Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Application.Services.Asset
{
    public class AssetCommandService : BaseWriteService<AssetEntity, AssetDto, AssetDto, AssetDto, int>, IAssetCommandService
    {
        private readonly IRepository<MaintenanceActivityAssignmentEntity, int> _assignmentRepo;
        private readonly IMaintenanceActivitySyncService _syncService;
        private readonly IAttachmentInheritanceService _inheritanceService;

        public AssetCommandService(
            IRepository<AssetEntity, int> repo,
            IRepository<MaintenanceActivityAssignmentEntity, int> assignmentRepo,
            IMaintenanceActivitySyncService syncService,
            IAttachmentInheritanceService inheritanceService,
            IMapper mapper,
            ILogger<AssetCommandService> logger)
            : base(repo, mapper, logger)
        {
            _assignmentRepo = assignmentRepo;
            _syncService = syncService;
            _inheritanceService = inheritanceService;
        }

        public override async Task<AssetDto> CreateAsync(AssetDto dto)
        {
            // ۱. ذخیره اطلاعات اصلی دارایی
            var entity = _mapper.Map<AssetEntity>(dto);
            await _repository.AddAsync(entity);
            await _repository.SaveChangesAsync();

            // ۲. ذخیره فعالیت‌های نگهداری (اگر در DTO ارسال شده باشند)
            if (dto.MaintenanceActivities != null && dto.MaintenanceActivities.Any())
            {
                await SaveMaintenanceActivitiesAsync(entity.Id, dto.MaintenanceActivities);
            }
            else
            {
                // اگر ارسال نشده، از کاتالوگ ارث‌بری کن (منطق قبلی شما)
                await _syncService.SyncCatalogToAssetAsync(entity.Id);
            }

            // ۳. همگام‌سازی پیوست‌ها
            await _inheritanceService.SyncCatalogAttachmentsToAssetAsync(dto.CatalogId, entity.Id);

            return _mapper.Map<AssetDto>(entity);
        }

        public override async Task UpdateAsync(int id, AssetDto dto)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null) throw new NotFoundException("Asset not found");

            _mapper.Map(dto, entity);
            await _repository.SaveChangesAsync();

            // ⭐ به‌روزرسانی فعالیت‌های نگهداری
            if (dto.MaintenanceActivities != null)
            {
                // پاک کردن انتساب‌های قبلی این دارایی
                var existing = await _assignmentRepo.Query()
                    .Where(x => x.AssetId == id)
                    .ToListAsync();
                foreach (var item in existing)
                    _assignmentRepo.Remove(item);
                await _assignmentRepo.SaveChangesAsync();

                // درج موارد جدید
                if (dto.MaintenanceActivities.Any())
                {
                    await SaveMaintenanceActivitiesAsync(id, dto.MaintenanceActivities);
                }
            }
        }

        // ⭐ متد اصلی ذخیره فعالیت‌ها با تمام فیلدهای زمان‌بندی
        private async Task SaveMaintenanceActivitiesAsync(int assetId, List<MaintenanceActivityAssignmentDto> assignments)
        {
            foreach (var item in assignments)
            {
                var assignment = new MaintenanceActivityAssignmentEntity
                {
                    AssetId = assetId,
                    MaintenanceActivityId = item.MaintenanceActivityId,

                    // فیلدهای زمان‌بندی
                    TriggerTypeId = item.TriggerTypeId,
                    IntervalValue = item.IntervalValue,
                    IntervalUnitId = item.IntervalUnitId,
                    IntervalOperatingHours = item.IntervalOperatingHours,
                    IntervalCycles = item.IntervalCycles,
                    ConditionCriteria = item.ConditionCriteria,
                    EventTypeId = item.EventTypeId
                };
                await _assignmentRepo.AddAsync(assignment);
            }
            await _assignmentRepo.SaveChangesAsync();
        }
    }
}