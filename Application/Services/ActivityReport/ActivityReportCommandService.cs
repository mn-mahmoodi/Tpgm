using Application.DTOs;
using Application.DTOs.ActivityReport;
using Application.DTOs.Asset;
using Application.DTOs.Maintenance;
using Application.Interfaces.ActivityReport;
using Application.Interfaces.Common;
using AutoMapper;
using Core.Entities;
using Core.Entities.ActivityReport;
using Core.Entities.Asset;
using Core.Enums;
using Core.Exceptions;
using Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Application.Services.ActivityReport
{
    public class ActivityReportCommandService : BaseWriteService<ActivityReportEntity, ActivityReportCreateDto, ActivityReportCreateDto, ActivityReportDto, int>, IActivityReportCommandService
    {
        private readonly IRepository<ActivityReportAttributeValueEntity, int> _attributeValueRepository;
        private readonly IRepository<ActivityReportAttributeEntity, int> _attributeRepository;
        private readonly IRepository<ActivityReportAttributeAssignmentEntity, int> _assignmentRepository;
        private readonly IRepository<MaintenanceActivityResultEntity, int> _activityResultRepository;
        private readonly IRepository<MaintenancePartUsageEntity, int> _partUsageRepository;
        private readonly IRepository<MaintenancePersonnelUsageEntity, int> _personnelUsageRepository;
        private readonly IRepository<AssetStatusHistoryEntity, int> _assetStatusRepository;
        private readonly IRepository<AssetEntity, int> _assetRepository;
        private readonly IRepository<AttachmentEntity, int> _attachmentRepository;
        private readonly IRepository<MaintenanceChecklistResultEntity, int> _checklistResultRepository;

        public ActivityReportCommandService(
            IRepository<ActivityReportEntity, int> repository,
            IRepository<ActivityReportAttributeValueEntity, int> attributeValueRepository,
            IRepository<ActivityReportAttributeEntity, int> attributeRepository,
            IRepository<ActivityReportAttributeAssignmentEntity, int> assignmentRepository,
            IRepository<MaintenanceActivityResultEntity, int> activityResultRepository,
            IRepository<MaintenancePartUsageEntity, int> partUsageRepository,
            IRepository<MaintenancePersonnelUsageEntity, int> personnelUsageRepository,
            IRepository<AssetStatusHistoryEntity, int> assetStatusRepository,
            IRepository<AssetEntity, int> assetRepository,
            IRepository<AttachmentEntity, int> attachmentRepository,
            IRepository<MaintenanceChecklistResultEntity, int> checklistResultRepository,
            IMapper mapper,
            ILogger<ActivityReportCommandService> logger)
            : base(repository, mapper, logger)
        {
            _attributeValueRepository = attributeValueRepository;
            _attributeRepository = attributeRepository;
            _assignmentRepository = assignmentRepository;
            _activityResultRepository = activityResultRepository;
            _partUsageRepository = partUsageRepository;
            _personnelUsageRepository = personnelUsageRepository;
            _assetStatusRepository = assetStatusRepository;
            _assetRepository = assetRepository;
            _checklistResultRepository = checklistResultRepository;
            _attachmentRepository = attachmentRepository;
        }

        public async Task<ActivityReportDto> ApproveAsync(int id, int approvedById, ActivityReportApproveDto approveDto)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null)
                throw new NotFoundException($"ActivityReport with id {id} not found");

            entity.IsApproved = approveDto.IsApproved;
            entity.ApprovedById = approvedById;
            entity.ApprovedDate = DateTime.UtcNow;
            if (approveDto.Summary != null)
                entity.Summary = approveDto.Summary;

            _repository.Update(entity);
            await _repository.SaveChangesAsync();

            return _mapper.Map<ActivityReportDto>(entity);
        }

        // ==========================================
        // CREATE (ایجاد گزارش جدید + عکس‌برداری)
        // ==========================================
        public async Task<ActivityReportDto> CreateWithItemsAsync(ActivityReportCreateDto dto)
        {
            var entity = _mapper.Map<ActivityReportEntity>(dto);
            await _repository.AddAsync(entity);
            await _repository.SaveChangesAsync();

            // 1. خواندن تمام فیلدهای فعال از Assignments برای این نوع گزارش
            var assignments = await _assignmentRepository.Query()
                .Where(a => a.ReportTypeId == dto.ReportTypeId && a.IsActive)
                .ToListAsync();

            var dtoValues = dto.AttributeValues?.GroupBy(v => v.AttributeId)
                                              .ToDictionary(g => g.Key, g => g.First())
                            ?? new Dictionary<int, ActivityReportAttributeValueCreateDto>();

            // 2. ساخت AttributeValue برای همه فیلدها (حتی آن‌هایی که مقدار ندارند)
            foreach (var assignment in assignments)
            {
                dtoValues.TryGetValue(assignment.AttributeId, out var valDto);

                var av = new ActivityReportAttributeValueEntity
                {
                    ActivityReportId = entity.Id,
                    AttributeId = assignment.AttributeId,

                    // ⭐ Snapshot از تنظیمات Assignment
                    ScopeId = assignment.ScopeId,
                    DisplayOrder = assignment.DisplayOrder,
                    GridCols = assignment.GridCols,
                    GridRows = assignment.GridRows,
                    GridBreakBefore = assignment.GridBreakBefore,
                    GridMobileFullWidth = assignment.GridMobileFullWidth,

                    // مقادیر (در صورت وجود)
                    StringValue = valDto?.StringValue,
                    NumericValue = valDto?.NumericValue,
                    BooleanValue = valDto?.BooleanValue,
                    DateValue = valDto?.DateValue,
                    TimeValue = valDto?.TimeValue,
                    JsonValue = valDto?.JsonValue,
                    Note = valDto?.Note
                };

                await _attributeValueRepository.AddAsync(av);
                await _attributeValueRepository.SaveChangesAsync(); // برای گرفتن ID

                if (valDto != null)
                {
                    await ProcessRelatedEntitiesAsync(av, valDto, entity.Id);
                }
            }

            await _repository.SaveChangesAsync();
            return _mapper.Map<ActivityReportDto>(await LoadFullReportAsync(entity.Id));
        }

        // ==========================================
        // UPDATE (ویرایش - با حفظ immutable fields)
        // ==========================================
        public async Task<ActivityReportDto> UpdateWithItemsAsync(int id, ActivityReportCreateDto dto)
        {
            var existing = await LoadFullReportAsync(id);
            if (existing == null) throw new NotFoundException($"ActivityReport with id {id} not found.");

            if (existing.IsApproved)
                throw new BadRequestException("گزارش تأیید شده قابل ویرایش نیست.");

            // 1. حذف مقادیر و نتایج قدیمی (historyها را حذف نکن - audit data)
            foreach (var v in existing.AttributeValues.ToList())
                _attributeValueRepository.Remove(v);
            foreach (var r in existing.ActivityResults.ToList())
                _activityResultRepository.Remove(r);

            await _repository.SaveChangesAsync();

            // 2. به‌روزرسانی فیلدهای اصلی + حفظ immutable
            var (typeId, orgId) = (existing.ReportTypeId, existing.OwnerOrgUnitId);
            _mapper.Map(dto, existing);
            existing.ReportTypeId = typeId;
            existing.OwnerOrgUnitId = orgId;
            _repository.Update(existing);
            await _repository.SaveChangesAsync();

            // 3. درج مجدد مقادیر (از روی DTO ای که فرانت‌اند فرستاده - شامل Snapshot ها)
            if (dto.AttributeValues != null)
            {
                foreach (var valDto in dto.AttributeValues)
                {
                    var av = new ActivityReportAttributeValueEntity
                    {
                        ActivityReportId = existing.Id,
                        AttributeId = valDto.AttributeId,

                        StringValue = valDto.StringValue,
                        NumericValue = valDto.NumericValue,
                        BooleanValue = valDto.BooleanValue,
                        DateValue = valDto.DateValue,
                        TimeValue = valDto.TimeValue,
                        JsonValue = valDto.JsonValue,
                        Note = valDto.Note
                    };

                    await _attributeValueRepository.AddAsync(av);
                    await _attributeValueRepository.SaveChangesAsync();

                    await ProcessRelatedEntitiesAsync(av, valDto, existing.Id);
                }
            }

            await _repository.SaveChangesAsync();
            return _mapper.Map<ActivityReportDto>(await LoadFullReportAsync(id));
        }

        // ==========================================
        // Helper: ذخیره روابط فرزند (فعالیت، وضعیت، چک‌لیست)
        // ==========================================
        private async Task ProcessRelatedEntitiesAsync(
            ActivityReportAttributeValueEntity av,
            ActivityReportAttributeValueCreateDto valDto,
            int reportId)
        {
            var attribute = await _attributeRepository.GetByIdAsync(av.AttributeId);
            if (attribute == null) return;

            // 1. وضعیت تجهیز
            if (attribute.Type == ActivityReportAttributeType.Asset && valDto.AssetStatus != null)
            {
                var assetStatus = await BuildAssetStatusAsync(valDto.AssetStatus, reportId, av.Id);
                if (assetStatus != null)
                {
                    await _assetStatusRepository.AddAsync(assetStatus);
                    await _assetStatusRepository.SaveChangesAsync();
                }
            }

            // 2. نتیجه فعالیت
            if (attribute.Type == ActivityReportAttributeType.Activity
                && valDto.ActivityResult != null
                && valDto.ActivityResult.IsPerformed == true)
            {
                var ar = await BuildActivityResultAsync(valDto.ActivityResult, reportId, av);
                await _activityResultRepository.AddAsync(ar);
                await _activityResultRepository.SaveChangesAsync();

                await ApplyAssetStatusChangeForResultAsync(ar, valDto.ActivityResult, reportId, av.Id);
            }

            // 3. نتایج چک‌لیست
            if (valDto.ChecklistResults != null && valDto.ChecklistResults.Count > 0)
            {
                foreach (var resultDto in valDto.ChecklistResults)
                {
                    await _checklistResultRepository.AddAsync(new MaintenanceChecklistResultEntity
                    {
                        MaintenanceChecklistId = resultDto.MaintenanceChecklistId,
                        //MaintenanceActivityResultId = null,
                        //ActivityReportAttributeValueId = av.Id,
                        ChangeSourceType = MaintenanceSourceType.ActivityReportAttributeValue,
                        SourceId = av.Id,
                        BooleanValue = resultDto.BooleanValue,
                        NumericValue = resultDto.NumericValue,
                        TextValue = resultDto.TextValue,
                        Note = resultDto.Note
                    });
                }
            }
        }

        // ==========================================
        // Delete
        // ==========================================
        public override async Task DeleteAsync(int id)
        {
            var entity = await _repository.QueryWithDeleted()
                .Include(r => r.AttributeValues).ThenInclude(v => v.ChecklistResults)
                .Include(r => r.ActivityResults)
                .Include(r => r.AssetStatusHistories)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (entity == null) throw new NotFoundException($"ActivityReport with id {id} not found");

            // پاک کردن مقادیر و فرزندان
            foreach (var value in entity.AttributeValues.ToList())
                _attributeValueRepository.Remove(value);
            foreach (var result in entity.ActivityResults.ToList())
                _activityResultRepository.Remove(result);
            foreach (var status in entity.AssetStatusHistories.ToList())
                _assetStatusRepository.Remove(status);

            _repository.Remove(entity);
            await _repository.SaveChangesAsync();

            // حذف attachmentهای polymorphic (از طریق ReferenceType + ReferenceId)
            var attachments = await _attachmentRepository.Query()
                .Where(a => a.ReferenceType == ReferenceType.OperationReports
                            && a.ReferenceId == id)
                .ToListAsync();
            if (attachments.Count > 0)
            {
                foreach (var att in attachments) _attachmentRepository.Remove(att);
                await _attachmentRepository.SaveChangesAsync();
            }
        }

        private async Task<ActivityReportEntity?> LoadFullReportAsync(int id)
        {
            return await _repository.Query()
                .AsSplitQuery()
                .Include(r => r.ReportType)
                .Include(r => r.ApprovedBy)
                .Include(r => r.AttributeValues).ThenInclude(v => v.Attribute)
                .Include(r => r.AttributeValues).ThenInclude(v => v.ChecklistResults)
                .Include(r => r.ActivityResults).ThenInclude(ar => ar.MaintenanceActivity)
                .Include(r => r.ActivityResults).ThenInclude(ar => ar.Asset)
                .Include(r => r.ActivityResults).ThenInclude(ar => ar.PerformedBy)
                .Include(r => r.ActivityResults).ThenInclude(ar => ar.PartUsages).ThenInclude(p => p.Catalog)
                .Include(r => r.ActivityResults).ThenInclude(ar => ar.PersonnelUsages).ThenInclude(p => p.User)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        private async Task ApplyAssetStatusChangeForResultAsync(
            MaintenanceActivityResultEntity result,
            MaintenanceActivityResultCreateDto dto,
            int reportId, int attributeId)
        {
            var targetAssetId = dto.AssetId;
            if (targetAssetId == null)
                return;

            var asset = await _assetRepository.GetByIdAsync(targetAssetId.Value);
            if (asset == null)
                return;

            var previousStatus = asset.Status;
            result.AssetId = targetAssetId.Value;

            if (dto.NewAssetStatus == null)
            {
                _activityResultRepository.Update(result);
                return;
            }

            if (previousStatus == dto.NewAssetStatus.Value)
            {
                // بدون تغییر — history نساز
                _activityResultRepository.Update(result);
                return;
            }

            // بستن ردیف باز قبلی
            var now = DateTime.UtcNow;
            var openRows = await _assetStatusRepository.Query()
                .Where(s => s.AssetId == targetAssetId.Value && s.ToDate == null)
                .ToListAsync();
            foreach (var open in openRows) open.ToDate = now;

            var assetStatus = new AssetStatusHistoryEntity
            {
                AssetId = targetAssetId.Value,
                Status = dto.NewAssetStatus.Value,
                PreviousStatus = previousStatus,
                FromDate = now,
                ChangeSourceType = MaintenanceSourceType.ActivityReportAttributeValue,
                SourceId = reportId,
                //ActivityReportId = reportId,
                Remarks = dto.AssetStatusRemarks
            };
            await _assetStatusRepository.AddAsync(assetStatus);
            await _assetStatusRepository.SaveChangesAsync();

            // ثبت روی result
            result.PreviousStatusValue = previousStatus;
            result.NewStatusValue = dto.NewAssetStatus.Value;
            result.AssetStatusHistoryId = assetStatus.Id;

            asset.Status = dto.NewAssetStatus.Value;
            _assetRepository.Update(asset);
            await _assetRepository.SaveChangesAsync();

            _activityResultRepository.Update(result);
            await _activityResultRepository.SaveChangesAsync();
        }

        private async Task<MaintenanceActivityResultEntity> BuildActivityResultAsync(
            MaintenanceActivityResultCreateDto dto, int reportId, ActivityReportAttributeValueEntity av)
        {
            var result = _mapper.Map<MaintenanceActivityResultEntity>(dto);

            if (result.PerformedById == null)
                result.PerformedById = _currentUser.UserId;

            // اتصال به گزارش
            //result.ActivityReportId = reportId;
            result.SourceType = MaintenanceSourceType.ActivityReportAttributeValue;
            result.SourceId = av.Id;

            // Parts
            foreach (var partDto in dto.PartUsages ?? new())
            {
                var part = _mapper.Map<MaintenancePartUsageEntity>(partDto);
                part.WorkOrderId = null;
                result.PartUsages.Add(part);
            }

            // Personnel
            foreach (var pDto in dto.PersonnelUsages ?? new())
            {
                var personnel = _mapper.Map<MaintenancePersonnelUsageEntity>(pDto);
                personnel.WorkOrderId = null;
                result.PersonnelUsages.Add(personnel);
            }

            return result;
        }

        private async Task<AssetStatusHistoryEntity?> BuildAssetStatusAsync(
            AssetStatusHistoryCreateDto dto, int reportId, int attributeValueId)
        {
            var asset = await _assetRepository.GetByIdAsync(dto.AssetId);
            if (asset == null) return null;

            if (asset.Status == dto.Status) return null; // بدون تغییر

            // بستن ردیف باز قبلی
            var now = DateTime.UtcNow;
            var openRows = await _assetStatusRepository.Query()
                .Where(s => s.AssetId == dto.AssetId && s.ToDate == null)
                .ToListAsync();
            foreach (var open in openRows) open.ToDate = now;

            var assetStatus = new AssetStatusHistoryEntity
            {
                AssetId = dto.AssetId,
                Status = dto.Status,
                PreviousStatus = asset.Status,
                FromDate = now,
                ChangeSourceType = MaintenanceSourceType.ActivityReportAttributeValue,
                SourceId = attributeValueId,
                //ActivityReportId = reportId,
                Remarks = dto.Remarks
            };

            asset.Status = dto.Status;
            _assetRepository.Update(asset);

            return assetStatus;
        }
    }
}