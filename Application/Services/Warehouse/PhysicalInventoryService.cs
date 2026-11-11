using Application.DTOs.Warehouse;
using Application.Interfaces.Warehouse;
using AutoMapper;
using Core.Entities;
using Core.Enums;
using Core.Exceptions;
using Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Application.Services.Warehouse
{
    public class PhysicalInventoryService : BaseService<PhysicalInventoryEntity, PhysicalInventoryDto, PhysicalInventoryDto, int>, IPhysicalInventoryService
    {
        public PhysicalInventoryService(
            IRepository<PhysicalInventoryEntity, int> repository,
            IMapper mapper,
            ILogger<PhysicalInventoryService> logger)
            : base(repository, mapper, logger)
        {
        }

        public async Task<PhysicalInventoryDto?> GetByInventoryNumberAsync(string inventoryNumber)
        {
            var inventory = await _repository.Query()
                .Include(i => i.Warehouse)
                .Include(i => i.Items)
                    .ThenInclude(item => item.Catalog)
                .FirstOrDefaultAsync(i => i.CountNumber == inventoryNumber);
            
            return inventory != null ? _mapper.Map<PhysicalInventoryDto>(inventory) : null;
        }

        public async Task<IEnumerable<PhysicalInventoryDto>> GetByWarehouseAsync(int warehouseId)
        {
            var inventories = await _repository.Query()
                .Where(i => i.WarehouseId == warehouseId)
                .Include(i => i.Warehouse)
                .OrderByDescending(i => i.CountDate)
                .ToListAsync();
            
            return _mapper.Map<IEnumerable<PhysicalInventoryDto>>(inventories);
        }

        public async Task<IEnumerable<PhysicalInventoryDto>> GetByStatusAsync(InventoryCountStatus status)
        {
            var inventories = await _repository.Query()
                .Where(i => i.Status == status)
                .Include(i => i.Warehouse)
                .OrderByDescending(i => i.CountDate)
                .ToListAsync();
            
            return _mapper.Map<IEnumerable<PhysicalInventoryDto>>(inventories);
        }

        public async Task<IEnumerable<PhysicalInventoryDto>> GetInProgressAsync()
        {
            var inventories = await _repository.Query()
                .Where(i => i.Status == InventoryCountStatus.InProgress)
                .Include(i => i.Warehouse)
                .OrderBy(i => i.StartedDate)
                .ToListAsync();
            
            return _mapper.Map<IEnumerable<PhysicalInventoryDto>>(inventories);
        }

        public async Task<string> GenerateInventoryNumberAsync()
        {
            var year = DateTime.UtcNow.Year;
            var lastInventory = await _repository.Query()
                .Where(i => i.CountNumber.StartsWith($"INV-{year}"))
                .OrderByDescending(i => i.CountNumber)
                .FirstOrDefaultAsync();

            var sequence = 1;
            if (lastInventory != null)
            {
                var parts = lastInventory.CountNumber.Split('-');
                if (parts.Length == 3 && int.TryParse(parts[2], out var lastSeq))
                {
                    sequence = lastSeq + 1;
                }
            }

            return $"INV-{year}-{sequence:D5}";
        }

        public async Task<PhysicalInventoryDto> StartAsync(int id)
        {
            var inventory = await _repository.GetByIdAsync(id);
            if (inventory == null)
                throw new NotFoundException($"Physical inventory with ID {id} not found");

            if (inventory.Status != InventoryCountStatus.Planned)
                throw new BadRequestException("Only planned inventories can be started");

            inventory.Status = InventoryCountStatus.InProgress;
            inventory.StartedDate = DateTime.UtcNow;
            
            _repository.Update(inventory);
            await _repository.SaveChangesAsync();

            return _mapper.Map<PhysicalInventoryDto>(inventory);
        }

        public async Task<PhysicalInventoryDto> CompleteAsync(int id)
        {
            var inventory = await _repository.Query()
                .Include(i => i.Items)
                .FirstOrDefaultAsync(i => i.Id == id);

            if (inventory == null)
                throw new NotFoundException($"Physical inventory with ID {id} not found");

            if (inventory.Status != InventoryCountStatus.InProgress)
                throw new BadRequestException("Only in-progress inventories can be completed");

            inventory.Status = InventoryCountStatus.Completed;
            inventory.CompletedDate = DateTime.UtcNow;
            inventory.TotalItemsCounted = inventory.Items.Count;
            inventory.ItemsWithVariance = inventory.Items.Count(i => i.Variance != 0);
            inventory.TotalVarianceValue = inventory.Items.Sum(i => Math.Abs(i.VarianceValue));
            
            _repository.Update(inventory);
            await _repository.SaveChangesAsync();

            return _mapper.Map<PhysicalInventoryDto>(inventory);
        }

        public async Task<PhysicalInventoryDto> ApproveAsync(int id, int approvedById)
        {
            var inventory = await _repository.GetByIdAsync(id);
            if (inventory == null)
                throw new NotFoundException($"Physical inventory with ID {id} not found");

            if (inventory.Status != InventoryCountStatus.Completed)
                throw new BadRequestException("Only completed inventories can be approved");

            inventory.Status = InventoryCountStatus.Completed; //مقادیر اشتباه بر ای اینام ثبت شده است
            inventory.ApprovedById = approvedById;
            inventory.ApprovedDate = DateTime.UtcNow;
            
            _repository.Update(inventory);
            await _repository.SaveChangesAsync();

            return _mapper.Map<PhysicalInventoryDto>(inventory);
        }

        public async Task<PhysicalInventoryDto> CancelAsync(int id)
        {
            var inventory = await _repository.GetByIdAsync(id);
            if (inventory == null)
                throw new NotFoundException($"Physical inventory with ID {id} not found");

            if (inventory.Status == InventoryCountStatus.Completed) ////مقادیر اشتباه بر ای اینام ثبت شده است - Approved
                throw new BadRequestException("Approved inventories cannot be cancelled");

            inventory.Status = InventoryCountStatus.Cancelled;
            
            _repository.Update(inventory);
            await _repository.SaveChangesAsync();

            return _mapper.Map<PhysicalInventoryDto>(inventory);
        }

        public async Task CreateAdjustmentsFromVariancesAsync(int physicalInventoryId)
        {
            var inventory = await _repository.Query()
                .Include(i => i.Items)
                    .ThenInclude(item => item.Catalog)
                .FirstOrDefaultAsync(i => i.Id == physicalInventoryId);

            if (inventory == null)
                throw new NotFoundException($"Physical inventory with ID {physicalInventoryId} not found");

            if (inventory.Status != InventoryCountStatus.Completed) //Approved
                throw new BadRequestException("Adjustments can only be created from approved inventories");

            // TODO: Create StockDocument entries with DocumentTypeId = Adjustment for items with variance
            // StockAdjustment entity was removed; use StockDocument with DocumentType = StockDocumentType.Adjustment

            _repository.Update(inventory);
            await _repository.SaveChangesAsync();
        }
    }
}

