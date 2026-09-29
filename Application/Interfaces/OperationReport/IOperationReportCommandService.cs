using Application.DTOs;
using Application.DTOs.Asset;
using Application.DTOs.OperationReport;
using Core.Entities;
using Core.Entities.OperationReport;
using Core.Interfaces;

namespace Application.Interfaces.OperationReport
{
    public interface IOperationReportCommandService : IWriteService<OperationReportEntity, CreateOperationReportDto, UpdateOperationReportDto, OperationReportDto, int>
    {
        Task<OperationReportDto> ApproveAsync(int id, int approvedById, OperationReportApproveDto approveDto);
        Task<OperationReportDto> CreateWithItemsAsync(CreateOperationReportDto dto);
        Task<OperationReportDto> UpdateWithItemsAsync(int id, UpdateOperationReportDto dto);
    }
}
