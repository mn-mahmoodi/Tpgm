using Application.DTOs;
using Application.DTOs.OperationReport;
using Core.Entities;
using Core.Entities.OperationReport;
using Core.Interfaces;

namespace Application.Interfaces.OperationReport
{
    public interface IOperationReportItemService : IService<OperationReportItemEntity, OperationReportItemDto, OperationReportItemDto, int>
    {
        Task<IEnumerable<OperationReportItemDto>> GetByReportAsync(int operationReportId);
        Task<IEnumerable<OperationReportItemDto>> GetByUnitAsync(int unitNumber);
    }
}
