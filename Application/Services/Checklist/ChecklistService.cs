using Application.DTOs.ActivityReport;
using Application.DTOs.Checklist;
using Application.Interfaces.ActivityReport;
using Application.Services.ActivityReport;
using AutoMapper;
using Core.Entities;
using Core.Entities.ActivityReport;
using Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Application.Services.Checklist
{
    public interface IChecklistService : IService<MaintenanceChecklistEntity, ChecklistDto, ChecklistDto, int>
    {
        // دریافت چک‌لیست‌های تخصیص‌یافته به یک فیلد گزارش
        Task<List<ChecklistDto>> GetItemsByAttributeIdAsync(int activityReportAttributeId);
        Task<List<ChecklistDto>> GetByOwnerAsync(string ownerType, int ownerId);
        Task BulkSaveByOwnerAsync(BulkSaveChecklistDto dto);
    }

    public class ChecklistService : BaseService<MaintenanceChecklistEntity, ChecklistDto, ChecklistDto, int>, IChecklistService
    {
        private readonly IRepository<MaintenanceChecklistAssignmentEntity, int> _assignmentRepo;
        private readonly IRepository<MaintenanceChecklistEntity, int> _itemRepo;
        private readonly IMapper _mapper;

        public ChecklistService(
            IRepository<MaintenanceChecklistEntity, int> repository,
            IRepository<MaintenanceChecklistEntity, int> itemRepo,
            IRepository<MaintenanceChecklistAssignmentEntity, int> assignmentRepo,
            IMapper mapper,
            ILogger<ChecklistService> logger)
            : base(repository, mapper, logger)
        {
            _itemRepo = itemRepo;
            _assignmentRepo = assignmentRepo;
            _mapper = mapper;
        }

        public async Task<List<ChecklistDto>> GetItemsByAttributeIdAsync(int activityReportAttributeId)
        {
            // واکشی سوالاتی که به این فیلد پویای گزارش متصل شده‌اند
            var assignments = await _assignmentRepo.Query()
                .Include(a => a.MaintenanceChecklist)
                .Where(a => a.ActivityReportAttributeId == activityReportAttributeId && a.IsActive && !a.IsDeleted)
                .OrderBy(a => a.SortOrder)
                .ToListAsync();

            return _mapper.Map<List<ChecklistDto>>(
                assignments.Select(a => a.MaintenanceChecklist).ToList()
            );
        }

        public async Task<List<ChecklistDto>> GetByOwnerAsync000(string ownerType, int ownerId)
        {
            // واکشی انتساب‌ها برای مالک مشخص
            var query = _assignmentRepo.Query()
                .Include(a => a.MaintenanceChecklist)
                .Where(a => a.IsActive && !a.IsDeleted);

            // فیلتر بر اساس نوع مالک
            if (ownerType.Equals("category", StringComparison.OrdinalIgnoreCase))
                query = query.Where(a => a.CatalogCategoryId == ownerId);
            else if (ownerType.Equals("catalog", StringComparison.OrdinalIgnoreCase))
                query = query.Where(a => a.CatalogId == ownerId);
            else if (ownerType.Equals("asset", StringComparison.OrdinalIgnoreCase))
                query = query.Where(a => a.AssetId == ownerId);
            else if (ownerType.Equals("activity", StringComparison.OrdinalIgnoreCase))
                query = query.Where(a => a.MaintenanceActivityId == ownerId);
            else
                return new List<ChecklistDto>(); // نوع نامعتبر

            var items = await query
                .Select(a => a.MaintenanceChecklist)
                .OrderBy(i => i.SortOrder)
                .ToListAsync();

            return _mapper.Map<List<ChecklistDto>>(items);
        }

        public async Task BulkSaveAsync0000(BulkSaveChecklistDto dto)
        {
            // ۱. پیدا کردن انتساب‌های فعلی این مالک
            var existingAssignments = await _assignmentRepo.Query()
                .Include(a => a.MaintenanceChecklist)
                .Where(a => !a.IsDeleted && (
                    (dto.OwnerType == "category" && a.CatalogCategoryId == dto.OwnerId) ||
                    (dto.OwnerType == "catalog" && a.CatalogId == dto.OwnerId) ||
                    (dto.OwnerType == "asset" && a.AssetId == dto.OwnerId) ||
                    (dto.OwnerType == "activity" && a.MaintenanceActivityId == dto.OwnerId)
                )).ToListAsync();

            var existingItemIds = existingAssignments.Select(a => a.MaintenanceChecklistId).ToList();
            var incomingItemIds = dto.Items.Where(i => i.Id.HasValue).Select(i => i.Id!.Value).ToList();

            // ۲. حذف آیتم‌هایی که از لیست حذف شده‌اند
            var itemsToRemove = existingItemIds.Except(incomingItemIds).ToList();
            foreach (var itemId in itemsToRemove)
            {
                var assignment = existingAssignments.FirstOrDefault(a => a.MaintenanceChecklistId == itemId);
                if (assignment != null) _assignmentRepo.Remove(assignment);
                var item = await _itemRepo.GetByIdAsync(itemId);
                if (item != null) _itemRepo.Remove(item);
            }

            // ۳. افزودن یا به‌روزرسانی آیتم‌های جدید
            foreach (var dtoItem in dto.Items)
            {
                MaintenanceChecklistEntity itemEntity;

                if (dtoItem.Id.HasValue)
                {
                    // به‌روزرسانی آیتم موجود
                    itemEntity = await _itemRepo.GetByIdAsync(dtoItem.Id.Value);
                    if (itemEntity == null) continue; // اگر یافت نشد، رد شود

                    itemEntity.Text = dtoItem.Text;
                    itemEntity.InputTypeId = dtoItem.InputTypeId;
                    itemEntity.Unit = dtoItem.Unit;
                    itemEntity.MinValue = dtoItem.MinValue;
                    itemEntity.MaxValue = dtoItem.MaxValue;
                    itemEntity.IsRequired = dtoItem.IsRequired;
                    itemEntity.SortOrder = dtoItem.SortOrder;

                    _itemRepo.Update(itemEntity);
                }
                else
                {
                    // ایجاد آیتم جدید
                    itemEntity = new MaintenanceChecklistEntity
                    {
                        Text = dtoItem.Text,
                        InputTypeId = dtoItem.InputTypeId,
                        Unit = dtoItem.Unit,
                        MinValue = dtoItem.MinValue,
                        MaxValue = dtoItem.MaxValue,
                        IsRequired = dtoItem.IsRequired,
                        SortOrder = dtoItem.SortOrder,
                        IsActive = true
                    };

                    await _itemRepo.AddAsync(itemEntity);
                    await _itemRepo.SaveChangesAsync(); // ذخیره برای دریافت ID
                }
                // ایجاد انتساب برای مالک
                var newAssignment = new MaintenanceChecklistAssignmentEntity
                {
                    MaintenanceChecklistId = itemEntity.Id,
                    IsActive = true,
                    SortOrder = dtoItem.SortOrder
                };

                // ست کردن مالک بر اساس نوع
                if (dto.OwnerType == "category") newAssignment.CatalogCategoryId = dto.OwnerId;
                else if (dto.OwnerType == "catalog") newAssignment.CatalogId = dto.OwnerId;
                else if (dto.OwnerType == "asset") newAssignment.AssetId = dto.OwnerId;
                else if (dto.OwnerType == "activity") newAssignment.MaintenanceActivityId = dto.OwnerId;

                await _assignmentRepo.AddAsync(newAssignment);
                
            }

            await _assignmentRepo.SaveChangesAsync();
        }


        public async Task<List<ChecklistDto>> GetByOwnerAsync(string ownerType, int ownerId)
        {
            var query = _assignmentRepo.Query()
                .Include(a => a.MaintenanceChecklist)
                .Where(a => a.IsActive && !a.IsDeleted);

            if (ownerType.Equals("category", StringComparison.OrdinalIgnoreCase))
                query = query.Where(a => a.CatalogCategoryId == ownerId);
            else if (ownerType.Equals("catalog", StringComparison.OrdinalIgnoreCase))
                query = query.Where(a => a.CatalogId == ownerId);
            else if (ownerType.Equals("asset", StringComparison.OrdinalIgnoreCase))
                query = query.Where(a => a.AssetId == ownerId);
            else if (ownerType.Equals("attribute", StringComparison.OrdinalIgnoreCase))
                query = query.Where(a => a.ActivityReportAttributeId == ownerId);

            var items = await query
                .Select(a => a.MaintenanceChecklist)
                .OrderBy(i => i.SortOrder)
                .ToListAsync();

            return _mapper.Map<List<ChecklistDto>>(items);
        }

        public async Task BulkSaveByOwnerAsync(BulkSaveChecklistDto dto)
        {
            // ۱. حذف انتساب‌های قبلی که دیگر در لیست جدید نیستند
            var existingAssignments = await _assignmentRepo.Query()
                .Where(a => !a.IsDeleted && (
                    (dto.OwnerType == "category" && a.CatalogCategoryId == dto.OwnerId) ||
                    (dto.OwnerType == "catalog" && a.CatalogId == dto.OwnerId) ||
                    (dto.OwnerType == "asset" && a.AssetId == dto.OwnerId) ||
                    (dto.OwnerType == "activity" && a.MaintenanceActivityId == dto.OwnerId) ||
                    (dto.OwnerType == "attribute" && a.ActivityReportAttributeId == dto.OwnerId)
                )).ToListAsync();

            var incomingIds = dto.Items.Select(i => i.Id).ToList();

            foreach (var assignment in existingAssignments)
            {
                if (!incomingIds.Contains(assignment.MaintenanceChecklistId))
                {
                    _assignmentRepo.Remove(assignment);
                }
                else
                {
                    // آپدیت ترتیب
                    var item = dto.Items.First(i => i.Id == assignment.MaintenanceChecklistId);
                    assignment.SortOrder = item.SortOrder;
                    _assignmentRepo.Update(assignment);
                }
            }

            // ۲. افزودن انتساب‌های جدید
            var existingItemIds = existingAssignments.Select(a => a.MaintenanceChecklistId).ToList();

            foreach (var item in dto.Items)
            {
                // ⭐ بررسی اینکه آیا آیتم از کتابخانه انتخاب شده (Id دارد) یا خیر
                if (!item.Id.HasValue || item.Id.Value <= 0)
                {
                    // اگر Id ندارد (یعنی سوال جدیدی است که در کتابخانه ثبت نشده)، 
                    // در این مرحله از آن صرف‌نظر می‌کنیم چون باید ابتدا در کتابخانه ثبت شود.
                    // (در فرانت‌اند ما سوالات را از طریق دیالوگ کتابخانه ثبت می‌کنیم که Id می‌گیرند)
                    continue;
                }
                if (!existingItemIds.Contains(item.Id!.Value))
                {
                    var newAssignment = new MaintenanceChecklistAssignmentEntity
                    {
                        MaintenanceChecklistId = item.Id.Value,
                        IsActive = true,
                        SortOrder = item.SortOrder
                    };

                    if (dto.OwnerType == "category") newAssignment.CatalogCategoryId = dto.OwnerId;
                    else if (dto.OwnerType == "catalog") newAssignment.CatalogId = dto.OwnerId;
                    else if (dto.OwnerType == "asset") newAssignment.AssetId = dto.OwnerId;
                    else if (dto.OwnerType == "activity") newAssignment.MaintenanceActivityId = dto.OwnerId;
                    else if (dto.OwnerType == "attribute") newAssignment.ActivityReportAttributeId = dto.OwnerId;

                    await _assignmentRepo.AddAsync(newAssignment);
                }
            }

            await _assignmentRepo.SaveChangesAsync();
        }

    }
}