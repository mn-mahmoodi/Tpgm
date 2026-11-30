using Application.DTOs.Common;
using Application.DTOs.Warehouse;
using Application.Interfaces.Common;
using Application.Interfaces.Warehouse;
using AutoMapper;
using Core.Entities;
using Core.Enums;
using Core.Interfaces;
using Core.Specifications;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Application.Services.Common
{
    public class AttachmentService : BaseService<AttachmentEntity, AttachmentDto, AttachmentDto, int>, IAttachmentService
    {
        private readonly IRepository<AttachmentEntity, int> _attachmentRepository;

        public AttachmentService(
            IRepository<AttachmentEntity, int> attachmentRepository,
            IMapper mapper,
            ILogger<AttachmentService> logger)
            : base(attachmentRepository, mapper, logger)
        {
            _attachmentRepository = attachmentRepository;
        }

        // ===== ATTACHMENT MANAGEMENT =====

        public async Task<List<AttachmentDto>> AddAttachmentsAsync(ReferenceType referenceType, int referenceId, List<AttachmentDto> attachmentDtos)
        {
            var attachmentEntities = new List<AttachmentEntity>();

            foreach (var attachmentDto in attachmentDtos)
            {
                var attachmentEntity = _mapper.Map<AttachmentEntity>(attachmentDto);
                attachmentEntity.ReferenceType = referenceType;
                attachmentEntity.ReferenceId = referenceId;

                await _attachmentRepository.AddAsync(attachmentEntity);
                attachmentEntities.Add(attachmentEntity);
            }

            // ⭐ ابتدا ذخیره می‌کنیم تا Idها در دیتابیس تولید شوند
            await _attachmentRepository.SaveChangesAsync();

            // ⭐ حالا انتیتی‌هایی که Id گرفته‌اند را مپ می‌کنیم
            var createdAttachments = _mapper.Map<List<AttachmentDto>>(attachmentEntities);

            return createdAttachments;
        }

        public async Task<IEnumerable<AttachmentDto>> GetAttachmentsAsync(ReferenceType referenceType, int referenceId)
        {
            var attachments = await _attachmentRepository.Query()
                .AsNoTracking()
                .Where(a => a.ReferenceType == referenceType && a.ReferenceId == referenceId)
                .OrderBy(a => a.AttachmentType)
                .ThenByDescending(a => a.IsPrimary)
                .ThenBy(a => a.SortOrder)
                .ToListAsync();

            return _mapper.Map<IEnumerable<AttachmentDto>>(attachments);
        }

        public async Task DeleteAttachmentAsync(int attachmentId)
        {
            var attachment = await _attachmentRepository.Query()
                .FirstOrDefaultAsync(a => a.Id == attachmentId);

            if (attachment == null)
            {
                throw new KeyNotFoundException($"Attachment with ID {attachmentId} not found");
            }

            // TODO: Delete physical file from disk
            // var filePath = Path.Combine(_environment.WebRootPath, attachment.FileUrl.TrimStart('/'));
            // if (File.Exists(filePath)) File.Delete(filePath);

            _attachmentRepository.Remove(attachment);
            await _attachmentRepository.SaveChangesAsync();
        }

        public async Task SetPrimaryAttachmentAsync(ReferenceType referenceType, int referenceId, int attachmentId)
        {
            // Get the attachment to set as primary (without tracking CatalogItem navigation)
            var targetAttachment = await _attachmentRepository.Query()
                .FirstOrDefaultAsync(a => a.Id == attachmentId);

            if (targetAttachment == null || targetAttachment.ReferenceType != referenceType)
            {
                throw new KeyNotFoundException($"Attachment with ID {attachmentId} not found for reference type {referenceType}");
            }

            // Unset all other primary attachments of the same type for this item
            var existingPrimaryAttachments = await _attachmentRepository.Query()
                .Where(a => a.ReferenceType == referenceType && a.ReferenceId == referenceId
                    && a.AttachmentType == targetAttachment.AttachmentType
                    && a.IsPrimary
                    && a.Id != attachmentId)
                .ToListAsync();

            foreach (var att in existingPrimaryAttachments)
            {
                att.IsPrimary = false;
                _attachmentRepository.Update(att);
            }

            // Set the target attachment as primary
            targetAttachment.IsPrimary = true;
            _attachmentRepository.Update(targetAttachment);

            await _attachmentRepository.SaveChangesAsync();
        }

    }
}

