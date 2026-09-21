using Application.DTOs.Common;
using Application.Interfaces.Common;
using AutoMapper;
using Core.Entities;
using Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Application.Services.Common
{
    public class AttachmentInheritanceService : IAttachmentInheritanceService
    {
        private readonly IRepository<AttachmentEntity, int> _attachmentRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<AttachmentInheritanceService> _logger;

        public AttachmentInheritanceService(
            IRepository<AttachmentEntity, int> attachmentRepository,
            IMapper mapper,
            ILogger<AttachmentInheritanceService> logger)
        {
            _attachmentRepository = attachmentRepository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task SyncCatalogAttachmentsToAssetAsync(int catalogId, int assetId)
        {
            var catalogAttachments = await _attachmentRepository.Query()
                .AsNoTracking()
                .Where(a => a.ReferenceTypeId == 1670 && a.ReferenceId == catalogId && !a.IsDeleted)
                .ToListAsync();

            var existingAssetAttachments = await _attachmentRepository.Query()
                .AsNoTracking()
                .Where(a => a.ReferenceTypeId == 1671 && a.ReferenceId == assetId && !a.IsDeleted)
                .ToListAsync();

            foreach (var catalogAtt in catalogAttachments)
            {
                var alreadyInherited = existingAssetAttachments.Any(ea => ea.SourceAttachmentId == catalogAtt.Id && !ea.IsOverridden);
                if (alreadyInherited) continue;

                var inherited = new AttachmentEntity
                {
                    ReferenceTypeId = 1671,
                    ReferenceId = assetId,
                    AttachmentTypeId = catalogAtt.AttachmentTypeId,
                    FileUrl = catalogAtt.FileUrl,
                    ThumbnailUrl = catalogAtt.ThumbnailUrl,
                    FileName = catalogAtt.FileName,
                    MimeType = catalogAtt.MimeType,
                    FileSize = catalogAtt.FileSize,
                    DurationSeconds = catalogAtt.DurationSeconds,
                    Width = catalogAtt.Width,
                    Height = catalogAtt.Height,
                    SortOrder = catalogAtt.SortOrder,
                    IsPrimary = catalogAtt.IsPrimary,
                    Title = catalogAtt.Title,
                    AltText = catalogAtt.AltText,
                    Description = catalogAtt.Description,
                    Tags = catalogAtt.Tags,
                    SourceAttachmentId = catalogAtt.Id,
                    OwnerType = 1,
                    IsInherited = true,
                    IsOverridden = false
                };

                await _attachmentRepository.AddAsync(inherited);
            }

            await _attachmentRepository.SaveChangesAsync();
        }

        public async Task<List<AttachmentDto>> GetAssetAttachmentsAsync(int assetId)
        {
            var attachments = await _attachmentRepository.Query()
                .AsNoTracking()
                .Where(a => a.ReferenceTypeId == 1671 && a.ReferenceId == assetId && !a.IsDeleted)
                .OrderBy(a => a.AttachmentTypeId)
                .ThenByDescending(a => a.IsPrimary)
                .ThenBy(a => a.SortOrder)
                .ToListAsync();

            return _mapper.Map<List<AttachmentDto>>(attachments);
        }

        public async Task ToggleOverrideAsync(int attachmentId)
        {
            var attachment = await _attachmentRepository.Query()
                .FirstOrDefaultAsync(a => a.Id == attachmentId);

            if (attachment == null)
                throw new KeyNotFoundException($"Attachment {attachmentId} not found");

            attachment.IsOverridden = !attachment.IsOverridden;
            _attachmentRepository.Update(attachment);
            await _attachmentRepository.SaveChangesAsync();
        }
    }
}
