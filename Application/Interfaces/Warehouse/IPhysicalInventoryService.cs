using Application.DTOs.Warehouse;
using Core.Entities;
using Core.Enums;
using Core.Interfaces;

namespace Application.Interfaces.Warehouse
{
    public interface IPhysicalInventoryService : IService<PhysicalInventoryEntity, PhysicalInventoryDto, PhysicalInventoryDto, int>
    {
        Task<PhysicalInventoryDto?> GetByInventoryNumberAsync(string inventoryNumber);
        Task<IEnumerable<PhysicalInventoryDto>> GetByWarehouseAsync(int warehouseId);
        Task<IEnumerable<PhysicalInventoryDto>> GetByStatusAsync(InventoryCountStatus status);
        Task<IEnumerable<PhysicalInventoryDto>> GetInProgressAsync();
        Task<string> GenerateInventoryNumberAsync();
        Task<PhysicalInventoryDto> StartAsync(int id);
        Task<PhysicalInventoryDto> CompleteAsync(int id);
        Task<PhysicalInventoryDto> ApproveAsync(int id, int approvedById);
        Task<PhysicalInventoryDto> CancelAsync(int id);
        Task CreateAdjustmentsFromVariancesAsync(int physicalInventoryId);
    }
}

