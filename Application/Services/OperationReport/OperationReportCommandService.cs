using Application.DTOs;
using Application.DTOs.Asset;
using Application.DTOs.Maintenance;
using Application.DTOs.OperationReport;
using Application.Interfaces.Common;
using Application.Interfaces.OperationReport;
using AutoMapper;
using Core.Entities;
using Core.Entities.OperationReport;
using Core.Exceptions;
using Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Application.Services.OperationReport
{
    public class OperationReportCommandService : BaseWriteService<OperationReportEntity, CreateOperationReportDto, UpdateOperationReportDto, OperationReportDto, int>, IOperationReportCommandService
    {
        private readonly IRepository<OperationReportItemEntity, int> _itemRepository;
        private readonly IRepository<OperationReportAttributeValueEntity, int> _attributeValueRepository;
        private readonly IRepository<OperationReportAttributeEntity, int> _attributeRepository;
        private readonly IRepository<MaintenanceActivityResultEntity, int> _activityResultRepository;
        private readonly IRepository<MaintenancePartUsageEntity, int> _partUsageRepository;
        private readonly IRepository<MaintenancePersonnelUsageEntity, int> _personnelUsageRepository;
        private readonly IRepository<AssetStatusEntity, int> _assetStatusRepository;
        private readonly IRepository<AssetEntity, int> _assetRepository;
        private readonly IRepository<AttachmentEntity, int> _attachmentRepository;
        private readonly ICurrentUserService _currentUser;

        public OperationReportCommandService(
            IRepository<OperationReportEntity, int> repository,
            IRepository<OperationReportItemEntity, int> itemRepository,
            IRepository<OperationReportAttributeValueEntity, int> attributeValueRepository,
            IRepository<OperationReportAttributeEntity, int> attributeRepository,
            IRepository<MaintenanceActivityResultEntity, int> activityResultRepository,
            IRepository<MaintenancePartUsageEntity, int> partUsageRepository,
            IRepository<MaintenancePersonnelUsageEntity, int> personnelUsageRepository,
            IRepository<AssetStatusEntity, int> assetStatusRepository,
            IRepository<AssetEntity, int> assetRepository,
            IRepository<AttachmentEntity, int> attachmentRepository,
            ICurrentUserService currentUser,
            IMapper mapper,
            ILogger<OperationReportCommandService> logger)
            : base(repository, mapper, logger)
        {
            _itemRepository = itemRepository;
            _attributeValueRepository = attributeValueRepository;
            _attributeRepository = attributeRepository;
            _activityResultRepository = activityResultRepository;
            _partUsageRepository = partUsageRepository;
            _personnelUsageRepository = personnelUsageRepository;
            _assetStatusRepository = assetStatusRepository;
            _assetRepository = assetRepository;
            _attachmentRepository = attachmentRepository;
            _currentUser = currentUser;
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

        public override async Task DeleteAsync(int id)
        {
            var entity = await _repository.QueryWithDeleted()
                .Include(r => r.ReportItems).ThenInclude(i => i.AttributeValues)
                .Include(r => r.ReportItems).ThenInclude(i => i.ActivityResults)
                .Include(r => r.ReportItems).ThenInclude(i => i.AssetStatuses)
                .Include(r => r.AttributeValues)
                .Include(r => r.ActivityResults)
                .Include(r => r.AssetStatuses)
                .Include(r => r.Attachments)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (entity == null)
                throw new NotFoundException($"OperationReport with id {id} not found");

            foreach (var item in entity.ReportItems.ToList())
            {
                foreach (var value in item.AttributeValues.ToList())
                    _attributeValueRepository.Remove(value);
                foreach (var result in item.ActivityResults.ToList())
                    _activityResultRepository.Remove(result);
                foreach (var status in item.AssetStatuses.ToList())
                    _assetStatusRepository.Remove(status);
                _itemRepository.Remove(item);
            }

            foreach (var value in entity.AttributeValues.ToList())
                _attributeValueRepository.Remove(value);
            foreach (var result in entity.ActivityResults.ToList())
                _activityResultRepository.Remove(result);
            foreach (var status in entity.AssetStatuses.ToList())
                _assetStatusRepository.Remove(status);
            foreach (var attachment in entity.Attachments.ToList())
                _attachmentRepository.Remove(attachment);

            _repository.Remove(entity);
            await _repository.SaveChangesAsync();
        }

        public async Task<OperationReportDto> CreateWithItemsAsync(CreateOperationReportDto dto)
        {
            var entity = _mapper.Map<OperationReportEntity>(dto);
            await _repository.AddAsync(entity);
            await _repository.SaveChangesAsync();

            // ===== آیتم‌ها =====
            foreach (var itemDto in dto.ReportItems)
            {
                var item = _mapper.Map<OperationReportItemEntity>(itemDto);
                item.OperationReportId = entity.Id;
                await _itemRepository.AddAsync(item);
                await _itemRepository.SaveChangesAsync();

                // حلقه یکپارچه مقادیر این آیتم (مقدار + assetStatus/activityResult بر اساس RequirementTypeId)
                await SaveAttributeValuesAsync(entity.Id, item.Id, itemDto.AttributeValues, entity, item);
            }

            // ===== مقادیر سطح گزارش (OperationReportItemId = null) =====
            await SaveAttributeValuesAsync(entity.Id, null, dto.AttributeValues, entity, null);

            await _repository.SaveChangesAsync();
            return _mapper.Map<OperationReportDto>(await LoadFullReportAsync(entity.Id));
        }

        /// <summary>
        /// ذخیره یکپارچه مقادیر Attribute (سطح گزارش یا سطح آیتم):
        /// هر مقدار همیشه در OperationReportAttributeValueEntity ذخیره می‌شود و
        /// بسته به RequirementTypeId تعریف، در صورت وجود:
        /// - 7013 (وضعیت تجهیز) + AssetStatus → AssetStatusEntity
        /// - 7012/7014 (فعالیت/بازدید) + ActivityResult.IsPerformed → MaintenanceActivityResultEntity
        /// </summary>
        private async Task SaveAttributeValuesAsync(
            int reportId,
            int? itemId,
            List<CreateOperationReportAttributeValueDto> attributeValues,
            OperationReportEntity report,
            OperationReportItemEntity? item)
        {
            if (attributeValues == null || attributeValues.Count == 0)
                return;

            // prefetch تعریف Attributeها (کارایی — یک کوئری به‌جای N)
            var attributeIds = attributeValues.Select(av => av.AttributeId).Distinct().ToList();
            var attributes = await _attributeRepository.Query()
                .Where(a => attributeIds.Contains(a.Id))
                .ToDictionaryAsync(a => a.Id);

            foreach (var avDto in attributeValues)
            {
                // ۱) همیشه: ذخیره مقدار
                var av = _mapper.Map<OperationReportAttributeValueEntity>(avDto);
                av.OperationReportId = reportId;
                av.OperationReportItemId = itemId;
                await _attributeValueRepository.AddAsync(av);

                var attribute = attributes[avDto.AttributeId];

                // ۲) وضعیت تجهیز (7013) + AssetStatus
                if (attribute.RequirementTypeId == 7013 && avDto.AssetStatus != null)
                {
                    var assetStatus = await BuildAssetStatusAsync(avDto.AssetStatus, reportId, itemId, avDto.AttributeId);
                    await _assetStatusRepository.AddAsync(assetStatus);
                }

                // ۳) فعالیت (7012) یا بازدید (7014) + ActivityResult انجام‌شده
                if ((attribute.RequirementTypeId == 7012 || attribute.RequirementTypeId == 7014)
                    && avDto.ActivityResult != null
                    && avDto.ActivityResult.IsPerformed == true)
                {
                    var ar = await BuildActivityResultAsync(avDto.ActivityResult, reportId, itemId, avDto.AttributeId);
                    if (item != null)
                        item.ActivityResults.Add(ar);
                    else
                        report.ActivityResults.Add(ar);
                    await _activityResultRepository.AddAsync(ar);
                }
            }
        }

        private async Task<MaintenanceActivityResultEntity> BuildActivityResultAsync(
            CreateMaintenanceActivityResultDto dto, int reportId, int? itemId, int attributeId)
        {
            var result = _mapper.Map<MaintenanceActivityResultEntity>(dto);

            // گام ۴: ارجاع به Attribute تعریف‌شده در گزارش
            result.AttributeId = attributeId;

            if (result.PerformedById == null)
                result.PerformedById = _currentUser.UserId;

            // Parts
            foreach (var partDto in dto.PartUsages)
            {
                var part = _mapper.Map<MaintenancePartUsageEntity>(partDto);
                part.WorkOrderId = null;
                result.PartUsages.Add(part);
            }

            // Personnel
            foreach (var pDto in dto.PersonnelUsages)
            {
                var personnel = _mapper.Map<MaintenancePersonnelUsageEntity>(pDto);
                personnel.WorkOrderId = null;
                result.PersonnelUsages.Add(personnel);
            }

            return result;
        }

        private async Task<AssetStatusEntity> BuildAssetStatusAsync(
            CreateAssetStatusDto dto, int reportId, int? itemId, int attributeId)
        {
            // خواندن وضعیت قبلی
            var asset = await _assetRepository.GetByIdAsync(dto.AssetId);
            var previousStatusId = asset?.StatusId;

            var assetStatus = new AssetStatusEntity
            {
                AssetId = dto.AssetId,
                StatusId = dto.StatusId,
                PreviousStatusId = previousStatusId,
                // Forced fix (اعلام‌شده): فرانت changeSourceTypeId نمی‌فرستد؛ صفر با FK SystemEnum (7301) تداخل دارد
                // 7311 = OperationReport (فرزند AssetStatusChangeSource)
                ChangeSourceTypeId = dto.ChangeSourceTypeId != 0 ? dto.ChangeSourceTypeId : 7311,
                SourceId = dto.SourceId,
                OperationReportId = reportId,
                OperationReportItemId = itemId,
                // گام ۵: ارجاع به Attribute تعریف‌شده در گزارش
                AttributeId = attributeId,
                Remarks = dto.Remarks,
                ChangedAt = DateTime.UtcNow,
                ChangedById = _currentUser.UserId
            };

            // به‌روزرسانی وضعیت جاری دارایی
            if (asset != null)
            {
                asset.StatusId = dto.StatusId;
                _assetRepository.Update(asset);
            }

            return assetStatus;
        }

        public async Task<OperationReportDto> UpdateWithItemsAsync(int id, UpdateOperationReportDto dto)
        {
            var existing = await LoadFullReportAsync(id);
            if (existing == null)
                throw new NotFoundException($"OperationReport with id {id} not found.");

            // حذف مقادیر و نتایج قدیمی
            foreach (var v in existing.AttributeValues.ToList())
                _attributeValueRepository.Remove(v);
            foreach (var r in existing.ActivityResults.ToList())
                _activityResultRepository.Remove(r);
            foreach (var s in existing.AssetStatuses.ToList())
                _assetStatusRepository.Remove(s);

            // حذف آیتم‌ها (به همراه فرزندانشان)
            foreach (var item in existing.ReportItems.ToList())
            {
                foreach (var v in item.AttributeValues.ToList())
                    _attributeValueRepository.Remove(v);
                foreach (var r in item.ActivityResults.ToList())
                    _activityResultRepository.Remove(r);
                foreach (var s in item.AssetStatuses.ToList())
                    _assetStatusRepository.Remove(s);
                _itemRepository.Remove(item);
            }

            await _repository.SaveChangesAsync();

            // به‌روزرسانی فیلدهای اصلی
            _mapper.Map(dto, existing);
            _repository.Update(existing);
            await _repository.SaveChangesAsync();

            // افزودن مجدد آیتم‌ها + فرزندان (مشابه Create — حلقه یکپارچه)
            foreach (var itemDto in dto.ReportItems)
            {
                var newItem = _mapper.Map<OperationReportItemEntity>(itemDto);
                newItem.OperationReportId = existing.Id;
                newItem.Id = 0;
                await _itemRepository.AddAsync(newItem);
                await _itemRepository.SaveChangesAsync();

                // حلقه یکپارچه مقادیر این آیتم (مقدار + assetStatus/activityResult بر اساس RequirementTypeId)
                await SaveAttributeValuesAsync(existing.Id, newItem.Id, itemDto.AttributeValues, existing, newItem);
            }

            // ===== مقادیر سطح گزارش (OperationReportItemId = null) =====
            await SaveAttributeValuesAsync(existing.Id, null, dto.AttributeValues, existing, null);

            await _repository.SaveChangesAsync();
            return _mapper.Map<OperationReportDto>(await LoadFullReportAsync(id));
        }

        private async Task<OperationReportEntity?> LoadFullReportAsync(int id)
        {
            // AsSplitQuery: جلوگیری از انفجار کارتزین — مشابه GetByIdAsync در QueryService
            return await _repository.Query()
                .AsSplitQuery()
                .Include(r => r.ReportType)
                .Include(r => r.Department)
                .Include(r => r.Shift)
                .Include(r => r.ShiftType)
                .Include(r => r.ShiftEngineer)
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
                .Include(r => r.AssetStatuses.Where(s => s.OperationReportItemId == null)).ThenInclude(s => s.Asset)
                // آیتم‌ها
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
        }
    }
}
