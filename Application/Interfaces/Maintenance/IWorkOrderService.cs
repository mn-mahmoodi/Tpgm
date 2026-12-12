using Application.DTOs.Maintenance;
using Application.DTOs.WorkOrder;
using Core.Entities;
using Core.Interfaces;

namespace Application.Interfaces.Maintenance
{
    public interface IWorkOrderService
    {
        Task<WorkOrderDto?> GetByIdAsync(int id);
        Task<List<MaintenancePartUsageDto>> GetPartUsagesAsync(int workOrderId);
        Task<List<MaintenancePersonnelUsageDto>> GetPersonnelUsagesAsync(int workOrderId);
        Task<MaintenancePartUsageDto> AddPartToWorkOrderAsync(int workOrderId, MaintenancePartUsageCreateDto dto);
        Task<MaintenancePersonnelUsageDto> AddPersonnelToWorkOrderAsync(int workOrderId, MaintenancePersonnelUsageCreateDto dto);
        Task<WorkOrderDto> CompleteWorkOrderAsync(int workOrderId);
    }


    public interface IWorkOrderQueryService : IReadService<WorkOrderEntity, WorkOrderListDto, WorkOrderDto, int> { }
    public interface IWorkOrderCommandService
    {
        Task<WorkOrderDto> CreateAsync(WorkOrderCreateDto dto);
        Task UpdateAsync(int id, WorkOrderUpdateDto dto);
        Task<WorkOrderTaskDto> AddTaskAsync(int workOrderId, WorkOrderTaskCreateDto dto);
        Task SoftDeleteAsync(int id);
    }
}
