using Application.DTOs;
using Core.Entities;
using Core.Interfaces;

namespace Application.Interfaces.OperationReport
{
    public interface IOperationReportService : IService<OperationReportEntity, OperationReportDto, OperationReportListDto, int>
    {
        Task<IEnumerable<OperationReportDto>> GetByDateRangeAsync(DateTime from, DateTime to);
        Task<IEnumerable<OperationReportDto>> GetByShiftEngineerAsync(int shiftEngineerId);
        Task<IEnumerable<OperationReportDto>> GetPendingApprovalAsync();
        Task<OperationReportDto> ApproveAsync(int id, int approvedById, OperationReportApproveDto approveDto);
        Task<OperationReportDto> CreateWithItemsAsync(CreateOperationReportDto dto);
        Task<OperationReportDto> UpdateWithItemsAsync(int id, UpdateOperationReportDto dto);
        Task<string?> GetPreviousNextShiftRemarksAsync(int currentId);
    }
}
