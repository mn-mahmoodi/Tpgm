using Application.DTOs.Common;

namespace Application.Interfaces.Common
{
    public interface IAttachmentInheritanceService
    {
        Task SyncCatalogAttachmentsToAssetAsync(int catalogId, int assetId);
        Task<List<AttachmentDto>> GetAssetAttachmentsAsync(int assetId);
        Task ToggleOverrideAsync(int attachmentId);
    }
}
