using Application.DTOs;
using Core.Entities;
using Core.Interfaces;

namespace Application.Interfaces.OperationReport
{
    public interface IOperationVisitService : IService<OperationVisitEntity, OperationVisitDto, OperationVisitDto, int>
    {
        Task<IEnumerable<OperationVisitDto>> GetByReportItemAsync(int operationReportItemId);
    }
}
