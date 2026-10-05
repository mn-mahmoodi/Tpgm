using Application.DTOs;
using Application.DTOs.OperationReport;
using Core.Entities;
using Core.Entities.OperationReport;
using Core.Interfaces;

namespace Application.Interfaces.OperationReport
{
    public interface IOperationReportQueryService : IReadService<OperationReportEntity, OperationReportListDto, OperationReportDto, int>
    {
        Task<IEnumerable<OperationReportDto>> GetByDateRangeAsync(DateTime from, DateTime to);
        Task<IEnumerable<OperationReportDto>> GetByShiftEngineerAsync(int shiftEngineerId);
        Task<IEnumerable<OperationReportDto>> GetPendingApprovalAsync();
        Task<string?> GetPreviousNextShiftRemarksAsync(int currentId);
        Task<bool> ExistsAsync(int shiftTypeId, DateTime reportDate);
        Task<Dictionary<int, AssetCurrentStatusDto>> GetCurrentAssetStatusesAsync(List<int> assetIds);
        Task<Dictionary<int, LastActivityResultDto>> GetLastActivityResultsAsync(List<int> attributeIds);
        Task<Dictionary<int, AssetLastStatusChangeDto>> GetAssetLastStatusChangesAsync(List<int> assetIds);
        Task<List<AssetLastStatusChangeDto>> GetAssetStatusHistoryAsync(int assetId, int take);
        Task<List<ActivityHistoryDto>> GetActivityHistoryAsync(int attributeId, int take);
    }
}
