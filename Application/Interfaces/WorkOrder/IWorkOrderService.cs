using Application.DTOs.Maintenance;
using Application.DTOs.WorkOrder;

namespace Application.Interfaces.WorkOrder
{
    public interface IWorkOrderService
    {
        Task<WorkOrderDto?> GetByIdAsync(int id);
        Task<List<MaintenancePartUsageDto>> GetPartUsagesAsync(int workOrderId);
        Task<List<MaintenancePersonnelUsageDto>> GetPersonnelUsagesAsync(int workOrderId);
        Task<MaintenancePartUsageDto> AddPartToWorkOrderAsync(int workOrderId, CreateMaintenancePartUsageDto dto);
        Task<MaintenancePersonnelUsageDto> AddPersonnelToWorkOrderAsync(int workOrderId, CreateMaintenancePersonnelUsageDto dto);
        Task<WorkOrderDto> CompleteWorkOrderAsync(int workOrderId);
    }
}
