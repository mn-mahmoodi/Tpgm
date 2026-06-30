using Application.DTOs;
using Core.Entities;
using Core.Interfaces;

namespace Application.Interfaces.OperationReport
{
    public interface IEquipmentStatusService : IService<EquipmentStatusEntity, EquipmentStatusDto, int>
    {
        Task<IEnumerable<EquipmentStatusDto>> GetByReportAsync(int operationReportId);
        Task<IEnumerable<EquipmentStatusDto>> GetByAssetAsync(int assetId);
        Task<IEnumerable<EquipmentStatusDto>> GetGlobalStatusesAsync(int operationReportId);
    }
}
