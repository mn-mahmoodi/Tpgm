using Application.DTOs;
using Application.DTOs.Common;
using Application.DTOs.OperationReport;
using Core.Entities;
using Core.Interfaces;

namespace Application.Interfaces.OperationReport
{
    public interface IEquipmentStatusService : IService<EquipmentStatusEntity, EquipmentStatusDto, EquipmentStatusDto, int>
    {
        Task<IEnumerable<EquipmentStatusDto>> GetByReportAsync(int operationReportId);
        Task<IEnumerable<EquipmentStatusDto>> GetByAssetAsync(int assetId);
        Task<IEnumerable<EquipmentStatusDto>> GetGlobalStatusesAsync(int operationReportId);
        Task<IEnumerable<SystemEnumDto>> GetAllowedStatusesAsync(int assetId);
        Task<IEnumerable<OperationReportAttributeDto>> GetGlobalAssetsAsync();
        Task<IEnumerable<OperationReportAttributeDto>> GetUnitAssetsAsync(int unitNumber);
        Task<IEnumerable<OperationReportAttributeDto>> GetVisitTypeAttributesAsync();
    }
}
