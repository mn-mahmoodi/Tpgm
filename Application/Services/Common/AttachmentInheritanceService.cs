using Application.DTOs.Common;
using Application.Interfaces.Common;
using AutoMapper;
using Core.Entities;
using Core.Enums;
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
                .Where(a => a.ReferenceType == Core.Enums.ReferenceType.Catalogs && a.ReferenceId == catalogId && !a.IsDeleted)
                .ToListAsync();

            var existingAssetAttachments = await _attachmentRepository.Query()
                .AsNoTracking()
                .Where(a => a.ReferenceType == ReferenceType.Assets && a.ReferenceId == assetId && !a.IsDeleted)
                .ToListAsync();

            foreach (var catalogAtt in catalogAttachments)
            {
                var alreadyInherited = existingAssetAttachments.Any(ea => ea.SourceAttachmentId == catalogAtt.Id && !ea.IsOverridden);
                if (alreadyInherited) continue;

                var inherited = new AttachmentEntity
                {
                    ReferenceType = ReferenceType.Assets,
                    ReferenceId = assetId,
                    AttachmentType = catalogAtt.AttachmentType,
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
                .Where(a => a.ReferenceType == ReferenceType.Assets && a.ReferenceId == assetId && !a.IsDeleted)
                .OrderBy(a => a.AttachmentType)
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
