using Core.Entities;
using Core.Enums;

namespace Core.Interfaces
{
    public interface IAttachmentRepository : IRepository<AttachmentEntity, int>
    {
        Task<IEnumerable<AttachmentEntity>> GetByReferenceIdAsync(ReferenceType referenceType, int assignmentId);
    }
}