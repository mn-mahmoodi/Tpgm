using Application.DTOs;
using Core.Entities;
using Core.Interfaces;

namespace Application.Interfaces.OperationReport
{
    public interface IOperationReportItemService : IService<OperationReportItemEntity, OperationReportItemDto, int>
    {
        Task<IEnumerable<OperationReportItemDto>> GetByReportAsync(int operationReportId);
        Task<IEnumerable<OperationReportItemDto>> GetByUnitAsync(int unitNumber);
    }
}
