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
        Task<List<AttachmentDto>> AddAttachmentsAsync(int referenceType, int referenceId, List<AttachmentDto> attachmentDtos);
        Task<IEnumerable<AttachmentDto>> GetAttachmentsAsync(int referenceType, int referenceId);
        Task DeleteAttachmentAsync(int attachmentId);
        Task SetPrimaryAttachmentAsync(int referenceType, int referenceId, int attachmentId);
    }
}