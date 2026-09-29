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

                // AttributeValues این آیتم
                foreach (var avDto in itemDto.AttributeValues)
                {
                    var av = _mapper.Map<OperationReportAttributeValueEntity>(avDto);
                    av.OperationReportId = entity.Id;
                    av.OperationReportItemId = item.Id;
                    await _attributeValueRepository.AddAsync(av);
                }

                // ActivityResults این آیتم
                foreach (var arDto in itemDto.ActivityResults)
                {
                    var ar = await BuildActivityResultAsync(arDto, entity.Id, item.Id);
                    item.ActivityResults.Add(ar);
                    await _activityResultRepository.AddAsync(ar);
                }

                // AssetStatuses این آیتم
                foreach (var asDto in itemDto.AssetStatuses)
                {
                    var assetStatus = await BuildAssetStatusAsync(asDto, entity.Id, item.Id);
                    await _assetStatusRepository.AddAsync(assetStatus);
                }
            }

            // ===== مقادیر و نتایج سطح گزارش =====
            foreach (var avDto in dto.AttributeValues)
            {
                var av = _mapper.Map<OperationReportAttributeValueEntity>(avDto);
                av.OperationReportId = entity.Id;
                av.OperationReportItemId = null;
                await _attributeValueRepository.AddAsync(av);
            }

            foreach (var arDto in dto.ActivityResults)
            {
                var ar = await BuildActivityResultAsync(arDto, entity.Id, null);
                entity.ActivityResults.Add(ar);
                await _activityResultRepository.AddAsync(ar);
            }

            foreach (var asDto in dto.AssetStatuses)
            {
                var assetStatus = await BuildAssetStatusAsync(asDto, entity.Id, null);
                await _assetStatusRepository.AddAsync(assetStatus);
            }

            await _repository.SaveChangesAsync();
            return _mapper.Map<OperationReportDto>(await LoadFullReportAsync(entity.Id));
        }

        private async Task<MaintenanceActivityResultEntity> BuildActivityResultAsync(
            CreateMaintenanceActivityResultDto dto, int reportId, int? itemId)
        {
            var result = _mapper.Map<MaintenanceActivityResultEntity>(dto);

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
            CreateAssetStatusDto dto, int reportId, int? itemId)
        {
            // خواندن وضعیت قبلی
            var asset = await _assetRepository.GetByIdAsync(dto.AssetId);
            var previousStatusId = asset?.StatusId;

            var assetStatus = new AssetStatusEntity
            {
                AssetId = dto.AssetId,
                StatusId = dto.StatusId,
                PreviousStatusId = previousStatusId,
                ChangeSourceTypeId = dto.ChangeSourceTypeId,
                SourceId = dto.SourceId,
                OperationReportId = reportId,
                OperationReportItemId = itemId,
                AttributeId = dto.AttributeId,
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

            // افزودن مجدد آیتم‌ها + فرزندان (مشابه Create)
            foreach (var itemDto in dto.ReportItems)
            {
                var newItem = _mapper.Map<OperationReportItemEntity>(itemDto);
                newItem.OperationReportId = existing.Id;
                newItem.Id = 0;
                await _itemRepository.AddAsync(newItem);
                await _itemRepository.SaveChangesAsync();

                // AttributeValues این آیتم
                foreach (var avDto in itemDto.AttributeValues)
                {
                    var av = _mapper.Map<OperationReportAttributeValueEntity>(avDto);
                    av.OperationReportId = existing.Id;
                    av.OperationReportItemId = newItem.Id;
                    await _attributeValueRepository.AddAsync(av);
                }

                // ActivityResults این آیتم
                foreach (var arDto in itemDto.ActivityResults)
                {
                    var ar = await BuildActivityResultAsync(arDto, existing.Id, newItem.Id);
                    newItem.ActivityResults.Add(ar);
                    await _activityResultRepository.AddAsync(ar);
                }

                // AssetStatuses این آیتم
                foreach (var asDto in itemDto.AssetStatuses)
                {
                    var assetStatus = await BuildAssetStatusAsync(asDto, existing.Id, newItem.Id);
                    await _assetStatusRepository.AddAsync(assetStatus);
                }
            }

            // ===== مقادیر و نتایج سطح گزارش =====
            foreach (var avDto in dto.AttributeValues)
            {
                var av = _mapper.Map<OperationReportAttributeValueEntity>(avDto);
                av.OperationReportId = existing.Id;
                av.OperationReportItemId = null;
                await _attributeValueRepository.AddAsync(av);
            }

            foreach (var arDto in dto.ActivityResults)
            {
                var ar = await BuildActivityResultAsync(arDto, existing.Id, null);
                existing.ActivityResults.Add(ar);
                await _activityResultRepository.AddAsync(ar);
            }

            foreach (var asDto in dto.AssetStatuses)
            {
                var assetStatus = await BuildAssetStatusAsync(asDto, existing.Id, null);
                await _assetStatusRepository.AddAsync(assetStatus);
            }

            await _repository.SaveChangesAsync();
            return _mapper.Map<OperationReportDto>(await LoadFullReportAsync(id));
        }

        private async Task<OperationReportEntity?> LoadFullReportAsync(int id)
        {
            return await _repository.Query()
                .Include(r => r.ReportType)
                .Include(r => r.Department)
                .Include(r => r.Shift)
                .Include(r => r.ShiftType)
                .Include(r => r.ShiftEngineer)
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
                .Include(r => r.AssetStatuses.Where(s => s.OperationReportItemId == null)).ThenInclude(s => s.Asset)
                // آیتم‌ها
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
        }
    }
}
