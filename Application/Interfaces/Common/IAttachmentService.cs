using Application.DTOs.Common;
using Application.DTOs.Warehouse;
using Core.Entities;
using Core.Enums;
using Core.Interfaces;
using Core.Specifications;

namespace Application.Interfaces.Common
{
    public interface IAttachmentService : IService<AttachmentEntity, AttachmentDto, AttachmentDto, int>
    {
        Task<List<AttachmentDto>> AddAttachmentsAsync(ReferenceType referenceType, int referenceId, List<AttachmentDto> attachmentDtos);
        Task<IEnumerable<AttachmentDto>> GetAttachmentsAsync(ReferenceType referenceType, int referenceId);
        Task DeleteAttachmentAsync(int attachmentId);
        Task SetPrimaryAttachmentAsync(ReferenceType referenceType, int referenceId, int attachmentId);
    }
}