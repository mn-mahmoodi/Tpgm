using Application.DTOs;
using Application.DTOs.ActivityReport;
using Core.Entities;
using Core.Entities.ActivityReport;
using Core.Interfaces;

namespace Application.Interfaces.ActivityReport
{
    public interface IActivityReportQueryService : IReadService<ActivityReportEntity, ActivityReportListDto, ActivityReportDto, int>
    {
        Task<IEnumerable<ActivityReportDto>> GetByDateRangeAsync(DateTime from, DateTime to);
        Task<IEnumerable<ActivityReportDto>> GetByShiftEngineerAsync(int shiftEngineerId);
        Task<IEnumerable<ActivityReportDto>> GetPendingApprovalAsync();
        Task<string?> GetPreviousNextReportRemarksAsync(int currentId);
        Task<bool> ExistsAsync(int shiftTypeId, DateTime reportDate);
        Task<Dictionary<int, AssetCurrentStatusDto>> GetCurrentAssetStatusesAsync(List<int> assetIds);
        Task<Dictionary<int, LastActivityResultDto>> GetLastActivityResultsAsync(List<int> attributeIds);
        Task<Dictionary<int, AssetLastStatusChangeDto>> GetAssetLastStatusChangesAsync(List<int> assetIds);
        Task<List<AssetLastStatusChangeDto>> GetAssetStatusHistoryAsync(int assetId, int take);
        Task<List<ActivityHistoryDto>> GetActivityHistoryAsync(int attributeId, int take);
    }
}
